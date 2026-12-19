# Aplicaciones de One More Friday 0.7.0

Elige una descarga y extrae el ZIP completo. Puedes jugar sin instalar Unity.

| Equipo | Archivo | Qué abrir tras extraer |
| --- | --- | --- |
| Mac con Apple Silicon o Intel | [Mac universal](https://github.com/crm107-ua/trollers-town/raw/refs/heads/main/Builds/Paquetes/Trollers-Town-Mac.zip) · 114 MiB | `Builds/Mac/Trollers Town.app` |
| PC Windows Intel o AMD | [Windows x64](https://github.com/crm107-ua/trollers-town/raw/refs/heads/main/Builds/Paquetes/Trollers-Town-Windows.zip) · 113 MiB | `Builds/Windows/Trollers Town.exe` |
| PC Windows ARM64 | [Windows ARM64](https://github.com/crm107-ua/trollers-town/raw/refs/heads/main/Builds/Paquetes/Trollers-Town-Windows-ARM64.zip) · 109 MiB | `Builds/Windows-ARM64/Trollers Town.exe` |

La carpeta superior de cada ZIP incluye la [guía](../LEEME.md), el estado, el callejero, los créditos y la licencia del modelo facial. Conserva junto al ejecutable de Windows los archivos y carpetas que lo acompañan. Mac lleva firma local sin notarización. Se probó el arranque en un M1 Pro. Queda por probar la ejecución en Windows y en Mac Intel.

## Obtener los ZIP desde Git

Los paquetes se guardan en [Paquetes](Paquetes) con Git LFS. El clon de desarrollo omite la descarga automática de estas aplicaciones. Desde la raíz puedes pedir un solo archivo. Sustituye el nombre por el de tu plataforma.

```sh
git lfs pull --include="Builds/Paquetes/Trollers-Town-Windows.zip" --exclude=""
```

Para descargar y verificar los tres, ejecuta `python3 scripts/setup.py --packages`. El script calcula [SHA-256](Paquetes/SHA256SUMS), comprueba la integridad del ZIP y busca las dos escenas y el ejecutable. En PowerShell usa `py -3` en lugar de `python3`.

## Publicar una actualización

1. Genera el juego según [Pruebas y compilaciones](../docs/PRUEBAS.md). Guarda el contenido de cada plataforma dentro de su ruta de distribución. Excluye los directorios de depuración y las carpetas de respaldo que crea Unity.
2. En Mac, conserva el paquete de aplicación completo y su permiso de ejecución. Comprueba la firma y vuelve a comprobarla tras extraer el ZIP. En Windows, verifica la arquitectura del ejecutable y de sus bibliotecas.
3. Reemplaza únicamente los paquetes que hayas probado. Actualiza el manifiesto desde `Builds/Paquetes` con `shasum -a 256 *.zip > SHA256SUMS` en macOS o `sha256sum *.zip > SHA256SUMS` en Linux.
4. Ejecuta `python3 scripts/check.py --packages` desde la raíz. Registra el equipo, la arquitectura y el resultado del arranque. Revisa `git lfs ls-files` antes de enviar los ZIP.

Las compilaciones locales descomprimidas se mantienen fuera del índice. Las etiquetas de versión permiten recuperar los paquetes de cada entrega.
