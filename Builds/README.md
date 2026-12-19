# Aplicaciones de One More Friday 0.7.0

Elige una descarga y extrae el ZIP completo. Puedes jugar sin instalar Unity.

| Equipo | Archivo | Qué abrir tras extraer |
| --- | --- | --- |
| Mac con Apple Silicon o Intel | [Mac universal](https://github.com/crm107-ua/trollers-town/raw/refs/heads/main/Builds/Paquetes/Trollers-Town-Mac.zip) · 113,4 MiB | `Builds/Mac/Trollers Town.app` |
| PC Windows Intel o AMD | [Windows x64](https://github.com/crm107-ua/trollers-town/raw/refs/heads/main/Builds/Paquetes/Trollers-Town-Windows.zip) · 112,6 MiB | `Builds/Windows/Trollers Town.exe` |
| PC Windows ARM64 | [Windows ARM64](https://github.com/crm107-ua/trollers-town/raw/refs/heads/main/Builds/Paquetes/Trollers-Town-Windows-ARM64.zip) · 108,6 MiB | `Builds/Windows-ARM64/Trollers Town.exe` |

La carpeta superior de cada ZIP incluye la [guía](../LEEME.md), el estado, el callejero, los créditos y la licencia del modelo facial. Conserva junto al ejecutable de Windows los archivos y carpetas que lo acompañan. Mac lleva firma local sin notarización. Se probó el arranque en un M1 Pro. Queda por probar la ejecución en Windows y en Mac Intel.

## Obtener los ZIP desde Git

Los paquetes se guardan en [Paquetes](Paquetes) con Git LFS. El clon de desarrollo omite la descarga automática de estas aplicaciones. Desde la raíz puedes pedir un solo archivo. Sustituye el nombre por el de tu plataforma.

```sh
git lfs pull --include="Builds/Paquetes/Trollers-Town-Windows.zip" --exclude=""
```

Para descargar y verificar los tres, ejecuta `python3 scripts/setup.py --packages`. El script calcula [SHA-256](Paquetes/SHA256SUMS), comprueba la integridad del ZIP y busca las dos escenas y el ejecutable. En PowerShell usa `py -3` en lugar de `python3`.

## Preparar una actualización

Genera el juego según [Pruebas y compilaciones](../docs/PRUEBAS.md). Usa las carpetas de compilación limpias de Unity. Revisa su contenido antes de empezar. El [empaquetador](../scripts/pack.py) sustituye los ZIP seleccionados en `Builds/Paquetes` y actualiza sus entradas en `SHA256SUMS`. Primero genera las copias temporales y comprueba su integridad. Mantén una copia de cualquier entrega local pendiente de guardar.

| Objetivo | Comando |
| --- | --- |
| Preparar los tres ZIP desde macOS | `python3 scripts/pack.py mac windows windows-arm64` |
| Actualizar solo Windows x64 desde Windows | `py -3 scripts/pack.py windows` |
| Comprobar todos los ZIP presentes | `python3 scripts/check.py --packages` |

Para mantener una sola plataforma en un clon nuevo, descarga las demás con `scripts/setup.py --packages` **antes** de crear tus paquetes. El script de empaquetado incluye los cinco documentos de la raíz, las dos escenas y los archivos de ejecución. Excluye los directorios de respaldo de Unity. Comprueba la arquitectura de los ejecutables y de UnityPlayer en Windows. En Mac comprueba las dos arquitecturas, el permiso de ejecución y la firma con `codesign` antes de comprimir y después de extraer con `ditto`.

Prueba el arranque en el equipo de destino y registra la arquitectura, el sistema y el resultado. Revisa las sumas y los cambios de documentación. Añade los ZIP y el manifiesto al mismo commit, comprueba `git lfs status` y verifica la entrega descargándola desde otro clon.

Las compilaciones locales descomprimidas se mantienen fuera del índice. Las etiquetas de versión permiten recuperar los paquetes de cada entrega.
