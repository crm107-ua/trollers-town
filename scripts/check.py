"""Comprobaciones portátiles del repositorio. Usa Python 3.8+ sin paquetes."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import subprocess
import sys
from urllib.parse import unquote
from zipfile import ZipFile

ROOT = Path(__file__).resolve().parents[1]
PROJECT = ROOT / "Trollers Town"
ASSETS = PROJECT / "Assets"
TT = ASSETS / "Trollers"
PACKS = ROOT / "Builds/Paquetes"
POINTER = re.compile(rb"version https://git-lfs.github.com/spec/v1\noid sha256:([a-f0-9]{64})\nsize (\d+)\n?")
problems = []


def require(condition, message):
    if not condition:
        problems.append(str(message))


def digest(path):
    h = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            h.update(chunk)
    return h.hexdigest()


def read(path):
    return path.read_text(encoding="utf-8-sig")


def git(*args):
    return subprocess.check_output(["git", *args], cwd=ROOT)


def content(path, minimum, allow_pointer):
    with path.open("rb") as f:
        header = f.read(256)
    if header.startswith(b"version https://git-lfs"):
        match = POINTER.fullmatch(header)
        require(match and int(match.group(2)) >= minimum, f"Puntero LFS incorrecto en {path}")
        require(allow_pointer, f"Falta descargar {path}. Ejecuta git lfs pull.")
        return match.group(1).decode() if match else ""
    require(path.stat().st_size >= minimum, f"Recurso truncado o vacío en {path}")
    return digest(path)


def project(files, light):
    version = read(PROJECT / "ProjectSettings/ProjectVersion.txt").splitlines()[0].split()[-1]
    require(version == "6000.7.1f1", "Revisa la versión de Unity, el script y la guía de montaje.")
    deps = json.loads(read(PROJECT / "Packages/manifest.json"))["dependencies"]
    locked = json.loads(read(PROJECT / "Packages/packages-lock.json"))["dependencies"]
    for name, value in deps.items():
        require(locked.get(name, {}).get("version") == value, f"Dependencia sin fijar o distinta en lock: {name}")
    seen = {}
    assets = {ROOT / f for f in files if f.startswith("Trollers Town/Assets/")}
    for path in sorted(assets):
        if path.suffix == ".meta":
            target = path.with_suffix("")
            require(target in assets or target.is_dir(), f"Metadato huérfano {path}")
            match = re.search(r"^guid: ([a-f0-9]{32})$", read(path), re.M)
            if not match:
                problems.append(f"GUID incorrecto en {path}")
                continue
            uid = match.group(1)
            require(uid not in seen, f"GUID repetido en {path} y {seen.get(uid)}")
            seen[uid] = path
        elif path.name not in (".gitkeep",):
            while path != ASSETS:
                require(Path(str(path) + ".meta") in assets, f"Falta .meta de {path}")
                path = path.parent
    build = read(PROJECT / "ProjectSettings/EditorBuildSettings.asset")
    scenes = re.findall(r"- enabled: 1\s+path: (.+)\n\s+guid: ([a-f0-9]+)", build)
    require([p for p, _ in scenes][:2] == ["Assets/Scenes/Viernes.unity", "Assets/Scenes/CascoAntiguo.unity"],
            "Revisa el orden de las escenas de arranque.")
    for i, (name, uid) in enumerate(scenes):
        require(seen.get(uid) == PROJECT / (name + ".meta"), f"GUID de compilación incorrecto en {name}")
        if i < 2:
            text = read(PROJECT / name)
            require(f"oldTown: {i}" in text, f"Modo de juego incorrecto en {name}")
            guid = re.search(r"guid: (\w+)", read(TT / "Runtime/Friday.cs.meta")).group(1)
            require(guid in text, f"Falta el enlace a Runtime/Friday.cs en {name}")
            if "runtimeWorld: 1" in text:
                # Web scenes intentionally omit the baked prefab. The compact
                # cartography is loaded from Resources at runtime.
                source_guid = re.search(r"guid: (\w+)", read(TT / "Resources/IbiCartografia.bytes.meta")).group(1)
                require(source_guid not in text, f"La escena runtime no debe serializar IbiCartografia en {name}")
            else:
                prefab_guid = re.search(r"guid: (\w+)", read(TT / "IbiUrbano.prefab.meta")).group(1)
                require(prefab_guid in text, f"Falta el enlace a IbiUrbano.prefab en {name}")
    for item in ["IbiUrbano.asset", "Editor/Rostros.asset"]:
        path = TT / item
        name = path.relative_to(ROOT).as_posix()
        actual = content(path, 1000000, light)
        blob = git("show", ":" + name)
        match = POINTER.fullmatch(blob)
        require(match and match.group(1).decode() == actual, f"Revisa el objeto LFS registrado de {name} y git add")
    with (TT / "Resources/Anatomia.bytes").open("rb") as stream:
        require(stream.read(4) == b"UAL3", "Formato inesperado de los personajes jugables")
        base = stream.read(316)
        # UAL3 almacena las dos bases consecutivas, cada una con seis clips.
        stream.seek(14*int.from_bytes(base[:2], "little") + 6*int.from_bytes(base[2:4], "little"), 1)
        for _ in range(6):
            frames = int.from_bytes(stream.read(2), "little")
            stream.seek(frames*(6+22*8), 1)
        female = stream.read(316)
        require(len(female) == 316, "Falta la base femenina de Anatomia")
    for name in ("Limon", "Roberto", "Ramon", "Pepe", "Robles", "Oltra", "Ruben", "Manuel", "Martin", "Stivo", "Mico", "Alex", "Gisbert", "Maria", "Juan", "Ivan", "David", "Ezequiel"):
        with (TT / f"Resources/{name}.bytes").open("rb") as stream:
            require(stream.read(4) == b"LIM1", f"Formato inesperado de la skin de {name}")
            header = stream.read(316)
            require(header[4:] == (female if name == "Maria" else base)[4:], f"Los huesos de {name} no coinciden con la base")
            stream.seek(14*int.from_bytes(header[:2], "little") + 6*int.from_bytes(header[2:4], "little"), 1)
            colors = int.from_bytes(stream.read(1), "little")
            stream.seek(3*colors, 1)
            atlas = stream.read()
            require(len(atlas) == 256*256 and max(atlas) < colors, f"Atlas incompleto de {name}")
    for item in ["Editor/IbiCartografia.bytes", "Editor/Caras.bytes", "IbiUrbano.prefab"]:
        content(TT / item, 1000, False)
    print(f"Unity {version} · {len(scenes)} escenas · {len(seen)} GUID · {len(deps)} paquetes directos")


def presentation():
    resources = TT / "Resources"
    for shader in ("FachadasIbi", "PlacaIbi", "Cielo", "Bruma", "Patina", "Polen", "Lluvia", "Armas", "Arboleda", "RadarIbi", "Infectado", "Retrato", "Huellas", "Puro", "Sierra", "Parajes"):
        content(resources / (shader + ".shader"), 500, False)
    for name in ("Alturas", "Bancales", "RelieveIbi", "Silueta"):
        content(resources / (name + ".bytes"), 1024, False)
    ring = re.findall(r"new Vector2[(](-?[0-9]+),(-?[0-9]+)[)]", read(TT / "Runtime/Termino.cs"))
    backend = re.findall(r"[{](-?[0-9]+), (-?[0-9]+)[}]", read(ROOT / "server/termino.go"))
    require(len(ring) >= 3 and ring == backend, "El perímetro de Ibi debe coincidir entre Unity y el servidor")
    sites = json.loads(read(resources / "Armeros.json"))
    require(24 <= sites["central"] < len(sites["spots"]), "Revisar el reparto y zona de aparición")
    require(all(set(spot) == {"x", "y", "z"} for spot in sites["spots"]), "Puntos de recogida incompletos")
    # El contador debe corresponder al último destino y cada vista debe
    # conservar su posición documentada. Funciona incluso sin descargar LFS.
    friday = read(TT / "Runtime/Friday.cs")
    points = re.findall(r'case (\d+):view=new Vector3\(([-.0-9]+)f?,[^,]+,([-.0-9]+)f?\);angle=([-.0-9]+)f?;tilt=([-.0-9]+)f?;place="([^"]+)"', friday)
    route = read(ROOT / "docs/IBI-INSPECCION.md")
    require(points and f"const int paradas={len(points)};" in friday, "Índice de paradas J desactualizado")
    for idx, (pos, x, z, yaw, pitch, name) in enumerate(points):
        title = " ".join(name.split())
        expected = f"| {idx+1} | {title} | {x} | {z} | {yaw}° | {pitch}° |"
        require(idx == int(pos) and expected in route, f"Vista J sin documentar o repetida {idx+1}")
    rows = json.loads(read(ROOT / "docs/ibi_progress.json"))["tramos"]
    avenue = [r for r in rows if r["via"] == "Avinguda de Juan Carlos I"]
    require(len(avenue) == 145 and len({r["eje"] for r in avenue}) == 39 and
            all(r["estado"] != "pendiente" and "grupo" in r["evidencia"] for r in avenue),
            "Cobertura de los ejes de Juan Carlos I incompleta")
    walls = ROOT / "server/paredes.bin"
    require(walls.stat().st_size >= 12000 and walls.stat().st_size % 24 == 0, "Bloqueadores de disparos incompletos")
    bridge = read(ASSETS / "Plugins/WebGL/TTBridge.jslib")
    transport = read(TT / "Runtime/RoomLink.cs") + read(TT / "Runtime/Invitar.cs")
    for call in ("TTStart", "TTStatus", "TTPop", "TTWrite", "TTClose", "TTCopyInvite", "TTSetInvite"):
        require(call + ":" in bridge and call + "(" in transport, f"Puente WebGL incompleto en {call}")
    template = read(ROOT / "scripts/web/index.html")
    require("delete WebAssembly.promising" in template and "delete WebAssembly.Suspending" in template,
            "Safari iOS necesita la ruta táctil sin JSPI de Unity 6")
    from xml.etree import ElementTree
    linker = ElementTree.parse(TT / "link.xml")
    physics = linker.find("assembly[@fullname='UnityEngine.PhysicsModule']")
    for collider in ("CapsuleCollider", "SphereCollider", "BoxCollider", "MeshCollider"):
        require(physics is not None and physics.find(f"type[@fullname='UnityEngine.{collider}'][@preserve='all']") is not None,
                f"WebGL requiere conservar {collider} en link.xml")
    content(resources / "Anton-Regular.ttf", 30000, False)
    content(ROOT / "docs/licencias/Anton-OFL.txt", 1000, False)
    for surface in ("asphalt_04", "concrete_floor_worn_001", "plastered_wall", "clay_roof_tiles_02"):
        for suffix, srgb in (("", 1), ("_n", 0)):
            image = resources / (surface + suffix + ".jpg")
            content(image, 10000, False)
            require(f"sRGBTexture: {srgb}" in read(image.with_suffix(".jpg.meta")), f"Revisa el espacio de color de {image}")
    signs = json.loads(read(resources / "Senales.json"))["signs"]
    require(len(signs) == len({row["id"] for row in signs}) > 0, "Faltan señales o hay nodos repetidos")
    for row in signs:
        require(row["kind"] in {"stop", "give_way", "crossing", "bus_stop"}, f"Tipo de señal desconocido en {row['id']}")
        require(abs(row["ux"]**2 + row["uz"]**2 - 1) < .001, f"Orientación incorrecta en {row['id']}")
    print(f"Presentación · 16 shaders, 4 pares de mapas y {len(signs)} referencias de señalización")


def archives(files):
    source, mirror = ROOT / "Trollers_Docs", TT / "Editor/Documentacion"
    def rels(directory):
        return {p.relative_to(directory) for p in (ROOT / f for f in files)
                if directory in p.parents and p.suffix != ".meta"}
    originals = rels(source)
    require(len(originals) > 0 and originals == rels(mirror), "Difieren las listas de documentos original y de editor.")
    for name in sorted(originals & rels(mirror)):
        require((source / name).read_bytes() == (mirror / name).read_bytes(), f"Documento distinto en el editor: {name}")
    folder = ROOT / "PERSONAJES"
    actors = json.loads(read(folder / "Personajes.json"))
    ids = {x["id"] for x in actors}
    cabinet = read(TT / "Runtime/Cabinet.cs")
    names = re.findall(r'"([^"]+)"', cabinet.split("string[] Ids", 1)[1].split("};", 1)[0])
    count = int(re.search(r"const int Count\s*=\s*(\d+)", cabinet).group(1))
    require(len(actors) == len(ids) == len(names) == count and ids == set(names), "El catálogo difiere de Cabinet.Ids")
    for actor in actors:
        for name in [actor["id"] + "/Ficha.md", actor["foto"], actor.get("avatar")]:
            if name:
                require("PERSONAJES/" + name in files, f"Falta referencia {name}")
    extras = json.loads(read(folder / "Extras/Fotos.json"))
    for entry in extras:
        path = folder / "Extras" / entry["archivo"]
        require(path.relative_to(ROOT).as_posix() in files and digest(path) == entry["sha256"].lower(),
                f"Falta o cambió el original {path.name}")
    geo = json.loads(read(ROOT / "Callejero-Ibi.geojson"))
    require(geo["type"] == "FeatureCollection" and geo["features"], "Callejero inválido")
    print(f"{len(originals)} documentos · {len(actors)} personajes · {len(extras)} fotos extra · {len(geo['features'])} trazados")


def packages(full):
    lines = read(PACKS / "SHA256SUMS").splitlines()
    manifest = {line.split()[1]: line.split()[0] for line in lines if line.strip()}
    require(set(manifest) == {f"Trollers-Town-{name}.zip" for name in ("Mac", "Windows", "Windows-ARM64", "Ubuntu", "Web")},
            "El manifiesto debe incluir Mac, Windows x64, Windows ARM64, Ubuntu y Web")
    require(set(manifest) == {p.name for p in PACKS.glob("*.zip")}, "Lista de ZIP distinta del manifiesto")
    for name, checksum in manifest.items():
        if not re.fullmatch(r"Trollers-Town-[A-Za-z0-9-]+\.zip", name):
            raise ValueError(f"Nombre de paquete incorrecto: {name}")
        path = PACKS / name
        require(checksum == content(path, 1000000, not full), f"SHA-256 incorrecto para {name}")
        if full:
            with ZipFile(path) as z:
                require(z.testzip() is None, f"ZIP dañado: {name}")
                require(not any("DontShip" in p or "BackUpThisFolder" in p for p in z.namelist()), f"Respaldo de Unity en {name}")
                if name == "Trollers-Town-Web.zip":
                    from web import FILES, LICENSES, map_files
                    expected = set(FILES) | set(LICENSES) | set(map_files())
                    require(set(z.namelist()) == expected, "Entrega web incompleta")
                    for name_in_zip, source in [("index.html", "scripts/web/index.html"), ("web.py", "scripts/web.py")]:
                        require(z.read(name_in_zip).decode("utf-8").splitlines() == read(ROOT / source).splitlines(),
                                f"Archivo web obsoleto en el ZIP: {name_in_zip}")
                    for resource in FILES:
                        if resource.endswith(".gz"):
                            with z.open(resource) as entry:
                                require(entry.read(2) == b"\x1f\x8b", f"Gzip incorrecto en {resource}")
                    continue
                if "Ubuntu" in name:
                    exes = [n for n in z.namelist() if n.endswith("/Trollers Town.x86_64")]
                    require(len(exes) == 1 and (z.getinfo(exes[0]).external_attr >> 16) & 0o111,
                            "Binario Linux ausente o sin permiso de ejecución")
                    require(any(n.endswith("/UnityPlayer.so") for n in z.namelist()), "Falta UnityPlayer.so")
                for suffix in ["/level0", "/level1", "/Assembly-CSharp.dll", "/LEEME.md", "/CREDITOS.txt", "/Anton-OFL.txt", "/Senales.json",
                               "/MacOS/Trollers Town" if "Mac" in name else "/Trollers Town.x86_64" if "Ubuntu" in name else "/Trollers Town.exe"]:
                    require(any(n.endswith(suffix) for n in z.namelist()), f"Falta {suffix} en {name}")
    print(f"{len(manifest)} paquetes · " + ("integridad y contenido verificados" if full else "manifiesto y SHA-256 de archivos o punteros"))


def hygiene(files):
    folded = {}
    for name in sorted(files):
        key = name.casefold()
        require(key not in folded, f"Colisión de nombres: {name} / {folded.get(key)}")
        folded[key] = name
        require(not re.search(r"(^|/)(Library|Temp|UserSettings|Logs|\.env|\.DS_Store|__pycache__)(/|$)", name), f"Archivo local en Git: {name}")
        if name.endswith(".md") and ("/" not in name or name.startswith(("docs/", "Builds/", ".github/"))):
            doc = ROOT / name
            for raw in re.findall(r"\[[^\]\n]*\]\(([^)\n]+)\)", read(doc)):
                uri = unquote(raw.split("#")[0])
                if uri and not re.match(r"[a-z]+:", uri):
                    path = (doc.parent / uri).resolve()
                    require(ROOT in path.parents or path == ROOT, f"Ruta externa en {name}")
                    rel = path.relative_to(ROOT).as_posix()
                    require(rel in files or rel == "." or any(f.startswith(rel + "/") for f in files), f"Enlace roto en {name}: {raw}")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument("--ci", action="store_true", help="aceptar punteros LFS del proyecto sin descargar los binarios")
    mode.add_argument("--packages", action="store_true", help="leer también los cinco ZIP descargados")
    args = parser.parse_args()
    files = set(git("ls-files", "-z").decode("utf-8").split("\0")) - {""}
    hygiene(files)
    project(files, args.ci)
    presentation()
    cartography = PROJECT / "Tools/Cartografia"
    subprocess.run([sys.executable, "-B", str(cartography / "aceras.py")], check=True)
    subprocess.run([sys.executable, "-B", str(cartography / "red_peatonal.py")], check=True)
    if sys.version_info >= (3, 10):
        subprocess.run([sys.executable, "-B", str(cartography / "tramos.py"), "--check"],
                       check=True, stdout=subprocess.DEVNULL)
        subprocess.run([sys.executable, "-B", str(cartography / "probar_locales.py")], check=True)
        for script in ("pois.py", "locales.py"):
            subprocess.run([sys.executable, "-B", str(cartography / script), "--check"], check=True)
        print("Inventario de Ibi, locales, atlas y continuidad de tramos verificados.")
    if not args.ci and sys.version_info >= (3, 9):
        subprocess.run([sys.executable, "-B", str(cartography / "verificar_frentes.py")], check=True)
        subprocess.run([sys.executable, "-B", str(cartography / "verificar_senderos.py")], check=True)
    archives(files)
    packages(args.packages)
    for problem in sorted(set(problems)):
        print("ERROR", problem, file=sys.stderr)
    if problems:
        return 1
    print("Comprobación de estructura superada.")
    return 0


if __name__ == "__main__":
    try:
        sys.exit(main())
    except (OSError, ValueError, KeyError, subprocess.CalledProcessError) as exc:
        sys.exit(f"Error de verificación: {exc}")
