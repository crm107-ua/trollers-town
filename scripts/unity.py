"""Verificar el clon, ensayar las reglas o generar una compilación con Unity."""
import argparse
import os
import shutil
import json
from pathlib import Path
import re
import subprocess
import sys
import tempfile


ROOT = Path(__file__).resolve().parents[1]
PROJECT = ROOT / "Trollers Town"
VERSION = "6000.7.1f1"
ACTIONS = {
    "rules": ("TT.RulesTests.CheckInEditor", None),
    "web": ("TT.Workshop.Web", "Builds/Web/index.html"),
    "ubuntu": ("TT.Workshop.Ubuntu", "Builds/Ubuntu/Trollers Town.x86_64"),
    "mac": ("TT.Workshop.Mac", "Builds/Mac/Trollers Town.app"),
    "windows-arm64": ("TT.Workshop.WindowsArm64", "Builds/Windows-ARM64/Trollers Town.exe"),
    "windows": ("TT.Workshop.Windows", "Builds/Windows/Trollers Town.exe"),
}


def validate(action):
    entry, _ = ACTIONS[action]
    _, class_name, method = entry.split(".")
    source = f"Assets/Trollers/Editor/{class_name}.cs"
    inputs = [
        "ProjectSettings/ProjectVersion.txt", "Packages/manifest.json",
        "Packages/packages-lock.json", "Assets/Scenes/Viernes.unity",
        "Assets/Scenes/CascoAntiguo.unity", "Assets/Trollers/IbiUrbano.prefab",
        "Assets/Trollers/IbiUrbano.asset", "Assets/Trollers/Resources/Anatomia.bytes",
        "Assets/Trollers/Editor/IbiCartografia.bytes", "Assets/Trollers/Editor/Caras.bytes",
        source,
    ]
    for name in inputs + [f"{s}.meta" for s in inputs if s.startswith("Assets/")]:
        path = PROJECT / name
        if not path.is_file() or not path.stat().st_size:
            raise ValueError(f'Falta el archivo o está vacío: "{name}"')
        with path.open("rb") as stream:
            if stream.read(80).startswith(b"version https://git-lfs.github.com/spec/"):
                raise ValueError(f'El archivo "{name}" es un puntero. Ejecuta git lfs pull.')
    version = (PROJECT / inputs[0]).read_text(encoding="utf-8-sig")
    if f"m_EditorVersion: {VERSION}" not in version.splitlines():
        raise ValueError(f"El proyecto ya no indica Unity {VERSION}. Revisa la versión.")
    code = (PROJECT / source).read_text(encoding="utf-8-sig")
    if not re.search(rf"\bpublic\s+static\s+void\s+{method}\s*\(\s*\)", code):
        raise ValueError(f"No se encontró la entrada {entry} en {source}.")


def find_editor(path):
    if path:
        editor = Path(path).expanduser()
        if editor.suffix == ".app":
            editor /= "Contents/MacOS/Unity"
    elif sys.platform == "darwin":
        editor = Path("/Applications/Unity/Hub/Editor") / VERSION / "Unity.app/Contents/MacOS/Unity"
    elif os.name == "nt":
        editor = Path(os.environ["ProgramFiles"]) / "Unity/Hub/Editor" / VERSION / "Editor/Unity.exe"
    else:
        editor = Path.home() / "Unity/Hub/Editor" / VERSION / "Editor/Unity"
    if not editor.is_file():
        raise ValueError(f'No se encontró "{editor}". Indica el ejecutable con --unity.')
    return editor.resolve()


def browser_project():
    # Keep the editor packages in the source project. An isolated copy avoids
    # switching the developer workspace to WebGL and retains its own Bee cache.
    location = ROOT / "Builds/WebEditor"
    if (location / "Temp/UnityLockfile").exists():
        raise ValueError("El editor de la copia WebGL está abierto.")
    marker = location / ".tt-web"
    if location.exists() and not marker.exists():
        raise ValueError("Builds/WebEditor ya existe y no pertenece al compilador web.")
    location.mkdir(parents=True, exist_ok=True)
    marker.touch()
    for folder in ("Assets", "Packages", "ProjectSettings"):
        source, copy = PROJECT / folder, location / folder
        if copy.exists():
            shutil.rmtree(copy)
        shutil.copytree(source, copy, ignore=shutil.ignore_patterns(".DS_Store"))
    # Inference is unused at runtime and brings a TextMate WebGL library
    # with a different Emscripten ABI. Drop the whole optional dependency.
    manifest = location / "Packages/manifest.json"
    data = json.loads(manifest.read_text(encoding="utf-8"))
    data["dependencies"].pop("com.unity.ai.inference", None)
    manifest.write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")
    return location


def run(args):
    validate(args.action)
    method, output = ACTIONS[args.action]
    print(f'Entradas verificadas para {method} en "{PROJECT.name}".', flush=True)
    if args.check:
        return 0
    editor = find_editor(args.unity)
    logs = PROJECT / "Logs"
    logs.mkdir(exist_ok=True)
    # A unique log prevents a previous successful run from hiding a failure.
    with tempfile.NamedTemporaryFile(dir=logs, prefix=f"tt-{args.action}-", suffix=".log", delete=False) as f:
        log = Path(f.name)
    target = browser_project() if args.action == "web" else PROJECT
    cmd = [str(editor), "-batchmode", "-quit", "-projectPath", str(target),
           "-logFile", str(log), "-executeMethod", method]
    if args.action == "web":
        cmd += ["-buildTarget", "WebGL"]
    if args.action == "rules":
        cmd.append("-nographics")
    print(f'Registro en "{log.relative_to(ROOT)}"', flush=True)
    proc = subprocess.run(cmd, cwd=ROOT, check=False)
    if proc.returncode:
        print(f"Unity terminó con código {proc.returncode}. Consulta el registro.", file=sys.stderr)
        return proc.returncode if proc.returncode > 0 else 1
    marker = "comprobaciones correctas" if args.action == "rules" else "/ Succeeded / 0 errores /"
    with log.open(encoding="utf-8", errors="replace") as stream:
        summary = next((line.strip() for line in stream if marker in line), "")
    if not summary:
        raise ValueError("El registro no confirma el éxito de la operación.")
    if output and not (ROOT / output).exists():
        raise ValueError(f'Falta la salida prevista en "{output}".')
    if args.action == "web":
        from web import prepare
        prepare()
    print(summary)
    if output:
        print(f'Compilación en "{output}"')
    return 0


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=ACTIONS, help="reglas, web, macOS, Ubuntu x64 o Windows x64 y ARM64")
    parser.add_argument("--check", action="store_true", help="revisar las entradas sin abrir Unity")
    parser.add_argument("--unity", default=os.environ.get("UNITY_EDITOR"),
                        help=f"ruta al editor Unity {VERSION} (también UNITY_EDITOR)")
    try:
        sys.exit(run(parser.parse_args()))
    except (OSError, ValueError) as error:
        print(error, file=sys.stderr)
        sys.exit(1)
