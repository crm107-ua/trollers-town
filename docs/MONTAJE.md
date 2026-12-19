# Montaje desde un equipo nuevo

Usa **Unity 6000.7.1f1** con una licencia de editor activa. La revisión se conserva en [ProjectVersion.txt](../Trollers%20Town/ProjectSettings/ProjectVersion.txt). Las versiones de URP, Input System y Pipeline están en [manifest.json](../Trollers%20Town/Packages/manifest.json) y [packages-lock.json](../Trollers%20Town/Packages/packages-lock.json). Deja que Package Manager las resuelva durante la primera importación.

Para jugar en el navegador sin instalar Unity, sigue la [guía web](WEB.md). El proyecto completo permite editar y volver a compilar el juego.

## Clonar y abrir

Para clonar por HTTPS usa los comandos del [inicio](../README.md). Con una clave SSH configurada en GitHub también puedes ejecutar lo siguiente.

```sh
git clone git@github.com:crm107-ua/trollers-town.git
cd trollers-town
python3 scripts/setup.py
```

El script ejecuta Git LFS en el ámbito de este repositorio, descarga la ciudad y los rostros, y comprueba los datos sin modificar las escenas. En Windows usa `py -3`. En cualquier equipo puedes comprobar la versión con `git lfs version`.

| Objetivo | Comando en la raíz |
| --- | --- |
| Montar y abrir el viernes | `python3 scripts/setup.py --open` |
| Abrir con instalación personalizada | `python3 scripts/setup.py --open --unity "/ruta/al/ejecutable/Unity"` |
| Probar las reglas con el proyecto cerrado | `python3 scripts/setup.py --rules` |
| Verificar sin conexión tras la descarga | `python3 scripts/check.py` |
| Obtener los cuatro ZIP y comprobar su integridad | `python3 scripts/setup.py --packages` |
| Ejecutar las comprobaciones ligeras de GitHub | `python3 scripts/check.py --ci` |

En el Hub usa **Añadir proyecto desde disco** y selecciona `Trollers Town`. Debe contener `Assets`, `Packages` y `ProjectSettings`. Cuando termine la importación, abre `Assets/Scenes/Viernes.unity`. La escena de muestra se conserva fuera de la compilación.

Para trabajar sin Python, si ya tienes Git LFS, sitúate en la raíz y ejecuta estos comandos antes de abrir el proyecto.

```sh
git lfs install --local
git lfs pull
git lfs ls-files --size
```

Los archivos `IbiUrbano.asset` y `Rostros.asset` deben aparecer con asterisco. Un guion indica que el archivo sigue siendo un puntero. Los ZIP tienen guion hasta que se solicitan. La selección está en [la configuración de Git LFS](../.lfsconfig).

## Comprobación visual

1. En el menú inicial abre **P**, selecciona un personaje, gira el modelo y confirma con **Enter**.
2. Selecciona **Paseo libre**. Se debe ver la fuente de La Palla, el plátano de tronco dividido y el quiosco con barriles.
3. Abre **Tab**, cambia las tres escalas y vuelve a la calle. Pulsa **V** y luego **P**. Al confirmar otro personaje debes conservar el lugar y la cámara.
4. Vuelve al menú. Inicia el viernes con la semilla **2712**. La primera indicación debe dirigirte al pedido K en la Tartana.

## Resolver problemas habituales

| Síntoma | Acción |
| --- | --- |
| El mapa está vacío o Unity muestra un error al cargar los rostros | Cierra el proyecto, instala Git LFS y repite el montaje. Si descargaste el ZIP de código, usa un clon. Los punteros pesan unos pocos bytes. |
| Falta el menú Trollers | Revisa la primera incidencia de compilación en Console y la instalación de la versión exacta. La importación inicial puede tardar varios minutos. |
| Error al instalar un hook de Git LFS | Revisa el hook preexistente con tu equipo. Integra la llamada de Git LFS conservando las funciones anteriores. |
| El editor ya está abierto | En el editor activo usa el menú Trollers. Las pruebas por lotes requieren cerrar esa copia o usar otro clon. |
| Falla la compilación para otra plataforma | Añade el módulo correspondiente desde Unity Hub. Para generar Windows desde Mac se usó Windows Build Support (Mono). |
| El material de una escena se ve rosa | Comprueba el paquete URP, la consola, los shaders en Resources y la configuración de calidad. Espera a que se compilen los shaders. |
| Git muestra muchos cambios al abrir Unity | Verifica la versión y revisa el diff con [la guía de pruebas](PRUEBAS.md). Conserva los cambios deliberados y separa el ruido de importación. |

La cuenta del equipo en Unity Cloud y los servicios opcionales de IA son independientes de las pruebas locales. Para trabajar con los modelos y calles ya preparados tampoco hace falta descargar de nuevo las fuentes de cartografía. La [guía de generadores](../Trollers%20Town/Tools/LEEME.md) cubre los procesos opcionales.
