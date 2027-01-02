# Arquitectura de Trollers Town

El prototipo de Unity ofrece una noche para un jugador con tres encargos, 18 personajes intercambiables, un paseo por Ibi, un combate opcional y salas competitivas y cooperativas. El modo cooperativo cubre Zombis. Quedan fuera el catálogo completo de misiones del diseño y los vehículos. Los encargos actuales se programan en C# y comparten una ciudad preparada en el editor.

## Arranque y ciclo de juego

[Las escenas de compilación](../Trollers%20Town/ProjectSettings/EditorBuildSettings.asset) comparten el controlador [Friday](../Trollers%20Town/Assets/Trollers/Runtime/Friday.cs) y el prefab de Ibi. En `Awake`, el controlador carga el perfil y las preferencias, enlaza la ciudad mediante `Town.Attach` y construye la red de rutas.

- [Viernes](../Trollers%20Town/Assets/Scenes/Viernes.unity) abre el menú. Tanto la partida como el paseo llaman a `StartRun` sin cambiar de escena.
- [CascoAntiguo](../Trollers%20Town/Assets/Scenes/CascoAntiguo.unity) tiene `oldTown` activado y entra directamente al paseo. Este modo omite el avance del reloj, los encargos y las amenazas.

En partida, el reloj arranca al salir del radio de 8,5 m de la sede. `Friday.Update` evalúa primero el estado de la noche. Si vence el plazo, cierra la partida antes de procesar entregas. Después actualiza movimiento, cámara, servicios, encargos, amenazas y ruta. `FixedUpdate` mueve la carga física mediante `Cargo.FixedTick`. El móvil bloquea el control del personaje mientras el reloj y las amenazas siguen activos. La pausa y la elección de cartas detienen la simulación.

[Portada.cs](../Trollers%20Town/Assets/Trollers/Runtime/Portada.cs) muestra la marca y abre la web de Trollers. El arranque del navegador vive en [index.html](../scripts/web/index.html). Al distribuir una compilación web nueva, actualiza la revisión de los cuatro recursos y publica juntos la portada y los archivos de Unity.

## Partidas en red

[Salas.cs](../Trollers%20Town/Assets/Trollers/Runtime/Salas.cs) ofrece los tres huecos de sala. Al recibir el primer estado construye la misma plaza con el personaje elegido. Cada jugador tiene un identificador de sesión y un número de vida. La cámara responde localmente, el servidor valida las órdenes y el cliente interpola a los rivales. Al abrir el menú, el servidor continúa y `RoomPump` sigue leyendo estados. Se desactiva el grupo de peatones locales en este modo para no confundirlos con contrincantes.

[RoomLink.cs](../Trollers%20Town/Assets/Trollers/Runtime/RoomLink.cs) implementa WebSocket nativo y [TTBridge.jslib](../Trollers%20Town/Assets/Plugins/WebGL/TTBridge.jslib) utiliza la conexión del navegador. La ruta es `/v1`. El [servidor Go](../server/README.md) conserva las salas en memoria y publica los archivos de WebGL en el mismo puerto.

[Suministros.cs](../Trollers%20Town/Assets/Trollers/Runtime/Suministros.cs) conserva el catálogo de puntos y materializa solo las cajas a menos de 42 m. El [radar](RADAR.md) comparte posiciones con ese catálogo. [Combate.cs](../Trollers%20Town/Assets/Trollers/Runtime/Combate.cs) lee los controles y presenta las [armas](ARMAS.md). Solo la partida individual usa los impactos locales contra rivales ficticios. El cliente de red envía posición y dirección al servidor, que comprueba el inventario, la cadencia y los obstáculos.

El anfitrión se calcula en [main.go](../server/main.go) buscando el menor identificador de los participantes que siguen en la sala. El último en salir libera la sala. La simulación permanece en el VPS y cada cliente lee `Host` en la siguiente actualización. [feed.go](../server/feed.go) conserva hasta seis eventos recientes con los nombres y los personajes del momento. [Marcador.cs](../Trollers%20Town/Assets/Trollers/Runtime/Marcador.cs) los distingue por secuencia y presenta las bajas, rescates, puntos y nombres sobre el reparto.

[WeaponMarks.cs](../Trollers%20Town/Assets/Trollers/Runtime/WeaponMarks.cs) dibuja humo de boca, partículas y marcas por superficie. En línea, `ConfirmContacts` se ejecuta en [Salas.cs](../Trollers%20Town/Assets/Trollers/Runtime/Salas.cs) antes de sustituir el estado anterior del jugador. Esa comparación permite sincronizar la reacción visual con el impacto que valida el servidor.

[ChatSala.cs](../Trollers%20Town/Assets/Trollers/Runtime/ChatSala.cs) trata el teclado antes de la simulación local. Mientras se escribe, sigue atendiendo la red y se conserva la gravedad. [chat.go](../server/chat.go) usa la identidad del socket y entrega las líneas a la sala activa sin guardarlas. Al desconectar se limpia la lista del cliente.

### Cooperativo y exclusividad

Al crear una sala se fija su modo. Las aperturas y cambios de personaje se resuelven bajo el mismo bloqueo del servidor. `Taken` es una máscara de 18 bits por sala que usa los índices de `Cabinet`. El cliente previsualiza alternativas con **P** y solo aplica el cambio definitivo al recibir el estado autorizado. El movimiento nunca reasigna el personaje.

[Oleadas.cs](../Trollers%20Town/Assets/Trollers/Runtime/Oleadas.cs) interpola cada amenaza por identificador y muestra salud, descanso, rondas y resultado del equipo. [Infectado.cs](../Trollers%20Town/Assets/Trollers/Runtime/Infectado.cs) mueve el esqueleto y [Voces.cs](../Trollers%20Town/Assets/Trollers/Runtime/Voces.cs) genera voces por síntesis y las sitúa en el espacio. [zombies.go](../server/zombies.go) administra rondas, bajas, reapariciones y suministros. [zombies_nav.go](../server/zombies_nav.go) resuelve la persecución. Las reglas de energía y disparo están en [game.go](../server/game.go).

[Vestibulo.cs](../Trollers%20Town/Assets/Trollers/Runtime/Vestibulo.cs) presenta el apodo, los niveles, la lista de jugadores y el acceso a la sala invitada. [Invitar.cs](../Trollers%20Town/Assets/Trollers/Runtime/Invitar.cs) compone y lee el enlace. El servidor verifica `Seed` al entrar y fija `Difficulty` al crear la partida. El número de partida es público. El enlace facilita el acceso a una sala pública y no concede privilegios.

[Rescate.cs](../Trollers%20Town/Assets/Trollers/Runtime/Rescate.cs) dibuja el botiquín, señala al aliado y propone el objetivo. [zombies_aid.go](../server/zombies_aid.go) valida distancia, obstáculos, inventario y estado de ambos participantes antes de aplicar la reanimación.

[Camara.cs](../Trollers%20Town/Assets/Trollers/Runtime/Camara.cs) conserva la vista elegida, adapta el campo visual y compone la mira sobre una sola cámara. [Partitura.cs](../Trollers%20Town/Assets/Trollers/Runtime/Partitura.cs) sintetiza las capas musicales. [Soundtrack.cs](../Trollers%20Town/Assets/Trollers/Runtime/Soundtrack.cs) ajusta su mezcla a la presión que calcula `Friday.NearbyThreat` y a las fases de la ronda.

## Mapa del código

Las clases parciales como `Friday`, `Cargo` y `Town` reparten su implementación entre varios archivos del [directorio Runtime](../Trollers%20Town/Assets/Trollers/Runtime).

| Área | Responsabilidad |
| --- | --- |
| [Night](../Trollers%20Town/Assets/Trollers/Runtime/Night.cs) | Reloj, necesidades, economía, decretos, cartas, puntuación y perfil. La semilla alimenta varias secuencias de azar independientes. |
| [Cargo](../Trollers%20Town/Assets/Trollers/Runtime/Cargo.cs), [Parcel](../Trollers%20Town/Assets/Trollers/Runtime/Parcel.cs) y [Stalls](../Trollers%20Town/Assets/Trollers/Runtime/Stalls.cs) | Interacciones y objetivos, estado y golpes de cada objeto, construcción de los puestos. |
| [Shadows](../Trollers%20Town/Assets/Trollers/Runtime/Shadows.cs) y [Soundtrack](../Trollers%20Town/Assets/Trollers/Runtime/Soundtrack.cs) | Amenazas y audio del juego. `Friday.Noise` avisa a las amenazas y `Friday.Sound` reproduce efectos. |
| [Interface](../Trollers%20Town/Assets/Trollers/Runtime/Interface.cs), [Phone](../Trollers%20Town/Assets/Trollers/Runtime/Phone.cs) y [CartoPhone](../Trollers%20Town/Assets/Trollers/Runtime/CartoPhone.cs) | Menús y avisos, aplicaciones del móvil y representación del mapa. |
| [Roster](../Trollers%20Town/Assets/Trollers/Runtime/Roster.cs), [Figure](../Trollers%20Town/Assets/Trollers/Runtime/Figure.cs) y [FaceBank](../Trollers%20Town/Assets/Trollers/Runtime/FaceBank.cs) | Cambio de personaje, animación corporal y recursos faciales del personaje y su doble. |

## Presentación, ambiente y modos

- `Portada.Stage` sitúa tres figuras en la plaza y `Cover` dibuja el menú en coordenadas 1280 × 720. `Fotografia` gestiona el volumen URP y la óptica. `TiempoIbi` separa la hora visual del reloj de la partida. Un frente automático dura 194 s y el paseo recorre el ciclo de luz en 756 / 2,15 s.
- Tras `Town.Attach`, `Senales` coloca señales desde el extracto OSM. `IbiFacades` construye la corrección por sector y `FacadeRelief` los detalles cercanos. [Fachadas](FACHADAS.md) explica las dos escalas. `Breeze` y `PlacaIbi` mantienen vegetación, fuente y mobiliario. El origen solo se realinea en ejecución.
- `Stride` filtra la velocidad en coordenadas del mundo. `Pedestrians` sigue la red vial, genera los viandantes y escucha `Friday.Noise`. [Personajes](PERSONAJES.md) distingue a los protagonistas de los modelos de calle. `ResetRun` descarta la población y el encuentro al destruir su raíz.
- `Combate.StartEncounter` usa el arranque de paseo sin crear encargos ni amenazas. `CombatTick` procesa movimiento de rivales, ataques y munición. `Strike` limita el rayo por oclusión y examina solo el grupo de rivales. La separación de miembros es optativa. El resultado nunca se acredita en el perfil.
- El editor difiere la recarga de ensamblados durante Play porque ciudad, esqueletos y audio guardan recursos nativos en memoria. Tras editar C# sal de Play y entra de nuevo. Para validar cambios grandes, compila en una copia independiente.

## Progreso y compatibilidad

`Night.stage` cuenta encargos terminados. Los valores 0, 1 y 2 activan Kansas, Vodafone y Real Míchigan respectivamente. Con 3 solo queda la vuelta. Se puede regresar a cobrar desde el primer encargo completado, con salud positiva y antes de las 07:00. `Friday.Finish` llama a `Night.Close` y solo acredita resultados positivos. `Profile.Credit` rechaza identificadores de partida repetidos.

El perfil guarda recibos y totales en `Application.persistentDataPath/viernes.json`. La copia `.bak` recibe el mismo contenido en cada guardado. `Profile.Load` prueba ambos archivos en orden y devuelve un perfil vacío en memoria si ambos fallan. Las preferencias van en `PlayerPrefs`. La noche en curso se pierde al salir.

**Antes de cambiar el formato**, conserva la lectura de la versión 1. `Profile.Valid` comprueba identificadores, personajes, etapas de 1 a 3 y coherencia de los totales. Un recibo incompatible invalida el archivo entero. Prueba la migración con perfiles antiguos y un archivo principal dañado mediante `Profile.Load(rutaTemporal)` y [RulesTests](../Trollers%20Town/Assets/Trollers/Editor/RulesTests.cs).

## Ampliaciones

### Encargos

1. Crea los objetos en `Stalls` y registra las interacciones en `Cargo.Tick`. Usa `Transfer` para mantener una sola ubicación por objeto entre la mano, los tres huecos y el mundo. Respeta la reserva de dinero de `Night.BuyFood` y los pagos de `PayDrink`.
2. Actualiza `Mission`, `Goal` y `Target`. Confirma la entrega mediante `Friday.Complete`, que delega en `Night.Complete` y abre la elección de carta.
3. Si añades una etapa, revisa los límites de `stage`, recompensas, cartas, bonificación final, `Friday.Chapters` y validación de recibos. [PlayChecks](../Trollers%20Town/Assets/Trollers/Editor/PlayChecks.cs) cubre situaciones concretas. [Cargo.Hike](../Trollers%20Town/Assets/Trollers/Runtime/LongChecks.cs) comprueba el trayecto físico sin IA ni cobro.

### Personajes

Añade cada personaje al final de [Cabinet](../Trollers%20Town/Assets/Trollers/Runtime/Cabinet.cs). Los recibos y la preferencia `tt_actor` guardan índices numéricos. Actualiza `Count`, las tablas de habilidades, los límites del vestuario y los tres arrays de `FaceBank` en el mismo orden. Revisa [CastCheck](../Trollers%20Town/Assets/Trollers/Editor/CastCheck.cs) para incluir al nuevo personaje. `SwitchActor` debe conservar la noche, posición, cámara e inventario y cambiar también el aspecto del doble.

El nombre **El Limón** corresponde al índice 0. La clave de referencia `Eduardo_Paya` se conserva para el modelo y los archivos anteriores. La animación de apoyo está en [Figure.cs](../Trollers%20Town/Assets/Trollers/Runtime/Figure.cs) y [Walker.cs](../Trollers%20Town/Assets/Trollers/Runtime/Walker.cs). [Puro.cs](../Trollers%20Town/Assets/Trollers/Runtime/Puro.cs) sitúa la brasa y el humo en el extremo del puro.

### Ciudad

[Town](../Trollers%20Town/Assets/Trollers/Runtime/Town.cs), [GeoIbi](../Trollers%20Town/Assets/Trollers/Runtime/GeoIbi.cs) y [Facade](../Trollers%20Town/Assets/Trollers/Runtime/Facade.cs) generan geometría a partir de cartografía y relieve. Las fachadas y los puestos son recreaciones. Las coordenadas usan metros desde La Palla, con este en +X, norte en −Z y altura en Y.

El mapa dibuja las vías de `BakedTown`. La guía calcula recorridos sobre una selección de calles de [AtlasRoads](../Trollers%20Town/Assets/Trollers/Runtime/AtlasRoads.cs). Para añadir un destino, conserva los índices de `Sites`, incorpora sus conexiones a `Streets` y a [BuildNetwork](../Trollers%20Town/Assets/Trollers/Runtime/Footpaths.cs), actualiza `Places` y comprueba los accesos con [StreetChecks](../Trollers%20Town/Assets/Trollers/Editor/StreetChecks.cs).

La geometría WebGL conserva el `IbiUrbano.prefab` completo dentro de `Build/Web.data.gz`, igual que el escritorio. [MAP-STREAMING.md](MAP-STREAMING.md) documenta esta decisión. No se usan `MapSectorTag`, `MapSectorStreamer`, `MapSectorAssetLoader` ni bundles regionales. `Workshop` compila el prefab completo con el mismo origen métrico de La Palla.

**Trabaja sobre una copia al regenerar la ciudad.** [Workshop.Install](../Trollers%20Town/Assets/Trollers/Editor/Workshop.cs) reutiliza el prefab si ya existe y reescribe ambas escenas y la lista de compilación. La [guía de generadores](../Trollers%20Town/Tools/LEEME.md) explica cómo preparar salidas nuevas y mantener sincronizadas geometría y rutas.

## Vehículos conducibles

La capa dinámica de vehículos está documentada en [VEHICULOS.md](VEHICULOS.md).
`VehicleWorld` comparte el registro de coches de Les Hortes con el bake,
mantiene la conducción local y publica el indicador de ocupación en el estado
de sala sin duplicar la simulación del mapa.
