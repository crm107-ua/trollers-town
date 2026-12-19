# Probar Trollers Town en el navegador

## Descargar y abrir sin Git ni Unity

Descarga [Trollers Town para navegador](https://github.com/crm107-ua/trollers-town/raw/refs/heads/main/Builds/Paquetes/Trollers-Town-Web.zip) y extrae el ZIP. En esa carpeta abre una terminal y ejecuta `python3 web.py --open` en Mac o `py -3 web.py --open` en Windows. El servidor usa solo la biblioteca estándar de Python.

## Jugar desde un clon sin abrir Unity

Necesitas Git LFS, Python 3.8 o posterior y un navegador de escritorio con WebGL 2, aceleración gráfica, teclado y ratón. En Windows cambia `python3` por `py -3`. En macOS o Linux puedes ahorrar la descarga de los recursos del editor con el siguiente clon.

```sh
GIT_LFS_SKIP_SMUDGE=1 git clone https://github.com/crm107-ua/trollers-town.git
cd trollers-town
python3 scripts/web.py --open
```

Si ya tienes la carpeta del juego, basta el último comando desde la raíz. También puedes abrir **Jugar en navegador.command** en macOS o **Jugar en navegador.cmd** en Windows. [El servidor](../scripts/web.py) activa Git LFS solo en ese clon y pide únicamente el ZIP web si el archivo todavía es un puntero. Verifica el SHA-256 y sirve los archivos directamente desde el ZIP. Por defecto escucha en [el equipo local](http://127.0.0.1:8765/). Cierra la prueba con **Ctrl+C** en la terminal. Si el puerto está ocupado, usa `--port 8766`.

1. Espera la portada con el personaje en la plaza. Haz clic dentro del juego para activar sonido y ratón. Con las flechas y **Intro** se puede navegar por el menú.
2. En **Pasear por Ibi**, mueve al personaje con **WASD** y la cámara con el ratón. Usa **P** para elegir a otro miembro y **V** para alternar cámara. Usa **Y** para el tiempo y **U** para la luz.
3. Pulsa **Esc** para pausar. Si el navegador consume la primera pulsación para soltar el cursor, vuelve a pulsar la tecla. También hay un botón de pantalla completa y el atajo **Ctrl+Intro**. En visores integrados que deniegan el bloqueo del puntero, la cámara sigue el ratón dentro del lienzo. Para girar de forma continua, abre la misma URL en el navegador de escritorio.
4. En **Más opciones** puedes iniciar **Combate en la plaza**. Los efectos de desmembramiento están apagados al arrancar. [Controles completos](../LEEME.md).

El perfil web depende del almacenamiento del navegador y del origen. Mantén el mismo puerto para volver a la partida. Borrar datos del sitio o usar navegación privada puede eliminar los recibos. La versión de escritorio conserva su propio perfil.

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

## Prueba de la entrega 0.8.0

En el navegador integrado del Mac de desarrollo se abrió el ZIP de 69,6 MiB mediante el servidor local. Se verificaron la portada animada, el paseo, el movimiento de cámara y protagonista, el cambio de Eduardo a Carlos, la lluvia, el cielo nocturno, la pausa, un disparo con impacto y la recarga de Martillo en primera persona. Al actualizar la página volvió la portada con Carlos seleccionado. El visor rechazó el bloqueo del puntero. El control de ratón libre funcionó dentro del lienzo. Esta prueba no cubre toda la campaña, otras GPU ni el guardado de recibos entre sesiones.

## Rendimiento y distribución

- El lienzo conserva la proporción de la ventana con un límite de 1440 × 810 y una densidad de hasta 1,5. El perfil Mobile de URP usa una escala interna de 0,8. Web usa FXAA y omite la profundidad de campo en portada por compatibilidad con GLES3. El archivo `Assets/Trollers/link.xml` conserva los colisionadores que Unity crea dinámicamente. Las texturas de superficies se limitan a 1024 px frente a 2048 en escritorio.
- La cámara web dibuja la capa general hasta 170 m y terreno hasta 420 m. Hay hasta 7 peatones y 1.250 gotas frente a 12 y 3.600 en escritorio. El mundo completo sigue formando parte de los datos iniciales. La primera visita puede tardar en descargar, descomprimir y preparar mallas.
- Para medir cambios, anota navegador, GPU, tamaño del lienzo, memoria y tiempo hasta la primera interacción con caché vacía y caliente. Mide un minuto caminando alrededor de la Palla con sol y otro con lluvia. Comprueba giros bruscos, cambio de personaje, recarga y retorno al menú. Quedan pendientes pruebas en equipos modestos, navegación táctil y perfiles de rendimiento sostenido.
- Para servir desde otro alojamiento, extrae el ZIP en una carpeta web. La ruta `Build/` queda junto a `index.html`. Usa HTTPS fuera del equipo local y las cabeceras de la tabla. El servidor de pruebas solo escucha en la interfaz local. Abrir el HTML con doble clic no permite cargar el motor.

| Archivo | Content-Type | Content-Encoding |
|---|---|---|
| Web.loader.js | application/javascript | sin compresión |
| Web.framework.js.gz | application/javascript | gzip |
| Web.wasm.gz | application/wasm | gzip |
| Web.data.gz | application/octet-stream | gzip |

Con una pantalla vacía, revisa primero las peticiones de red. Un archivo de unos 130 bytes suele ser un puntero de Git LFS. Si el navegador indica una cabecera de WebAssembly inválida, revisa que el servidor descodifique el gzip una sola vez. Evita volver a comprimir los archivos que terminan en `.gz`.
