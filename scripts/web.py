"""Sirve la versión del navegador por HTTP local o empaqueta un WebGL recién compilado."""
import argparse
import hashlib
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile
from urllib.parse import urlsplit
import webbrowser
from zipfile import ZipFile

HERE = Path(__file__).resolve().parent
STANDALONE = (HERE / "Build/Web.loader.js").is_file() and (HERE / "index.html").is_file()
ROOT = HERE if STANDALONE else HERE.parent
OUT = HERE if STANDALONE else ROOT / "Builds/Web"
MAP = OUT / "Map"
PACK = ROOT / "Builds/Paquetes/Trollers-Town-Web.zip"
SUMS = PACK.with_name("SHA256SUMS")
TEMPLATE = ROOT / "scripts/web/index.html"
FILES = {
    "index.html": "text/html; charset=utf-8",
    "favicon.svg": "image/svg+xml",
    "Build/Web.loader.js": "application/javascript",
    "Build/Web.framework.js.gz": "application/javascript",
    # Safari rejects Unity's precompressed data when it is labelled as
    # application/octet-stream. application/gzip keeps the wire format
    # explicit while Chrome and Firefox continue to decode it normally.
    "Build/Web.data.gz": "application/gzip",
    "Build/Web.wasm.gz": "application/wasm",
}
LICENSES = {
    "CREDITOS.txt": "CREDITOS.txt",
    "Apache-2.0.txt": "Apache-2.0.txt",
    "Anton-OFL.txt": "docs/licencias/Anton-OFL.txt",
    "Callejero-Ibi.geojson": "Callejero-Ibi.geojson",
    "Senales.json": "Trollers Town/Assets/Trollers/Resources/Senales.json",
    "LEEME.md": "LEEME.md",
    "web.py": "scripts/web.py",
}


def hashes():
    return {s.split()[1]: s.split()[0] for s in SUMS.read_text("ascii").splitlines() if s.strip()}


def sha(file):
    h = hashlib.sha256()
    with file.open("rb") as f:
        for chunk in iter(lambda: f.read(1024 * 1024), b""):
            h.update(chunk)
    return h.hexdigest()


def prepare():
    favicon = ROOT / "scripts/web/favicon.svg"
    if not favicon.is_file():
        raise ValueError(f"Falta el favicon web {favicon}")
    shutil.copyfile(favicon, OUT / "favicon.svg")
    for name in set(FILES) - {"index.html", "favicon.svg"}:
        path = OUT / name
        with path.open("rb") as f:
            if name.endswith(".gz") and f.read(2) != b"\x1f\x8b":
                raise ValueError(f"Se esperaba gzip en {path}")
    shutil.copyfile(TEMPLATE, OUT / "index.html")
    for name, source in LICENSES.items():
        if (ROOT / source).exists():
            shutil.copyfile(ROOT / source, OUT / name)


def map_files():
    # The current production profile uses the complete authored prefab. Keep
    # this helper optional so old full-map releases remain packable while a
    # future sector build can still include its Map/ files.
    if not MAP.is_dir():
        return []
    return sorted(path.relative_to(OUT).as_posix() for path in MAP.iterdir()
                  if path.is_file() and not path.name.endswith('.manifest'))


def pack():
    prepare()
    entries = hashes()
    maps = map_files()
    with tempfile.TemporaryDirectory(dir=PACK.parent) as tmp:
        target = Path(tmp) / PACK.name
        with ZipFile(target, "w") as archive:
            for name in [*FILES, *LICENSES, *maps]:
                archive.write(OUT / name, name)
        with ZipFile(target) as archive:
            if archive.testzip() is not None:
                raise ValueError("ZIP dañado")
        entries[PACK.name] = sha(target)
        sums = Path(tmp) / SUMS.name
        sums.write_bytes("".join(f"{h}  {n}\n" for n, h in sorted(entries.items())).encode("ascii"))
        target.replace(PACK)
        sums.replace(SUMS)
    print(f"Web empaquetada y verificada en {PACK} ({PACK.stat().st_size/2**20:.1f} MiB)")


def get_package():
    if not PACK.exists() or PACK.stat().st_size < 512:
        # Git LFS may be on PATH without checkout filters configured for
        # this clone. In that case pull alone only fills .git/lfs/objects.
        subprocess.run(["git", "lfs", "install", "--local"], cwd=ROOT, check=True)
        subprocess.run(["git", "lfs", "pull", "--include=" + PACK.relative_to(ROOT).as_posix(), "--exclude="],
                       cwd=ROOT, check=True)
    if hashes().get(PACK.name) != sha(PACK):
        raise ValueError("El ZIP web no coincide con SHA256SUMS. Comprueba Git LFS.")
    return ZipFile(PACK)


def serve(port, local, launch):
    archive = None if local or STANDALONE else get_package()
    if local and not STANDALONE:
        prepare()
    maps = map_files() if local else ([n for n in archive.namelist() if n.startswith("Map/")] if archive else [])
    allowed = {**FILES, **{n: "text/plain; charset=utf-8" for n in LICENSES},
               **{n: "application/json" if n.endswith('.json') else "application/octet-stream" for n in maps}}

    class Game(BaseHTTPRequestHandler):
        def do_GET(self):
            self.send_game(True)

        def do_HEAD(self):
            self.send_game(False)

        def send_game(self, body):
            path = urlsplit(self.path).path.lstrip("/") or "index.html"
            if path not in validators:
                self.send_error(404)
                return
            if self.headers.get("If-None-Match") == validators[path]:
                self.send_response(304)
                self.send_header("ETag", validators[path])
                self.end_headers()
                return
            size = archive.getinfo(path).file_size if archive else (OUT / path).stat().st_size
            self.send_response(200)
            self.send_header("Content-Type", allowed[path])
            self.send_header("Content-Length", str(size))
            self.send_header("Cache-Control", "no-cache")
            self.send_header("ETag", validators[path])
            self.send_header("X-Content-Type-Options", "nosniff")
            if path.endswith(".gz"):
                self.send_header("Content-Encoding", "gzip")
            self.end_headers()
            if body:
                try:
                    with (archive.open(path) if archive else (OUT / path).open("rb")) as stream:
                        shutil.copyfileobj(stream, self.wfile, 256 * 1024)
                except (ConnectionResetError, BrokenPipeError):
                    pass

    allowed.pop("web.py")
    # Give the WebGL data cache a validator. Replacement ZIPs change the
    # asset identity while repeat visits can reuse the local browser copy.
    validators = {name: '"' + (f"{archive.getinfo(name).CRC:08x}" if archive else sha(OUT / name)) + '"'
                  for name in allowed if archive or (OUT / name).is_file()}
    with ThreadingHTTPServer(("127.0.0.1", port), Game) as server:
        url = f"http://127.0.0.1:{server.server_port}/"
        print(f"Trollers Town   {url}   Ctrl+C para terminar", flush=True)
        if launch:
            webbrowser.open(url)
        try:
            server.serve_forever()
        except KeyboardInterrupt:
            pass
        finally:
            if archive:
                archive.close()


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--port", type=int, default=8765)
    parser.add_argument("--local", action="store_true", help="usar Builds/Web en lugar del ZIP publicado")
    parser.add_argument("--open", action="store_true", help="abrir el navegador")
    parser.add_argument("--pack", action="store_true", help="crear el ZIP web y actualizar SHA256SUMS")
    options = parser.parse_args()
    try:
        if options.pack:
            if STANDALONE:
                raise ValueError("Empaqueta desde el repositorio de desarrollo.")
            pack()
        else:
            serve(options.port, options.local, options.open)
    except (OSError, ValueError, subprocess.CalledProcessError) as error:
        sys.exit(f"Error en la versión web. {error}")
