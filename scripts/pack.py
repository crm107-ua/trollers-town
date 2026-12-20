"""Crea los ZIP elegidos a partir de Builds y actualiza sus entradas en SHA256SUMS."""
import argparse
from pathlib import Path
import subprocess
import sys
import tempfile
from zipfile import ZIP_DEFLATED, ZipFile

from check import PACKS, ROOT, digest

DESTINATIONS = {"ubuntu": "Ubuntu", "mac": "Mac", "windows": "Windows", "windows-arm64": "Windows-ARM64"}
DOCS = ("LEEME.md", "CREDITOS.txt", "ESTADO.md", "Apache-2.0.txt", "Callejero-Ibi.geojson")


def verify_mac(app):
    exe = app / "Contents/MacOS/Trollers Town"
    archs = subprocess.check_output(["lipo", "-archs", str(exe)], encoding="ascii").split()
    if not {"x86_64", "arm64"}.issubset(archs):
        raise ValueError(f"El ejecutable de Mac debe ser universal: {exe}")
    subprocess.run(["codesign", "--verify", "--deep", "--strict", str(app)], check=True)
    if not exe.stat().st_mode & 0o111:
        raise ValueError(f"El archivo no es ejecutable en Mac: {exe}")


def verify_windows(folder, target):
    machine = 0xAA64 if target == "windows-arm64" else 0x8664
    for name in ("Trollers Town.exe", "UnityPlayer.dll", "UnityCrashHandler64.exe"):
        with (folder / name).open("rb") as binary:
            binary.seek(60)
            binary.seek(int.from_bytes(binary.read(4), "little"))
            if binary.read(6) != b"PE\0\0" + machine.to_bytes(2, "little"):
                raise ValueError(f"Arquitectura incorrecta para {target} en {name}")


def build(target, temp):
    dest = DESTINATIONS[target]
    base = ROOT / "Builds" / dest
    archive = temp / f"Trollers-Town-{dest}.zip"
    prefix = f"Trollers Town {dest}"
    if target == "mac":
        if sys.platform != "darwin":
            raise ValueError("El paquete de Mac se comprueba y prepara en macOS.")
        verify_mac(base / "Trollers Town.app")
    elif target == "ubuntu":
        for name in ("Trollers Town.x86_64", "UnityPlayer.so"):
            with (base / name).open("rb") as binary:
                header = binary.read(20)
            if header[:6] != b"\x7fELF\x02\x01" or int.from_bytes(header[18:20], "little") != 62:
                raise ValueError(f"Se esperaba ELF64 x86-64 en {name}")
        exe = base / "Trollers Town.x86_64"
        exe.chmod(exe.stat().st_mode | 0o111)
    else:
        verify_windows(base, target)
    with ZipFile(archive, "w", compression=ZIP_DEFLATED) as out:
        for name in DOCS:
            out.write(ROOT / name, f"{prefix}/{name}")
        out.write(ROOT / "docs/licencias/Anton-OFL.txt", f"{prefix}/Anton-OFL.txt")
        out.write(ROOT / "Trollers Town/Assets/Trollers/Resources/Senales.json", f"{prefix}/Senales.json")
        for path in sorted(base.rglob("*")):
            rel = path.relative_to(base)
            if any(part.startswith(".") or "DontShip" in part or "DoNotShip" in part
                   or "BackUpThisFolder" in part for part in rel.parts):
                continue
            if target == "mac" and rel.parts[0] != "Trollers Town.app":
                continue
            if target.startswith("windows") and rel.parts[0] not in ("D3D12", "MonoBleedingEdge", "Trollers Town_Data"):
                if len(rel.parts) != 1 or (path.suffix.lower() != ".dll" and
                                          path.name not in ("Trollers Town.exe", "UnityCrashHandler64.exe")):
                    continue
            if path.is_symlink():
                raise ValueError(f"Revisa el enlace antes de distribuir: {path}")
            if path.is_file():
                out.write(path, f"{prefix}/Builds/{dest}/{rel.as_posix()}")
    with ZipFile(archive) as check:
        if check.testzip() is not None or not all(any(p.endswith("/" + suffix) for p in check.namelist())
                                                   for suffix in ("level0", "level1", "Assembly-CSharp.dll")):
            raise ValueError(f"Contenido incompleto en {archive.name}")
    if target == "mac":
        extracted = temp / "extraido"
        subprocess.run(["ditto", "-x", "-k", str(archive), str(extracted)], check=True)
        verify_mac(extracted / prefix / "Builds/Mac/Trollers Town.app")
    print(f"Paquete comprobado: {archive.name} ({archive.stat().st_size / 2**20:.1f} MiB)", flush=True)
    return archive


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("targets", nargs="+", choices=list(DESTINATIONS), help="destinos que se van a reemplazar")
    args = parser.parse_args()
    sums = PACKS / "SHA256SUMS"
    hashes = {line.split()[1]: line.split()[0] for line in sums.read_text(encoding="ascii").splitlines() if line}
    with tempfile.TemporaryDirectory(dir=PACKS) as tmp:
        temp = Path(tmp)
        archives = [build(target, temp) for target in dict.fromkeys(args.targets)]
        for archive in archives:
            hashes[archive.name] = digest(archive)
        manifest = temp / sums.name
        manifest.write_bytes("".join(f"{h}  {n}\n" for n, h in sorted(hashes.items())).encode("ascii"))
        for archive in archives:
            archive.replace(PACKS / archive.name)
        manifest.replace(sums)


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError, subprocess.CalledProcessError) as error:
        sys.exit(f"Error al empaquetar: {error}")
