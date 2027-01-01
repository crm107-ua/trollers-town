# Pruebas y compilaciones de Trollers Town

El proyecto de Unity está en `"Trollers Town"`. Ejecuta los comandos desde la raíz del repositorio, donde se encuentran `"scripts"` y `"docs"`. Usa Unity **6000.7.1f1** y Python 3.8 o posterior. El script solo usa la biblioteca estándar de Python.

## Relieve y accesos · 0.11.3

Sigue la [ruta de inspección](IBI-INSPECCION.md). El control estático de las sendas se ejecuta con `python3 -B "Trollers Town/Tools/Cartografia/verificar_senderos.py"`. El ensayo físico en una copia cerrada del proyecto usa Unity en modo batch, con `-nographics -quit -executeMethod TT.AccesosIbiQA.Run`. No abre el cliente nativo.

## Inspección comercial en WebGL · 0.11.2

Ejecuta `python3 scripts/check.py --packages` y revisa las [fuentes de cada portal](IBI-POIS.md). El control de los [paños](IBI-FRENTES.md) compara los extremos y el margen de los umbrales con la acera. La geometría general y las colisiones del hotel se revisan aparte en [Hotel Plata](IBI-HOTEL.md).

En **Paseo libre**, pulsa **K** para reiniciar y avanza con **J**. Espera a que se retire el mensaje de la parada y camina hacia la fachada para comprobar los elementos pequeños. Cambia la luz con **U**.

| Paradas | Comprobación |
| --- | --- |
| 1–3 | Iglesia y plaza, placa de piedra del Casal y puerta de dos hojas |
| 4–5 | Placa Los Arge con foco y galería de tres arcadas del Archivo |
| 6–7 | Siglas de M2, letrero de RNB hacia M4 y piedra del bajo de M6 |
| 8–9 | Cambio de sentido, encuentros con las calles laterales y zócalos |
| 10–11 | Bajo azul de Maseros, placa vertical, medallón, farmacia y brillo nocturno de la cruz por ambas caras |
| 12–13 | Anuncios de Guillem y rótulo de Boca Pizza fijado al balcón |
| 14 | Toldos de La Palla, vitrina y mesas |
| 15–16 | Marquesina, vestíbulo, giro de Sant Roc y rótulos del hotel |

Abre los registros del navegador. La compilación informa de 12 fichas, 15 recortes de atlas, 57 paños y 128 huecos. El paso siguiente a Sant Roc vuelve a la iglesia. Las vistas de **J** son de inspección y no acreditan medidas reales.

## Sector 1 y sonido en WebGL · 0.11.1

1. Carga la página. El título precede al menú y el altavoz aparece a la izquierda de **trollers.es**. Comprueba el botón y la tecla **M**. En **Más opciones → Ajustes** silencia por separado Música, Ambiente, Sonidos y avisos y Efectos. Guarda una combinación y recarga. Verifica los cuatro niveles y vuelve a la mezcla inicial. Repite desde la pausa.
2. En **Paseo libre**, pulsa **J** una vez por vista y coteja los [cinco encuadres](IBI-FRENTES.md). Mirando de frente a la iglesia, el reloj debe quedar a la derecha. Comprueba que las placas se leen, **D** desplaza a la derecha y **→** gira en sentido horario. El rumbo del radar aumenta en ese giro. **K** salta al mirador y restablece el recorrido.
3. Recorre ambos sentidos de 1A, 1B y 1C prestando atención a los bordillos, las esquinas de los solares y los desagües. Compara los desniveles con el [perfil](IBI-PLAN.md). Registra por separado los saltos de colisión, los de textura y las medidas pendientes.
4. Desde la raíz, ejecuta las comprobaciones siguientes. La primera recorre los ejes y los nudos con la malla local del IGN. La segunda requiere el modelo completo de Git LFS y comprueba la correspondencia de frentes, las medianeras, los aleros y la altura del umbral en la malla. Ninguna de las dos acredita la exactitud de las referencias visuales.

```sh
python3 -B "Trollers Town/Tools/Cartografia/tramos.py" --check
python3 -B "Trollers Town/Tools/Cartografia/verificar_frentes.py"
```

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
| A19 · Cambio de gabinete en Play | «OK A19» comprueba el relevo de 18 avatares y sus dobles, sin perder noche, cámara, mochila ni carga. Comprueba el traje de Formación de El Limón y su doble. Examina pesos, dimensiones de huesos, caída de los brazos en reposo, malla compartida, una submalla, hasta 8.000 vértices y 15.500 triángulos. Deforma 108 poses de reposo, marcha, esprint, salto, asiento y agarre. Con ambas bases a 30, 60 y 120 Hz mide talón, antepié y punta sobre la malla deformada en plano. Por pie exige más de 0,1 s de contacto acumulado en dos segundos, deslizamiento medio en el plano inferior a 0,36 m/s en apoyo, impulso y entrada de talón en marcha. Rechaza marcas 12 mm o más bajo el plano. Revisa amplitud de brazos y piernas, continuidad de la cabeza, curva de 90°, frenada, reanudación e inversión con carga. Se alternan dos alturas de mirada y se comprueba la velocidad angular de la cabeza, el cuello y las manos al agarrar y soltar, además del cierre y reapertura de los dedos. Repite con colisión física en plano y en rampas de ±12° a 30, 60 y 120 Hz con ambas bases. Combina una curva de 90° con frenada, inversión en plano y parada. En cada secuencia de tres segundos se exigen más de 0,35 s de contacto por pie y menos de 0,28 m/s de deslizamiento tangencial medio entre muestras consecutivas en apoyo. Añade un cambio lateral de sentido con carga y tres peldaños de 15 cm de altura y 54 cm de fondo en ambos sentidos. Cada pie debe sumar más de 0,35 s de contacto y menos de 0,16 m/s de deslizamiento medio. En escalones comprueba los 200 vértices del calzado contra la altura local, con menos de 12 mm de penetración y al menos una zapatilla a menos de 7 cm del suelo al caminar. Completa con revisión visual en Paseo libre, N para Aceras, A y D para cambiar de sentido. |

Detén **Play** al terminar. Para inspeccionar el itinerario sin encargos abre **Trollers → Abrir paseo por Ibi** y vuelve a pulsar **Play**.

## Regresión de presentación y combate

Desde la portada inicial ejecuta **Trollers → Pruebas → Plaza, clima y combate en Play**. `Friday.VerifyPlaza()` comprueba movimiento de los vecinos, lluvia y secado, invariancia del reloj, impacto bloqueado por una pared y seis impactos sobre rivales con los dos ajustes de efectos. Vuelve al menú sin liquidar recibos.

- En **Trollers → Pruebas → Comprobar todas las rasantes de Ibi**, el informe del prefab debe terminar en APTO y desglosar los vanos fuera del terreno. En la portada en Play ejecuta **Presentación y anclaje en Play**. Comprueba los siete shaders y los mapas de color y normales.
- En **Paseo libre**, espera unos segundos. Verifica los apoyos de los peatones, las frenadas, el giro al cambiar de sentido, la reacción a una carrera y el cruce de la plaza. No deben bloquear los encargos. Alterna día y noche con U y lluvia y sol con Y. Espera cuatro segundos para mojar el suelo y medio minuto para que se seque. Compara los [planos de control](DIRECCION-ARTISTICA.md).
- En **Más opciones → Combate en la plaza**, prueba disparo contra un muro, recarga, cambio de arma, caída de los tres rivales, reinicio y derrota. Cambia de personaje con P y alterna cámaras. Repite con el desmembramiento activado. El efecto se limita a rivales. Al volver al viernes, la partida debe arrancar sin armas y con el perfil intacto.
- En la [versión web](WEB.md) prueba la portada, las teclas Y y U, la captura del ratón y la recuperación tras cambiar de pestaña. Comprueba el lienzo redimensionando la ventana.

## Generar las aplicaciones

Instala en Unity Hub el módulo de compilación del destino que quieras generar. Cierra el proyecto en el editor antes de ejecutar el comando. Los cuatro destinos usan `"Assets/Scenes/Viernes.unity"` y `"Assets/Scenes/CascoAntiguo.unity"`. Elige el que necesites. Si quieres conservar una versión anterior, guarda una copia antes de compilar en la misma ruta.

| Destino | Comando | Salida desde la raíz |
| --- | --- | --- |
| [WebGL](WEB.md) | `python3 scripts/unity.py web` | `Builds/Web/index.html` servido con `python3 scripts/web.py --local --open` |
| macOS | `python3 scripts/unity.py mac` | `"Builds/Mac/Trollers Town.app"` |
| Windows x64 | `python3 scripts/unity.py windows` | `"Builds/Windows/Trollers Town.exe"` |
| Ubuntu x64 | `python3 scripts/unity.py ubuntu` | `"Builds/Ubuntu/Trollers Town.x86_64"` |
| Windows ARM64 | `python3 scripts/unity.py windows-arm64` | `"Builds/Windows-ARM64/Trollers Town.exe"` |

Los métodos `TT.Workshop.Web`, `TT.Workshop.Mac`, `TT.Workshop.Windows`, `TT.Workshop.WindowsArm64` y `TT.Workshop.Ubuntu` registran el resultado de Unity. El script exige que el registro indique `Succeeded` y cero errores, y que exista la salida esperada. La web se genera con el script en una copia separada. Para compilar los otros destinos desde el editor, usa **Trollers → Compilar → macOS**, **Windows x64** o **Windows ARM64** con Play detenido.

La compilación no ejecuta el juego. Ábrelo en el sistema de destino, entra en una partida y comprueba el movimiento, el mapa y el regreso al menú. En Windows conserva el ejecutable junto al resto de la carpeta de compilación.


## Qué cubre la integración continua

El flujo [Estructura del proyecto](../.github/workflows/estructura.yml) ejecuta `python3 scripts/check.py --ci` en Linux, Windows y macOS. Se comprueba también que los cuatro asistentes de terminal puedan iniciarse. El flujo revisa rutas y enlaces, GUID, metadatos de Unity, referencias de escenas, índices del reparto, documentos duplicados, versiones de paquetes, manifiestos y punteros LFS. No consume una licencia de Unity. El contenido de los recursos grandes se comprueba localmente con `python3 scripts/setup.py --packages`.

En las pruebas por lotes de 0.8 en macOS, el índice de búsqueda del editor emitió una excepción de `UnityEditor.Search.SearchDatabase` al arrancar y el proceso de Package Manager comunicó `EPIPE` al cerrar. Las pruebas de Play se completaron y el proceso del editor salió con código 0. El arranque del ejecutable independiente de Mac quedó libre de estas incidencias. Revisa las trazas de cada ejecución para distinguir errores de código del juego de problemas del editor.

En una primera importación sin gráficos, Unity puede vaciar la lista temporal `m_RuntimeSettings.m_List` en `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`. Revisa el diff y deja ese cambio fuera de la propuesta si el trabajo no modifica el renderizado. Mantén siempre la configuración real de URP bajo control de versiones.

## Entrega 0.11 · Navegador

1. Carga desde el dominio. Comprueba la carga, la entrada a la portada y el nombre predeterminado de El Limón. En Paseo libre pulsa **J** y **K**. Revisa la plaza, las cumbres y el aviso dorado. Acércate al borde en diagonal para comprobar el deslizamiento lateral.
2. En dos pestañas crea una sala, copia la invitación y únete con otro personaje. Pulsa **Intro**, escribe con acentos y activa el envío. El otro jugador debe ver el nombre del remitente y el mensaje. Comprueba que **Esc** cancele únicamente el texto. Abandona la primera pestaña y confirma el relevo de anfitrión.
3. En Zombis normal con dos jugadores cuenta ocho infectados al inicio. Si se desconecta uno, conserva los infectados visibles y las bajas y recalcula los pendientes. Revisa la velocidad, el gasto de energía y la derrota colectiva.

Con dos clientes WebGL en el dominio público se comprobó la recepción del mensaje en ambos modos. Al abandonar El Limón, Roberto pasó a ser anfitrión. La derrota conjunta mostró «Ha caído el equipo» y el estado del servidor volvió a tres salas libres. La comprobación de la 0.11 en navegador no incluye el arranque en Windows o macOS.

## Entrega 0.10

- **Anfitrión**. En cada modo crea una sala, completa sus cinco plazas e intenta entrar con un sexto cliente. Libera una plaza. Al salir el anfitrión debe cambiar la insignia sin cambiar de semilla. Cierra las demás conexiones y verifica en `/health` que la sala vuelva a cero.
- **Marcador**. Compara los dos clientes al disparar y reanimar. Las sondas cotejan puntos, autor, víctima, arma, dirección y consumo de botiquines. Las muestras repetidas conservan el número de secuencia.
- **Escenario**. [PlazaSolids.cs](../Trollers%20Town/Assets/Trollers/Runtime/PlazaSolids.cs) comparte el contorno físico del quiosco, el pretil y la columna. La nueva exportación cambió tres de los 87 sitios centrales. `TestPlazaCover` comprueba el acceso, la trayectoria y los suministros. `TestDetour` verifica ambos trayectos desde los 87 sitios.
- **Presentación**. Prueba los 14 shaders en Unity y los cinco modos. Comprueba [la brasa de El Limón](imagenes/ElLimon.png), [cinco impactos en el mismo portal](imagenes/Impactos.png), el cambio de luz independiente en Zombis y la visibilidad de la clasificación.
- **Navegador**. La sesión pública de prueba pasó la comprobación automática y llegó al menú. Se creó una sala y se comprobó el enlace. El lienzo ocupó el área de las ventanas de 1280 × 720, 1024 × 768 y 1550 × 690. Las comprobaciones sin sesión de navegador devolvieron 403.
- **Editor**. La ejecución aislada completó la secuencia en Play con código 0. El registro contiene una excepción de indexación de Unity Search y un aviso de tubería cerrada del gestor de paquetes durante el apagado. Vigila que no aparezcan durante la partida en una compilación.

## Salas y suministros en 0.9

En una copia cerrada, prepara [el servidor](../server/README.md) con los datos del mismo commit y ejecuta desde `server/` los comandos siguientes. Para el segundo bloque el servidor de QA debe estar escuchando en el puerto indicado. La sonda crea jugadores temporales en una sala vacía.

```sh
go vet ./...
go test -race ./...
```

```sh
go run ./cmd/probe -url ws://127.0.0.1:4644/v1
go run ./cmd/horde -url ws://127.0.0.1:4644/v1
go run ./cmd/revive -url ws://127.0.0.1:4644/v1
go run ./cmd/invite -url ws://127.0.0.1:4644/v1
```

1. Crea una sala en **Todos contra todos** desde el navegador en el puerto 4644 y usa **Túnel local** desde el ejecutable de escritorio para entrar en ella. Verifica los dos contadores. Intenta entrar con el personaje del primer jugador y comprueba «Ya elegido». Entra con otro. Cambia de personaje con **P** y confirma que se actualiza en la otra pantalla.
2. Acerca a ambos a una caja. Pulsa **E** en ambos clientes y confirma que el objeto desaparece para los dos y la recompensa solo llega a uno. Repite con munición. Tras 18 a 30 segundos debe haber una nueva recogida en la zona.
3. Comprueba el escudo al aparecer y al disparar. Revisa línea de tiro con y sin una pared, recarga, puntuación, cámara y los cuatro segundos hasta reaparecer. Sal desde el menú y comprueba que la última desconexión deja el hueco disponible.
4. Repite en **Zombis**. Los aliados se ven en azul y los infectados en rojo. Confirma la ausencia de fuego amigo. Comprueba el descanso, aparición de cajas, reanimación en ronda nueva y derrota compartida. En la ronda cinco debe verse un grupo de cuatro trazos atravesado por el quinto.
5. Abre otra vez el modo individual. Comprueba la ruta del móvil, la pausa y que los recibos no cambien tras combatir. Revisa el [radar](RADAR.md) y [los cinco modelos](ARMAS.md).
6. En pruebas de despliegue registra por separado lector WebGL, cliente nativo, puerto de aplicación, proxy y dominio. Un HTTP 200 para la página por sí solo no prueba la conexión de salas.
7. Con un apodo con acentos y espacios crea Zombis en Difícil. Pulsa **I** y abre la dirección en otro navegador. Verifica número, dificultad, bloqueo de personaje y nombre del segundo jugador sin apodo con **Tab**. Vacía la sala, crea otra en el mismo sitio y comprueba la caducidad de la primera URL.
8. Recoge dos botiquines. Verifica el icono turquesa, el límite de dos, los avisos de aliado caído y la reanimación con **F**. Prueba fuera de alcance y detrás de una pared. Verifica 65 de salud, tres segundos de protección, equipo intacto y un solo gasto. Con todos caídos y botiquines restantes debe mostrarse el resultado.
9. En los cinco modos, alterna **V** tres veces y mantén y suelta el botón derecho desde tercera persona. Verifica la vuelta a la cámara inicial. Comprueba el enfoque de cada arma y el giro de objetos del viernes. Escucha el cambio de música al acercarse los enemigos, durante el descanso y al final.

La revisión de 0.9 incluyó dos clientes en la misma sala, apodos Unicode y lectura del enlace, tanto en el editor con un segundo cliente de prueba como con dos pestañas WebGL a través del puerto 4644. En WebGL, el segundo cliente recibió la ruta con los mismos parámetros a través del túnel. En un navegador integrado puede fallar la captura del puntero. Verifica también el giro con flechas. La sonda de reanimación usa los puntos y muros exportados para rodear obstáculos. Ejecuta las pruebas con los datos del mismo commit que el servidor. Para revisar el audio se incluye una [muestra de transición](audio/La-ultima-luz.mp3) generada con las pistas del juego y una curva de intensidad simulada.

La prueba en Play de 0.9 reprodujo el aviso del índice de búsqueda del editor mencionado arriba. El proceso de pruebas finalizó con código 0 y detectó a un segundo cliente mediante el transporte nativo.
