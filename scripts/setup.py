"""Prepara los recursos y comprueba el proyecto antes de abrir Unity."""
import argparse
from pathlib import Path
import subprocess
import sys

from unity import ACTIONS, PROJECT, ROOT, find_editor, validate


def run(*args):
    subprocess.run(args, cwd=ROOT, check=True)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--packages", action="store_true", help="descargar y comprobar también los cuatro ZIP")
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument("--open", action="store_true", help="abrir la escena Viernes en el editor de Unity")
    mode.add_argument("--rules", action="store_true", help="ejecutar pruebas de reglas con el editor cerrado")
    parser.add_argument("--unity", help="ruta del ejecutable de Unity o de Unity.app")
    args = parser.parse_args()
    root = subprocess.check_output(["git", "rev-parse", "--show-toplevel"], cwd=ROOT, encoding="utf-8").rstrip("\r\n")
    if Path(root).resolve() != ROOT:
        raise ValueError("Ejecuta este script en un clon de trollers-town.")
    run("git", "lfs", "version")
    run("git", "lfs", "install", "--local")
    run("git", "lfs", "pull", "--include=Trollers Town/Assets/**", "--exclude=")
    if args.packages:
        run("git", "lfs", "pull", "--include=Builds/Paquetes/*.zip", "--exclude=")
    run(sys.executable, "scripts/check.py", *(["--packages"] if args.packages else []))
    for action in ACTIONS:
        validate(action)
    print("Preparado. Abre Trollers Town en Unity Hub y elige Trollers / Abrir el viernes.", flush=True)
    if args.open or args.rules:
        if (PROJECT / "Temp/UnityLockfile").exists():
            raise ValueError("Hay un bloqueo de editor en este proyecto. Comprueba Unity Hub antes de volver a abrirlo.")
        if args.rules:
            run(sys.executable, "scripts/unity.py", "rules", *(["--unity", args.unity] if args.unity else []))
        else:
            import os
            editor = find_editor(args.unity or os.environ.get("UNITY_EDITOR"))
            scene = PROJECT / "Assets/Scenes/Viernes.unity"
            subprocess.Popen([str(editor), "-projectPath", str(PROJECT), "-openfile", str(scene)], cwd=ROOT)


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError, subprocess.CalledProcessError) as error:
        sys.exit(f"Montaje interrumpido. Comprueba Git, Git LFS, acceso a GitHub y versión de Unity.\n{error}")
