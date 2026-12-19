# Trollers Town · One More Friday

[![Validación del repositorio](https://github.com/crm107-ua/trollers-town/actions/workflows/estructura.yml/badge.svg?branch=main)](https://github.com/crm107-ua/trollers-town/actions/workflows/estructura.yml)

**Ibi, viernes, 20:00.** Recoge la cena, consigue las bebidas y monta la quedada en el Derramador. Tienes hasta las siete de la mañana para volver a la sede y cobrar. Si oyes dos chasquidos, enciende la linterna.

**0.7.0** · Unity 6000.7.1f1 · Un jugador · Teclado y ratón · macOS y Windows

[Descargar el juego](Builds/README.md) · [Controles y misiones](LEEME.md) · [Arquitectura](docs/ARQUITECTURA.md) · [Guía para agentes](AGENTS.md) · [Próximas tareas](docs/CONTINUIDAD.md)

![Paseo en tercera persona por la Plaça de la Palla de Ibi](docs/imagenes/Paseo-por-Ibi.png)

## Jugar

Descarga [Mac universal](https://github.com/crm107-ua/trollers-town/raw/refs/heads/main/Builds/Paquetes/Trollers-Town-Mac.zip), [Windows x64](https://github.com/crm107-ua/trollers-town/raw/refs/heads/main/Builds/Paquetes/Trollers-Town-Windows.zip) o [Windows ARM64](https://github.com/crm107-ua/trollers-town/raw/refs/heads/main/Builds/Paquetes/Trollers-Town-Windows-ARM64.zip). Extrae el ZIP completo y abre la aplicación de tu plataforma. Mac lleva firma local sin notarización. El arranque se ha probado en Apple Silicon. Quedan por validar Windows y Mac Intel en sus equipos de destino.

- **Enter** inicia el viernes. **Paseo por el casco antiguo** permite recorrer Ibi sin reloj ni enemigos.
- **WASD** y ratón para moverte. **E** para interactuar. **F** para guardar o sacar objetos. **Tab** abre el mapa.
- **P** permite cambiar entre 18 personajes sin perder la misión ni la mochila. **V** alterna la cámara. **Esc** abre la pausa.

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

Si prefieres usar solo Unity Hub, ejecuta `git lfs install --local` y `git lfs pull` dentro del clon antes de abrir la carpeta del proyecto. El mapa y los rostros ya están preparados. Los tres ZIP se [descargan por separado](Builds/README.md) para aligerar el clon.

**Prueba sin interfaz** con el editor del clon cerrado, ejecuta `python3 scripts/setup.py --rules`. El resultado esperado de la versión 0.7.0 es de **758 comprobaciones correctas**. [Montaje y solución de problemas](docs/MONTAJE.md) · [Pruebas, ensayos en Play y compilaciones](docs/PRUEBAS.md)

## Dónde está cada cosa

| Para trabajar en… | Empieza aquí |
| --- | --- |
| Flujo del juego, reloj y guardado | [Friday.cs](Trollers%20Town/Assets/Trollers/Runtime/Friday.cs) · [Night.cs](Trollers%20Town/Assets/Trollers/Runtime/Night.cs) |
| Escenas de entrada y paseo | [Viernes.unity](Trollers%20Town/Assets/Scenes/Viernes.unity) · [CascoAntiguo.unity](Trollers%20Town/Assets/Scenes/CascoAntiguo.unity) |
| Misiones, objetos y amenazas | [Cargo.cs](Trollers%20Town/Assets/Trollers/Runtime/Cargo.cs) · [Shadows.cs](Trollers%20Town/Assets/Trollers/Runtime/Shadows.cs) |
| Mapa, calles y fuentes | [Código de la ciudad](Trollers%20Town/Assets/Trollers/Runtime/GeoIbi.cs) · [Callejero](Callejero-Ibi.geojson) · [Generadores](Trollers%20Town/Tools/LEEME.md) |
| Personajes y referencias | [Gabinete](Trollers%20Town/Assets/Trollers/Runtime/Cabinet.cs) · [18 fichas](PERSONAJES/00_PERSONAJES.md) · [Extras](PERSONAJES/Extras/00_EXTRAS.md) |
| Pruebas y compilador | [Herramientas de Unity](Trollers%20Town/Assets/Trollers/Editor) · [Scripts de terminal](scripts) |
| Diseño, historia y material de origen | [Índice de diseño](Trollers_Docs/00_EMPEZAR_AQUI.md) · [Archivo del grupo](Trollers_Docs/LORE/00_LEEME.md) |
| Qué funciona, qué falta y cómo contribuir | [Estado 0.7](ESTADO.md) · [Continuidad](docs/CONTINUIDAD.md) · [Método de trabajo](CONTRIBUTING.md) |

El diseño original 0.5 describe propuestas como Godot, el coche y el cooperativo. La implementación actual usa **Unity y C#**. Incluye una noche individual con tres encargos, dos amenazas, cinco decretos y quince mejoras, además del paseo libre.

## Imágenes del juego

| Selección de personaje | La plaza al atardecer |
| --- | --- |
| [![Panel de selección y vista 3D](docs/imagenes/Seleccion-de-personaje.png)](docs/imagenes/Seleccion-de-personaje.png) | [![Fuente y arbolado de la Palla](docs/imagenes/La-Palla.png)](docs/imagenes/La-Palla.png) |

[Ver a los 18 personajes](docs/imagenes/Personajes.png) · [Fuentes y créditos](CREDITOS.txt) · [Derechos sobre el material](DERECHOS.md)

El trazado usa cartografía de OpenStreetMap, Catastro y Copernicus. Las fachadas, el mobiliario y las zonas de interacción son adaptaciones para el juego. La documentación y las fotografías incluyen personas reales. Consulta las condiciones de cada recurso antes de reutilizarlo.
