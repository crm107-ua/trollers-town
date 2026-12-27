# Trollers Town · One More Friday

[![Validación del repositorio](https://github.com/crm107-ua/trollers-town/actions/workflows/estructura.yml/badge.svg?branch=main)](https://github.com/crm107-ua/trollers-town/actions/workflows/estructura.yml)

**Ibi, viernes, 20:00.** Recoge la cena, consigue las bebidas y monta la quedada en el Derramador. Tienes hasta las siete de la mañana para volver a la sede y cobrar. Si oyes dos chasquidos, enciende la linterna.

**0.11.5** · Unity 6000.7.1f1 · Individual y multijugador · Teclado y ratón · macOS, Windows, Ubuntu x64 y WebGL

[Jugar en game.trollers.es](https://game.trollers.es/) · [Guía del navegador](docs/WEB.md) · [Descargar el juego](Builds/README.md) · [Controles y misiones](LEEME.md) · [Arquitectura](docs/ARQUITECTURA.md) · [Guía para agentes](AGENTS.md) · [Próximas tareas](docs/CONTINUIDAD.md)

![La Palla en Unity con el nuevo arbolado, quiosco y pavimento](docs/imagenes/Plaza2.png)

## Novedades de 0.11.5

La portada WebGL incorpora un favicon de calavera minimalista. En Zombis, las apariciones respetan una distancia mínima de ocho metros, se anclan a puntos urbanos con contexto de suelo, puerta o ventana y muestran una entrada progresiva antes de perseguir. Las bajas se desvanecen gradualmente. La rueda del ratón abre un selector radial con iconos vectoriales, estados claros y cambio inmediato de armas, botiquines y objetos sin detener el movimiento. Recoger un botiquín y reanimar a un compañero muestran una animación de progreso que permite seguir caminando.

## Novedades de 0.11.4

El reloj y el clima tienen ahora una única fuente de verdad en `EnvironmentManager`. Los presets manuales y el modo automático pasan por el mismo estado, y las salas ya no pueden sobrescribir la fase ambiental con su edad de red. La lluvia, la humedad, el viento, el cielo, la niebla y las farolas permanecen sincronizados durante toda la partida.

## Novedades de 0.11.3

En **Paseo libre**, avanza con **J** y retrocede con **Mayús + J**. **K** reinicia las 36 vistas. Para ver Santa Lucía directamente usa **K** y luego **Mayús + J**. Con **U** pasa del atardecer a la noche.

El recorrido enlaza la escalinata de la iglesia y Los Arge con el [Ayuntamiento](docs/IBI-AYUNTAMIENTO.md), [Joaquín Vilanova](docs/IBI-VILANOVA.md), [Juan Carlos I](docs/IBI-AVENIDA.md) y los [senderos de las ermitas](docs/IBI-SENDEROS.md). Consulta las [vistas de prueba](docs/IBI-INSPECCION.md) y la [auditoría de fidelidad](docs/IBI-AUDITORIA-0113.md). Hay 175 paños individualizados, 538 huecos a ras de calle y 26 fichas. Quedan pendientes de medición las secciones de calle y parte de las alturas.

El [inventario de Ibi](docs/IBI-POIS.md) clasifica 453 puntos y áreas con 38 plantillas. El equipo contrasta cada asignación con el portal y las imágenes antes de publicar un rótulo. El [registro por tramo](docs/ibi_progress.json) recoge las dudas y prioridades. Las fotografías disponibles son de fechas distintas y las medidas de detalle siguen en revisión.

### Base de 0.11

En **Paseo libre**, pulsa **J** para ir a la plaza de la Iglesia y **K** para mirar el pueblo desde el norte. El radar avisa en el límite del recorrido. La nueva [guía visual](docs/DIRECCION-ARTISTICA.md) distingue la geometría cartográfica de los detalles recreados.

En partida pulsa **Intro** para abrir el chat de tu sala, **Intro** otra vez para enviar o **Esc** para cancelar. En Zombis, la primera ronda normal suma cuatro infectados por participante. El ritmo de carrera y la recuperación de energía han aumentado en todos los modos con resistencia.

## Jugar con amigos

En **Todos contra todos** o **Zombis** elige una de las tres salas de cinco plazas, escribe un apodo si quieres y pulsa **Crear**. Pulsa **Compartir sala** o **I** para copiar un enlace que abre esa partida en el navegador. Los invitados eligen personaje y pulsan **Unirse**. Si dejan el apodo vacío se muestra el nombre del personaje. Mantén **Tab** para consultar jugadores, salud y bajas. Cada sala admite cinco jugadores y se cierra al salir el último. Web, Mac y Windows usan el mismo servicio. La instalación pública apunta a [game.trollers.es](https://game.trollers.es/). Si la red muestra una página de verificación, consulta [la prueba local con servidor](server/README.md).

En **Zombis** quien crea la sala elige **Fácil**, **Normal**, **Difícil** o **Extrema**. Si ves una cruz turquesa, recoge el botiquín con **E**. Puedes guardar dos y usar **F** junto a un aliado caído. Si todos caen, termina la partida aunque queden botiquines. Sobrevivid juntos, aprovechad el descanso entre rondas y vigilad los accesos a la plaza. Si queda alguien en pie, quienes hayan caído volverán al empezar la ronda siguiente. Los dos modos reservan un personaje distinto para cada jugador de la sala. Si aparece «Ya elegido», pulsa **P** para elegir otro.

En el marcador superior izquierdo ves los puntos de cada participante y las bajas recientes. **HOST** identifica al anfitrión. Si se desconecta, le releva el jugador que más tiempo lleve conectado a esa sala. Al salir el último, el enlace deja de servir. Las etiquetas sobre los personajes muestran su apodo. En Zombis la partida empieza de noche y el radar da prioridad a tu equipo.

Busca armas y cartuchos en el [radar 3D](docs/RADAR.md). Recoge con **E**, cambia con **1–5**, **G** o la rueda y recarga con **R**. El servidor decide quién llega primero. En línea el mundo sigue en marcha al abrir los menús.

![Bruma en primera persona, en una captura de Unity de la plaza de la Palla](docs/imagenes/Arma3.png)

### La última luz

[Escuchar una muestra de la banda sonora](docs/audio/La-ultima-luz.mp3) · 24 segundos. La muestra combina las pistas del juego con una transición simulada entre exploración y combate. Durante la partida, el piano, las cuerdas y la percusión responden a la cercanía de las amenazas y a los descansos entre rondas.

## Probarlo en el navegador

En el clon puedes abrir **Jugar en navegador.command** en Mac o **Jugar en navegador.cmd** en Windows. Con Git LFS y Python 3, también puedes arrancar desde la raíz con `python3 scripts/web.py --open`. En Windows usa `py -3 scripts/web.py --open`. Solo hace falta descargar el paquete del navegador. La [guía WebGL](docs/WEB.md) explica cómo compilar y cómo servir los archivos.

## Jugar en escritorio

Descarga [Mac universal](https://github.com/crm107-ua/trollers-town/raw/refs/heads/main/Builds/Paquetes/Trollers-Town-Mac.zip), [Windows x64](https://github.com/crm107-ua/trollers-town/raw/refs/heads/main/Builds/Paquetes/Trollers-Town-Windows.zip), [Windows ARM64](https://github.com/crm107-ua/trollers-town/raw/refs/heads/main/Builds/Paquetes/Trollers-Town-Windows-ARM64.zip) o [Ubuntu x64](https://github.com/crm107-ua/trollers-town/raw/refs/heads/main/Builds/Paquetes/Trollers-Town-Ubuntu.zip). Extrae el ZIP completo y abre la aplicación de tu plataforma. Mac lleva firma local sin notarización. El arranque se ha probado en Apple Silicon. Los paquetes de esta entrega se comprueban sin ejecutar las aplicaciones nativas.

- **Enter** inicia el viernes. **Paseo libre** permite recorrer Ibi sin reloj ni enemigos.
- **WASD** y ratón para moverte. **E** para interactuar. **F** para guardar o sacar objetos. **Tab** abre el mapa.
- **P** permite cambiar entre 18 personajes sin perder la misión ni la mochila. **V** cambia entre tercera persona, primera y mira. Mantén el botón derecho para apuntar temporalmente cuando no lleves una carga. **Esc** abre la pausa.
- **Y** cambia el clima. **U** controla la luz. Para ver estrellas, elige sol y noche.
- **Más opciones → Combate en la plaza** abre una partida independiente con tres rivales ficticios. El desmembramiento viene desactivado. **G** alterna armas y **R** recarga.

## Abrir el proyecto en cinco pasos

1. Instala Git, Git LFS y Unity **6000.7.1f1** mediante Unity Hub. El asistente de montaje usa Python 3.8 o posterior y solo la biblioteca estándar.
2. Clona el repositorio. Usa un directorio corto en Windows, por ejemplo `C:\dev`. El ZIP de código de GitHub puede contener punteros de Git LFS.
3. Ejecuta el montaje desde la raíz. En Windows sustituye `python3` por `py -3`.

```sh
git clone https://github.com/crm107-ua/trollers-town.git
cd trollers-town
python3 scripts/setup.py --open
```

4. Espera la importación inicial. Si se abre otra escena, elige **Trollers → Abrir el viernes**. La carpeta que se añade a Unity Hub es **[Trollers Town](Trollers%20Town)**, dentro del clon.
5. Pulsa **Play** y comprueba la selección con **P**. Prueba el paseo y abre el móvil con **Tab**.

Si prefieres usar solo Unity Hub, ejecuta `git lfs install --local` y `git lfs pull` dentro del clon antes de abrir la carpeta del proyecto. El mapa y los rostros ya están preparados. Los cuatro ZIP se [descargan por separado](Builds/README.md) para aligerar el clon.

**Prueba sin interfaz** con el editor del clon cerrado, ejecuta `python3 scripts/setup.py --rules`. El resultado esperado de la versión 0.11.0 es de **758 comprobaciones correctas**. [Montaje y solución de problemas](docs/MONTAJE.md) · [Pruebas, ensayos en Play y compilaciones](docs/PRUEBAS.md)

## Dónde está cada cosa

| Para trabajar en… | Empieza aquí |
| --- | --- |
| Flujo del juego, reloj y guardado | [Friday.cs](Trollers%20Town/Assets/Trollers/Runtime/Friday.cs) · [Night.cs](Trollers%20Town/Assets/Trollers/Runtime/Night.cs) |
| Escenas de entrada y paseo | [Viernes.unity](Trollers%20Town/Assets/Scenes/Viernes.unity) · [CascoAntiguo.unity](Trollers%20Town/Assets/Scenes/CascoAntiguo.unity) |
| Misiones, objetos y amenazas | [Cargo.cs](Trollers%20Town/Assets/Trollers/Runtime/Cargo.cs) · [Shadows.cs](Trollers%20Town/Assets/Trollers/Runtime/Shadows.cs) |
| Mapa, calles y fuentes | [Código de la ciudad](Trollers%20Town/Assets/Trollers/Runtime/GeoIbi.cs) · [Callejero](Callejero-Ibi.geojson) · [Generadores](Trollers%20Town/Tools/LEEME.md) |
| Personajes y referencias | [Gabinete](Trollers%20Town/Assets/Trollers/Runtime/Cabinet.cs) · [18 fichas](PERSONAJES/00_PERSONAJES.md) · [Extras](PERSONAJES/Extras/00_EXTRAS.md) |
| Salas y despliegue | [Servidor Go y PM2](server/README.md) · [Cliente](Trollers%20Town/Assets/Trollers/Runtime/Salas.cs) · [Armas](docs/ARMAS.md) · [Radar](docs/RADAR.md) |
| Pruebas y compilador | [Herramientas de Unity](Trollers%20Town/Assets/Trollers/Editor) · [Scripts de terminal](scripts) |
| Diseño, historia y material de origen | [Índice de diseño](Trollers_Docs/00_EMPEZAR_AQUI.md) · [Archivo del grupo](Trollers_Docs/LORE/00_LEEME.md) |
| Qué funciona, qué falta y cómo contribuir | [Estado 0.11](ESTADO.md) · [Continuidad](docs/CONTINUIDAD.md) · [Método de trabajo](CONTRIBUTING.md) |

El diseño original 0.5 describe propuestas como Godot, el coche y el cooperativo. La implementación actual usa **Unity y C#**. Incluye una noche individual con tres encargos, dos amenazas, cinco decretos y quince mejoras, además del paseo libre, el combate local y las salas competitivas y cooperativas.

## Imágenes del juego

[Dirección artística y planos de comparación](docs/DIRECCION-ARTISTICA.md) · [Fachadas y pendientes](docs/FACHADAS.md) · [Avatares y peatones](docs/PERSONAJES.md)

| Retrato en la portada | Noche de lluvia |
|---|---|
| [![Retrato en la Palla](docs/imagenes/RetratoCarlos.png)](docs/imagenes/RetratoCarlos.png) | [![La fuente bajo un aguacero](docs/imagenes/Lluvia.png)](docs/imagenes/Lluvia.png) |

[Ver a los 18 personajes](docs/imagenes/Reparto08.png) · [Cielo estrellado](docs/imagenes/CieloIbi.png) · [Detalle de calle](docs/imagenes/Cruce.png) · [Fuentes y créditos](CREDITOS.txt) · [Derechos sobre el material](DERECHOS.md)

El trazado usa cartografía de OpenStreetMap, Catastro y Copernicus. Las fachadas, el mobiliario y las zonas de interacción son adaptaciones para el juego. La documentación y las fotografías incluyen personas reales. Consulta las condiciones de cada recurso antes de reutilizarlo.
