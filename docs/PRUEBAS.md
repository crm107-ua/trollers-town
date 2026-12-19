# Pruebas y compilaciones de Trollers Town

El proyecto de Unity está en `"Trollers Town"`. Ejecuta los comandos desde la raíz del repositorio, donde se encuentran `"scripts"` y `"docs"`. Usa Unity **6000.7.1f1** y Python 3.8 o posterior. El script solo usa la biblioteca estándar de Python.

## Preparar el clon

1. Ejecuta `python3 scripts/setup.py` para instalar Git LFS en el clon y descargar los recursos antes de abrir el proyecto. El comando requiere tener Git LFS en el equipo.
2. Ejecuta `python3 scripts/unity.py rules --check`. En Windows puedes sustituir `python3` por `py -3`.
3. Comprueba que el editor está activado y cierra cualquier instancia que tenga abierto este proyecto. La primera ejecución puede tardar mientras Unity importa los recursos y resuelve los paquetes.

La opción `--check` comprueba la versión declarada, los archivos de paquetes, las dos escenas, los recursos principales del mapa y de los personajes, sus metadatos y la entrada de C# elegida. Detecta punteros de Git LFS pendientes. No abre Unity ni ejecuta pruebas.

## Probar las reglas por lotes

```sh
python3 scripts/unity.py rules
```

El script busca el editor en la ubicación habitual de Unity Hub. Si lo instalaste en otra carpeta, indica el ejecutable de la versión del proyecto con `--unity` o mediante la variable de entorno `UNITY_EDITOR`. En macOS también puedes indicar el paquete de la aplicación.

```sh
python3 scripts/unity.py rules --unity "/Applications/Unity/Hub/Editor/6000.7.1f1/Unity.app"
```

La entrada `TT.RulesTests.CheckInEditor` ejecuta las reglas en modo por lotes con `-batchmode -nographics -quit`. Comprueba, entre otros casos, el reloj a 30 y 60 imágenes por segundo simuladas, los decretos y cartas con 100 semillas, las necesidades, las recompensas y la recuperación de un perfil temporal. La prueba de reglas cubre los tres personajes iniciales. El ensayo del reparto de 18 personajes se realiza en Play.

El script imprime la ruta de un registro nuevo en `"Trollers Town/Logs"`. Devuelve **0** cuando Unity termina correctamente y el registro contiene el resumen de comprobaciones correctas. Si devuelve otro código, revisa el primer error del registro. Si falló antes de abrir Unity, consulta el mensaje de la terminal.

También puedes ejecutar las reglas en el editor desde **Trollers → Pruebas → Reglas de la noche**.

## Comprobar la partida en el editor

Abre `"Trollers Town"` en Unity, elige **Trollers → Abrir el viernes** y pulsa **Play**. Ejecuta cada ensayo desde **Trollers → Pruebas** y revisa la consola después de cada uno. Hazlo desde el menú inicial porque los ensayos de recorrido y gabinete sustituyen la partida activa y vuelven al menú.

| Ensayo | Qué comprobar en la consola |
| --- | --- |
| Comprobar las calles en Play | El informe muestra tramos, apoyos y servicios, sin excepciones por obstáculos, falta de suelo o accesos bloqueados. |
| Recorrido completo en Play | Se verifican las calles, la carga con los tres personajes iniciales, el Suplente, el Pato y el reinicio. El resumen termina con «A08, A09, A10, A15 correctas. Sin cambios en el perfil.». |
| A19 · Cambio de gabinete en Play | El mensaje «OK A19» confirma 18 avatares, sus dobles, 108 poses y la continuidad de la partida durante los cambios. |

Detén **Play** al terminar. Para inspeccionar el itinerario sin encargos abre **Trollers → Abrir paseo por Ibi** y vuelve a pulsar **Play**.

## Generar las aplicaciones

Instala en Unity Hub el módulo de compilación del destino que quieras generar. Cierra el proyecto en el editor antes de ejecutar el comando. Los tres destinos usan `"Assets/Scenes/Viernes.unity"` y `"Assets/Scenes/CascoAntiguo.unity"`. Elige el que necesites. Si quieres conservar una versión anterior, guarda una copia antes de compilar en la misma ruta.

| Destino | Comando | Salida desde la raíz |
| --- | --- | --- |
| macOS | `python3 scripts/unity.py mac` | `"Builds/Mac/Trollers Town.app"` |
| Windows x64 | `python3 scripts/unity.py windows` | `"Builds/Windows/Trollers Town.exe"` |
| Windows ARM64 | `python3 scripts/unity.py windows-arm64` | `"Builds/Windows-ARM64/Trollers Town.exe"` |

Los métodos `TT.Workshop.Mac`, `TT.Workshop.Windows` y `TT.Workshop.WindowsArm64` registran el resultado de Unity. El script exige que el registro indique `Succeeded` y cero errores, y que exista la salida esperada. Para compilar desde el editor, usa **Trollers → Compilar → macOS**, **Windows x64** o **Windows ARM64** con Play detenido.

La compilación no ejecuta el juego. Ábrelo en el sistema de destino, entra en una partida y comprueba el movimiento, el mapa y el regreso al menú. En Windows conserva el ejecutable junto al resto de la carpeta de compilación.


## Qué cubre la integración continua

El flujo [Estructura del proyecto](../.github/workflows/estructura.yml) ejecuta `python3 scripts/check.py --ci` en Linux, Windows y macOS. Se comprueba también que los tres asistentes de terminal puedan iniciarse. El flujo revisa rutas y enlaces, GUID, metadatos de Unity, referencias de escenas, índices del reparto, documentos duplicados, versiones de paquetes, manifiestos y punteros LFS. No consume una licencia de Unity. El contenido de los recursos grandes se comprueba localmente con `python3 scripts/setup.py --packages`.

En una primera importación sin gráficos, Unity puede vaciar la lista temporal `m_RuntimeSettings.m_List` en `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`. Revisa el diff y deja ese cambio fuera de la propuesta si el trabajo no modifica el renderizado. Mantén siempre la configuración real de URP bajo control de versiones.
