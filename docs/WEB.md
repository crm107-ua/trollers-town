# Probar Trollers Town en el navegador

## Descargar y abrir sin Git ni Unity

Descarga [Trollers Town para navegador](https://github.com/crm107-ua/trollers-town/raw/refs/heads/main/Builds/Paquetes/Trollers-Town-Web.zip) y extrae el ZIP. En esa carpeta abre una terminal y ejecuta `python3 web.py --open` en Mac o `py -3 web.py --open` en Windows. El servidor usa solo la biblioteca estándar de Python.

## Jugar desde un clon sin abrir Unity

Necesitas Git LFS, Python 3.8 o posterior y un navegador con WebGL 2 y aceleración gráfica. El juego admite teclado y ratón en escritorio y controles táctiles multitáctiles en Android, iOS y navegadores con pantalla táctil. En Windows cambia `python3` por `py -3`. En macOS o Linux puedes ahorrar la descarga de los recursos del editor con el siguiente clon.

```sh
GIT_LFS_SKIP_SMUDGE=1 git clone https://github.com/crm107-ua/trollers-town.git
cd trollers-town
python3 scripts/web.py --open
```

Si ya tienes la carpeta del juego, basta el último comando desde la raíz. También puedes abrir **Jugar en navegador.command** en macOS o **Jugar en navegador.cmd** en Windows. [El servidor](../scripts/web.py) activa Git LFS solo en ese clon y pide únicamente el ZIP web si el archivo todavía es un puntero. Verifica el SHA-256 y sirve los archivos directamente desde el ZIP. Por defecto escucha en [el equipo local](http://127.0.0.1:8765/). Cierra la prueba con **Ctrl+C** en la terminal. Si el puerto está ocupado, usa `--port 8766`.

1. Espera la portada con el personaje en la plaza. Haz clic dentro del juego para activar sonido y ratón. Usa las flechas y **Intro** para elegir entre **El viernes**, **Todos contra todos**, **Zombis**, **Paseo libre**, **Personajes** y **Más opciones**.
2. En **Paseo libre**, mueve al personaje con **WASD** y la cámara con el ratón. Usa **P** para elegir a otro miembro, **Y** para el tiempo y **U** para la luz.
3. Pulsa **Esc** para abrir el menú. En solitario se pausa el juego. En línea la partida continúa. Si el navegador consume la primera pulsación para soltar el cursor, vuelve a pulsar la tecla. También hay un botón de pantalla completa y el atajo **Ctrl+Intro**.
4. En **Más opciones** puedes iniciar **Combate en la plaza** sin conexión contra tres rivales ficticios. Los efectos de desmembramiento están apagados al arrancar. [Controles completos](../LEEME.md).

El perfil web depende del almacenamiento del navegador y del origen. Usa el mismo navegador, dirección y puerto para recuperar el perfil. Borrar datos del sitio o usar navegación privada puede eliminar los recibos. La versión de escritorio conserva su propio perfil.

## Cámara y teclado

En el viernes, el paseo y los combates, **V** recorre tres vistas en este orden. Empiezas en **tercera persona**, pasas a **primera persona** y después a **mira**. Pulsa **V** otra vez para volver a la vista exterior. Mantén el botón derecho para apuntar temporalmente. Si llevas una carga en las manos, el mismo botón gira la pieza.

Si el visor limita el ratón al lienzo, mantén **←** o **→** para girar sin parar. Con **↑** y **↓** miras arriba y abajo. El giro se vuelve más lento al ampliar la imagen. **L** enciende y apaga la linterna. En **Paseo libre** y **El viernes**, pulsa **Tab** para consultar el móvil.

## Controles táctiles en móvil

En una pantalla táctil los controles aparecen automáticamente al entrar en una partida. El dedo izquierdo usa el joystick virtual y el derecho gira la cámara. Los botones no dependen de eventos de teclado sintéticos, por lo que funcionan también en WebGL móvil.

| Zona | Acción |
|---|---|
| Joystick inferior izquierdo | Caminar en cualquier dirección |
| **CORRE** | Mantener para correr mientras haya energía |
| Deslizar en la zona derecha | Mirar alrededor |
| **FUEGO** / **MIRA** | Disparar / apuntar en primera persona |
| **ARMA** / **REC** | Cambiar de arma / recargar |
| **USA** / **BOT** | Interactuar y recoger / usar botiquín |
| **SALTA** | Saltar |
| **VISTA**, **LUZ**, **CHAT**, **PAUSA** | Cambiar cámara, linterna, chat de sala y menú |

Los dedos pueden combinarse. Por ejemplo, mantén **MIRA** y **FUEGO** mientras mueves el joystick. El minimapa y los nombres de sala conservan la misma posición en vertical y horizontal. En Safari iOS y Chrome Android conviene añadir el juego a pantalla completa para dejar espacio al joystick.

## Salas en línea y conexión local

En la portada elige **Todos contra todos** para competir o **Zombis** para cooperar. Los dos modos comparten **3 salas de hasta 5 jugadores**.

1. El **apodo** es opcional. Admite hasta 16 caracteres entre letras, números, espacios, punto, guion y guion bajo. Si lo dejas vacío se muestra el nombre del personaje. Pulsa **Intro** para dejar de escribir y volver a usar los atajos.
2. En **Zombis**, elige **Fácil**, **Normal**, **Difícil** o **Extrema** antes de crear la sala. El nivel cambia el número de infectados, su salud, daño, velocidad e intervalos de aparición y ataque. Al unirte se aplica la dificultad de la sala. Consulta las [cifras de la primera ronda](../LEEME.md#zombis).
3. Pulsa **Crear** en una sala libre o **Unirse** en una del modo elegido. También puedes pulsar **1**, **2** o **3**. Si la fila dice **Otro modo**, vuelve a la portada y selecciona el modo de tus compañeros.

El mismo personaje solo puede estar una vez en cada sala. Pulsa **Ya elegido** para abrir el selector, elige otro personaje, confirma con **Intro** y pulsa **Unirse**. Puedes usar **P** en la lista de salas o durante la partida. El menú y el selector dejan la partida en marcha.

Empiezas con Centella y un escudo de 3 segundos. Mantén **Mayús** para correr y suéltala para recuperar energía. En **Todos contra todos** disparar cancela el escudo y reapareces 4 segundos después de caer.

### Ver jugadores y compartir la partida

Mantén **Tab** para ver el modo, la dificultad de Zombis y la lista de jugadores con su apodo, personaje, salud y bajas. Suelta **Tab** para cerrar el panel.

- **Para invitar**, usa el botón dorado de la barra inferior de la web. También puedes pulsar **I** durante la partida o abre **Esc → Compartir sala**. Si el navegador bloquea el portapapeles, aparece el enlace seleccionado. Pulsa **Copiar enlace** o usa **Ctrl+C** en Windows y Linux o **⌘C** en Mac. Pega la dirección en tu conversación.
- **Para entrar**, abre el enlace, elige un personaje libre y pulsa **Unirse** o **Intro**. Si estabas escribiendo el apodo, la primera pulsación de **Intro** cierra el campo. La invitación no reserva una plaza.
- Si aparece **Enlace caducado**, la partida original ya no está disponible. Pide otra invitación o pulsa **Ver todas** para buscar una sala. Otra partida puede reutilizar el mismo número de sala.

### Reanimar a un compañero en Zombis

Los disparos solo dañan a los infectados y conservas el escudo al disparar. Las marcas de la esquina inferior izquierda cuentan las rondas en grupos de cinco.

- Busca la cruz blanca sobre turquesa en el [radar](RADAR.md). Pulsa **E** junto al botiquín para recogerlo. Puedes guardar hasta **dos**.
- Acércate al rombo naranja de un compañero caído. Pulsa **F** a **3,2 m o menos**, sin paredes entre los dos. El aviso en pantalla indica a qué compañero vas a ayudar. Gastas un botiquín y tu compañero vuelve en ese punto con 65 de salud, 3 segundos de escudo y su inventario.
- Si sigues caído y alguien sobrevive, vuelves automáticamente con 100 de salud y tu inventario al comenzar la ronda siguiente. Se conservan los botiquines.
- Si cae todo el equipo, la partida termina de inmediato. Pulsa **Intro** o **Esc** para volver a la portada. El servidor libera la sala automáticamente tras 50 segundos si alguien permanece en la pantalla de resultados.

### Elegir servidor

El cliente elige la dirección de las salas a partir de la URL de la página. El enlace copiado siempre empieza por `https://game.trollers.es/`. La dirección pública depende de que el dominio y el servicio estén operativos.

| Desde dónde abres el juego | Dirección que intenta usar el cliente |
|---|---|
| Servidor de archivos de Python en `http://127.0.0.1:8765/` o alojamiento web habitual | `wss://game.trollers.es/v1` por defecto |
| [Servidor de partidas local](http://127.0.0.1:4644/) con la compilación web | `ws://127.0.0.1:4644/v1` en el mismo origen |

El servidor de Python solo entrega los archivos web. Su opción `--local` cambia los archivos que sirve, sin cambiar el destino de las salas. Para usar salas locales prepara la compilación en `Builds/Web`, sigue la [guía del servidor de partidas](../server/README.md) y abre el juego desde el puerto `4644`. Cambiar el puerto de `web.py` a `4644` dejaría el juego sin el servicio de salas. En escritorio, el botón de túnel local permite conectarse al puerto `4644` cuando el servidor o el túnel ya está disponible.

Para probar una invitación en un servidor de partidas independiente en tu equipo, copia la invitación y sustituye solo `https://game.trollers.es/` por `http://127.0.0.1:4644/` antes de abrirla en otra ventana del mismo equipo. Conserva los parámetros `sala`, `partida` y `modo`.

### Controles de combate

En combate, busca las cajas en el [radar](RADAR.md) y pulsa **E** para recoger su contenido. Cambia de [arma](ARMAS.md) con **1–5**, la **rueda** o **G**. Dispara con el botón izquierdo, mantén el derecho para apuntar y recarga con **R**. Prueba el visor de Bruma o Trueno con **V** en la vista de mira. **Esc** abre el menú.

Si carga la portada y falla la conexión, comprueba la URL de la página y la petición a `/v1` en la pestaña de red del navegador. La apertura correcta del WebSocket devuelve HTTP 101. Para una prueba local comprueba también [el estado del servidor](http://127.0.0.1:4644/health). El servidor admite páginas locales de desarrollo en `127.0.0.1:8765` y `localhost:8765`. Otro puerto de Python puede cargar el juego y recibir un rechazo de origen al abrir las salas. La descarga de WebGL y la conexión a una sala son operaciones independientes. Las partidas sin conexión permiten seguir jugando.

## Compilar y probar una modificación

Instala **Web Build Support** de Unity 6000.7.1f1 en Hub. Usa un clon de desarrollo con los dos recursos LFS del proyecto. Con ese proyecto cerrado en el editor, ejecuta desde la raíz los dos primeros comandos. Después de probar, para el servidor antes de preparar el ZIP.

```sh
python3 scripts/unity.py web
python3 scripts/web.py --local --open
python3 scripts/web.py --pack
python3 scripts/check.py --packages
```

`--local` sirve el contenido recién compilado de `Builds/Web`. Sin ese argumento se sirve **el ZIP publicado**, aunque haya una compilación diferente en el disco. `--pack` aplica la [portada](../scripts/web/index.html), empaqueta el reproductor y sus atribuciones y actualiza [SHA256SUMS](../Builds/Paquetes/SHA256SUMS). La comprobación de todos los paquetes requiere los ZIP de escritorio descargados.

`TT.Workshop.Web` incluye las dos escenas del juego, usa gzip y habilita caché de datos. El script prepara una copia en `Builds/WebEditor`, conserva su caché y omite en esa copia el paquete opcional AI Inference. Su dependencia App UI incorpora una biblioteca de resaltado TextMate incompatible con el enlazador web. El código del juego funciona sin ella. Los paquetes del proyecto principal se mantienen intactos. Modifica siempre las fuentes de `Trollers Town`. Al compilar de nuevo se regeneran Assets, Packages y ProjectSettings de la copia.

## Inicio y recuperación

La carga HTML muestra el paisaje, el nombre del juego y el progreso. La marca aparece al entrar en el menú, junto al botón de silencio general. El enlace de la parte inferior apunta a [Trollers](https://www.trollers.es/) y calcula el año al abrir la página. El menú del juego utiliza la misma marca en las cuatro plataformas. El mapa del móvil conserva la [atribución cartográfica](../CREDITOS.txt).

Al publicar una nueva compilación incrementa `revision` en la plantilla. Los cuatro recursos de Unity reciben la misma versión en su URL. Si una descarga falla, el cargador reintenta una sola vez sin reutilizar las URL anteriores. Conserva los parámetros de invitación. La página puede distinguir fallos de memoria, pérdida del contexto gráfico y problemas de conexión. En redes con verificación de Cloudflare el acceso directo desde un cliente sin navegador puede recibir 403 aunque la página web funcione.

## Qué comprobar en la versión 0.11.3

Sigue la [ruta de 42 paradas](IBI-INSPECCION.md). Para contar dibujos WebGL, añade `?perfil=1` al abrir el juego y mira los mensajes de consola con el prefijo `[TT] WebGL`. El contador local registra las llamadas de dibujo de WebGL2 durante cuatro segundos. Se desactiva al quitar el parámetro. Compara los mismos encuadres con idéntico tamaño de ventana. Una ejecución en segundo plano no sirve para medir la fluidez.

En ambas modalidades en línea **Intro** abre el chat y envía lo escrito. **Esc** descarta el mensaje. Comprueba los acentos, los espacios y que las teclas de movimiento y disparo no se activen mientras escribes. Al volver al menú y cambiar de sala no debe aparecer el historial anterior. En Paseo libre usa **J** para revisar las 16 paradas entre la plaza de la Iglesia y el Hotel Plata. Comprueba la lectura en las dos direcciones de las banderolas, los soportes del balcón, los toldos y la transparencia del vidrio al caminar. Usa **K** para comprobar las montañas, la luz y el perímetro.

El botón de la barra debe permanecer oculto en la portada, en la selección de sala y al terminar una partida. Aparece al recibir el primer estado con una identidad válida. En pantalla completa pulsa **I** o usa el menú de pausa. Al abrir el enlace desde otro cliente, comprueba el identificador de partida, el apodo o su valor por defecto y el mismo marcador tras una baja. El sexto cliente debe ver «Completa».

- Abre la portada, inicia el paseo y prueba la cámara con las cuatro flechas y el ratón tanto en la ventana como en pantalla completa. Cambia de personaje, activa la lluvia y la noche y vuelve al menú. Recarga la página en el mismo origen y comprueba la selección.
- En **El viernes**, prueba las tres vistas con **V** y alterna el botón derecho con y sin carga. Comprueba que puedas girar el objeto. En **Combate en la plaza**, alterna cámaras, dispara y recarga Martillo. Busca armas y munición en el radar, recógelas y prueba los cinco modelos. Comprueba que **Esc** detenga el encuentro.
- Abre dos ventanas de navegador con perfiles distintos. Crea una sala de **Todos contra todos** e intenta entrar en la segunda con el mismo personaje. Comprueba que **Ya elegido** abre el selector. Elige otro, pulsa **Unirse** y prueba **P** durante la partida. Al cambiar, el personaje anterior debe quedar libre.
- Comprueba que cada jugador vea moverse al otro, que la energía baje al correr y se recupere al caminar, y que abrir el menú deje jugar al otro. Revisa el escudo de 3 segundos, su cancelación al disparar y la reaparición tras 4 segundos.
- En otra sala libre, crea una partida de **Zombis** con dificultad **Extrema** y un apodo. Prueba **I** y el botón de copia del menú. Abre la invitación en la segunda ventana, entra con otro apodo y mantén **Tab**. Deben aparecer ambos jugadores, personajes, salud, bajas y el nivel de la sala. Vuelve a abrir la invitación después de cerrar esa partida y comprueba que figure como caducada.
- En **Zombis**, verifica que disparar a un compañero no le reste salud ni te quite el escudo. Recoge dos botiquines con **E** y comprueba que un tercero se quede en la calle. Cuando caiga alguien, pulsa **F** primero lejos y luego a su lado. Solo debe gastarse un botiquín y el compañero debe volver con 65 de salud y su equipo.
- Prueba otra caída, termina la ronda con un superviviente y comprueba que el caído vuelva al acabar la cuenta atrás. Comprueba que las marcas y el total de infectados coincidan en las dos pantallas. Deja caer al equipo, vuelve a la portada y comprueba que la sala se libere cuando ambos hayan salido.
- Repite la conexión local desde el puerto `4644` y, si el servicio público está disponible, la conexión predeterminada desde el servidor de archivos. Anota en cada caso la URL de la página, la conexión WebSocket que intenta abrir el navegador y cualquier error de la consola.

Las [pruebas locales del servidor](../server/README.md#prueba-local) permiten comprobar la entrega de archivos web y probar el combate, las rondas, la reanimación y las invitaciones con dos clientes automáticos. Comprueba los controles y la presentación en el navegador.

## Rendimiento y distribución

- El lienzo ocupa toda la ventana, conserva la proporción real de la pantalla y limita el render a unos 2,07 millones de píxeles y una densidad de hasta 1,5. Los controles web flotan sobre el borde inferior. La pantalla completa del navegador se activa con su botón o con **Ctrl + Intro**. La escala interna del mundo empieza en 1,0. En partida activa se mide cada cinco segundos y baja en pasos de 0,14 hasta 0,72 por debajo de 26 FPS. Por encima de 48 FPS recupera detalle. El HUD conserva la resolución del lienzo. Web usa FXAA y omite la profundidad de campo en portada por compatibilidad con GLES3. El archivo `Assets/Trollers/link.xml` conserva los colisionadores que Unity crea dinámicamente. Las texturas de superficies se limitan a 1024 px frente a 2048 en escritorio.
- La cámara web dibuja la capa general hasta 285 m y terreno hasta 560 m. Hay hasta 7 peatones y 1.250 gotas frente a 12 y 3.600 en escritorio. El mundo completo sigue formando parte de los datos iniciales. La primera visita puede tardar en descargar, descomprimir y preparar mallas.
- Para medir cambios, anota navegador, GPU, tamaño del lienzo, memoria y tiempo hasta la primera interacción con caché vacía y caliente. Mide un minuto caminando alrededor de la Palla con sol y otro con lluvia. Comprueba giros bruscos, cambio de personaje, recarga y retorno al menú. Quedan pendientes pruebas en equipos modestos y perfiles de rendimiento sostenido. La navegación táctil debe comprobarse en Safari iOS y Chrome Android con joystick, mirada, apuntado, disparo, recarga, chat y pausa.
- Para servir desde otro alojamiento, extrae el ZIP en una carpeta web. La ruta `Build/` queda junto a `index.html`. Usa HTTPS fuera del equipo local y las cabeceras de la tabla. El servidor de pruebas solo escucha en la interfaz local. Abrir el HTML con doble clic no permite cargar el motor.

| Archivo | Content-Type | Content-Encoding |
|---|---|---|
| Web.loader.js | application/javascript | sin compresión |
| Web.framework.js.gz | application/javascript | gzip |
| Web.wasm.gz | application/wasm | gzip |
| Web.data.gz | application/octet-stream | gzip |

Con una pantalla vacía, revisa primero las peticiones de red. Un archivo de unos 130 bytes suele ser un puntero de Git LFS. Si el navegador indica una cabecera de WebAssembly inválida, revisa que el servidor descodifique el gzip una sola vez. Evita volver a comprimir los archivos que terminan en `.gz`.
