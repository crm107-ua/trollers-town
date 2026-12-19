# Estado de producción · One More Friday 0.8.0

Prototipo individual para macOS universal, Windows x64, Windows ARM64 y navegador de escritorio con WebGL 2. Proyecto en Unity 6000.7.1f1 con URP y el nuevo Input System. Las dos escenas comparten la ciudad y permiten recorrerla a pie.

## Cambios de la versión 0.8

La portada encuadra al personaje en la plaza en tiempo real. Hay una segunda página para semilla, ajustes, ayuda, álbum y combate. El reparto conserva los índices de guardado y las referencias. Cambian la geometría facial, el pelo, las prendas, la mirada, las zancadas y el apoyo de pies. En el paseo y el viernes, los viandantes siguen los tramos de calle próximos. El encuentro opcional incorpora tres rivales generados, dos armas, daño por zona y separación física opcional. Es una primera versión de combate individual.

El clima incluye cielo despejado, nubes, lluvia, pavimento húmedo, claros, luna y estrellas. La luz del paseo avanza con su propio ciclo. En la partida normal, los ajustes de luz y clima son visuales. Y y U permiten comparar una misma calle en condiciones diferentes.

La Palla incorpora cambios en fuente, quiosco, bancos, rejillas, pavimento y árboles. El resto del pueblo usa materiales de 2048 px en escritorio y hasta 1024 px en navegador. De 172 referencias de tráfico se instalan 168 señales. Se corrigen rasantes en la geometría de los sectores cargados y se añade relieve alrededor de la cámara. Sigue pendiente identificar plantas, escaparates, rótulos, herrajes y colores por dirección. La documentación de arte, fachadas y personajes distingue datos, interpretación y trabajo pendiente.

### Ensayo de 0.8 en Unity 6000.7.1f1

Las compilaciones de macOS universal y Windows x64 y ARM64 terminaron con cero errores. El jugador de macOS arrancó con Metal en un M1 Pro y registró los 1.141 trazados, 7 fuentes ornamentales y 168 señales. Queda por probar la ejecución en Windows y en Mac Intel. La firma de Mac es local, sin notarización.

- 18.572 fachadas y 53.384 vanos. Ningún bajo medido queda bajo el terreno. Altura mínima de umbral 3,4 cm. Altura libre mínima de toldos 2,304 m en la malla base y 2,197 m en detalle. Se contabilizan por separado 128 vanos periféricos sin acera representada.
- Presentación en Play con 7 shaders y 4 pares de mapas. Se observaron 12 peatones, aguacero y noche. El ensayo de combate usó un impacto con separación y tres bajas sin ella.
- 758 comprobaciones de reglas, 18 avatares y sus dobles, 108 poses y ensayo de recorridos de juego en una copia de pruebas. Los resultados detallados de 0.7 se conservan debajo como referencia histórica.

## Cambios de la versión 0.7

El gabinete incluye 18 personajes y 18 habilidades de juego. El panel de selección se abre con **P**. La tecla **C** se mantiene para comer. Con **V** se alterna la cámara entre primera y tercera persona. Las habilidades están detalladas en `LEEME.md`.

Los personajes comparten un esqueleto articulado. Las prendas, los peinados y los accesorios se modelan por personaje. Las texturas de los rostros parten de imágenes de referencia aportadas por el grupo. La ropa fuera del encuadre, las proporciones, los perfiles y las zonas ocultas son interpretaciones artísticas. En las fotos de grupo se tomó a Manuel con gorra clara, a María en el centro con camiseta de rayas, a Juan con sombrero, a David con el pelo levantado por delante y a Ezequiel con gafas.

## Ciudad incorporada en la versión 0.6

El trazado de prueba se sustituyó por una recreación parcial de Ibi con calles, plazas, huellas de edificios y desniveles basados en datos públicos. La interfaz muestra la calle actual y el destino. El móvil incorpora tres vistas del plano, nombres de calles bajo el cursor y servicios próximos. La simulación física de la ruta completa comprueba el traslado de los encargos con las pendientes del nuevo escenario.

## Proyecto

`Assets/Scenes/Viernes.unity` abre el menú y la partida. `Assets/Scenes/CascoAntiguo.unity` inicia el paseo libre. Se conserva la escena original `SampleScene.unity` fuera de la compilación.

| Área | Archivos en `Assets/Trollers` | Función |
|---|---|---|
| Escenario | `IbiUrbano.prefab`, `IbiUrbano.asset`, `Editor/IbiCartografia.bytes` | Ciudad compartida por las dos escenas, recursos de mallas y datos para generarla. |
| Terreno y fachadas | `Runtime/Town.cs`, `GeoIbi.cs`, `Facade.cs`, `BakedTown.cs` | Superficie, edificios, geometría de colisión, alumbrado y mobiliario. |
| Orientación | `Runtime/AtlasRoads.cs`, `Footpaths.cs`, `CartoPhone.cs` | Ocho enlaces a pie, guía de giros y vistas Todo Ibi, Trayecto y A mi alrededor. |
| Partida | `Runtime/Friday.cs`, `Night.cs`, `Studio.cs` | Semilla, reloj, cuidados, cinco decretos, quince mejoras, cierre y perfil. |
| Gabinete | `Runtime/Cabinet.cs`, `Roster.cs`, `Figure.cs`, `FigureRig.cs`, `FaceBank.cs`, `Expression.cs`, `Hair.cs` | Identificadores, cargos, habilidades, animación, vestuario y accesorios de los 18 personajes. |
| Encargos | `Runtime/Cargo.cs`, `Parcel.cs`, `Stalls.cs` | Mochila y carga física, reposiciones, entregas, máquinas, reunión y regreso opcional con altavoz. |
| Ambiente | `Runtime/Shadows.cs`, `Breeze.cs`, `Soundtrack.cs`, `Resources/Cielo.shader` | Suplente, Pato, ambiente sonoro, música y transición del atardecer al amanecer. |
| Interfaz | `Runtime/Interface.cs`, `Phone.cs`, `Resources/Letters.shader` | Menús, ayudas, móvil, ajustes, cartas, resultados y álbum. |
| Editor | `Editor/Workshop.cs`, `RulesTests.cs`, `StreetChecks.cs`, `PlayChecks.cs` | Configuración de escenas, compilación y pruebas. |

La carpeta `Editor/Documentacion` conserva la documentación original del grupo fuera de las aplicaciones. La aplicación contiene las adaptaciones visuales de los retratos. Las habilidades, las situaciones de terror y los decretos de la partida son ficción. Las fuentes y las condiciones de uso se recogen en `CREDITOS.txt`.

## Escala y correspondencia con Ibi

La plaza de la Palla fija el origen en 38,62545° N y 0,57597° O. Una unidad de Unity equivale a un metro. El este corresponde a +X, el norte a −Z y la altura relativa a +Y. Las siguientes coordenadas son destinos de juego.

| Destino | X, Z en metros | Adaptación |
|---|---|---|
| La Palla | 0, 0 | Mesa de la sede ficticia en la plaza. |
| La Tartana | 42, 317 | Mostrador de Kansas situado para facilitar la recogida. |
| Máquinas | −245, 235 | Punto provisional de Reis Catòlics, desplazado del portal comercial de referencia. |
| Derramador | −846, 548 | Zona del parque. La orilla, el círculo y el mobiliario están adaptados al encuentro con el Pato. |
| Iglesia | 84, −203 | Punto peatonal de la plaza, fuera de la huella de la iglesia. |
| Los Arge | 19, −213 | Punto de paso en la plaza de las Cortes. |

La capa del móvil agrupa 1.116 trazados viarios y 25 perímetros de plazas, con 345 nombres distintos. La guía sigue ocho enlaces seleccionados en esa red. El paseo por el casco antiguo suma aproximadamente 583 metros en planta. Las distancias efectivas dependen de la aproximación a los puestos y de los desvíos.

La generación del escenario utilizó 6.171 contornos simplificados de edificios. Las alturas se estiman a partir de las plantas sobre rasante. El relieve está suavizado y las zonas de interacción se han nivelado. La iglesia y el museo tienen tratamiento artístico propio. Las fachadas, los comercios, los árboles, los servicios y la iluminación son interpretaciones. Falta contrastar sobre el terreno los accesos, los desniveles y las posiciones exactas de los puestos y la reunión. El plano cubre parte del municipio y carece de valor oficial.

## Pruebas confirmadas

**Primer recorrido físico completo de la versión 0.6.** La simulación de `Cargo.Hike`, en `Runtime/LongChecks.cs`, caminó desde la sede, recogió el pedido K, completó Vodafone, montó la reunión y regresó con el altavoz. El controlador de personaje y los objetos físicos avanzaron en pasos de 0,02 s sin teletransportes tras el inicio.

| Medida | Resultado |
|---|---|
| Distancia horizontal recorrida | 2.623,8 m |
| Distancia con carga en la mano | 2.234,4 m |
| Música acumulada | 180 s |
| Regreso a la sede | 04:11 |
| Puntos disponibles | 205, sin confirmar el cobro ni modificar el perfil |

El ensayo se ejecutó **sin IA de amenazas ni entrada humana**. El reloj avanzó con la simulación y los avisos de decretos se dieron por leídos. El resultado acredita el paso con carga y las transiciones de misión en esa ruta. Las persecuciones, la orientación de una persona y el equilibrio de la noche requieren pruebas independientes.

## Verificación de la versión 0.7

- Pasaron 758 comprobaciones de reglas en el editor. Se probaron 100 semillas y un perfil temporal.
- La validación de calles comprobó 84 tramos, 1.936 muestras de apoyo, 569 bancos, 142 puntos de agua y seis aseos. Las siete fuentes ornamentales se cuentan por separado.
- Las pruebas de los tres primeros personajes completaron los encargos y confirmaron la respuesta del Suplente y del Pato en encuentros controlados.
- La prueba A19 hizo 18 cambios con la bolsa guardada y el portavasos en la mano. Verificó la posición, el reloj, el inventario, las estadísticas y la cámara. También inspeccionó 108 poses y el aspecto del doble correspondiente a cada personaje.
- En las dos simulaciones adicionales de la ruta a pie con las semillas 2713 y 2714, el retorno se produjo a las 04:12, con 180 segundos de música y 205 puntos antes de cobrar. Las tres simulaciones del trayecto se realizaron con el mapa actual.

Se repitió la ruta con **Carlos Robles** y el agarre de tercera persona en la versión 0.7. La simulación con la semilla 2716 completó 2.623,8 metros, de los que 2.234,4 fueron con carga, reprodujo la música 180 segundos y llegó a la sede a las 04:12. La prueba mide las físicas y el estado de la misión. Prescinde de la IA y dirige la cámara automáticamente.

## Fuentes de los personajes

El proyecto lleva incorporadas las mallas y los materiales de los rostros en `Assets/Trollers/Resources/Rostros.asset`. La ropa, las manos, la mochila, los peinados y el esqueleto de 15 huesos se generan con código. Las fotos completas permanecen fuera de la aplicación.

Para reconstruir los materiales, mantén la carpeta original `PERSONAJES` junto a `Trollers Town` y abre **Trollers → Personajes → Preparar rostros**. El proceso utiliza las correspondencias almacenadas en `Editor/Caras.bytes`. Si cambias una foto o su encuadre, habrá que volver a ajustar esas coordenadas. El rostro de Rubén utiliza su referencia frontal del minijuego, con el vestuario de Formación. La máscara del arlequín se ajustó manualmente.

## Aplicaciones de la versión 0.7

Unity comunicó cero errores en las tres compilaciones finales. Se confirmó la arquitectura de los ejecutables y las bibliotecas de cada plataforma, la presencia de ambas escenas, el código del cambio de personaje y el banco de rostros. La aplicación de macOS incluye arm64 y x86_64. Se verificaron la firma local y el inicio en el Mac con M1 Pro. El registro del jugador confirmó la versión 0.7.0, los 1.141 trazados y las siete fuentes ornamentales. La firma de Mac es local, sin notarización. Las compilaciones de Windows y la ejecución nativa en un Mac Intel quedan pendientes de prueba en esos equipos.

En la carpeta `Tools` del proyecto están los generadores opcionales para recrear la geometría. Las aplicaciones y el proyecto incluyen los recursos ya preparados.

## Herramientas de verificación

- **Trollers → Pruebas → Reglas de la noche** comprueba semillas, economía, modificadores, plazos, cierre y persistencia temporal.
- **Comprobar las calles en Play** comprueba el paso de una cápsula de 72 cm de ancho, el apoyo en el terreno y la proximidad de bancos, fuentes y aseos.
- **Recorrido completo en Play** comprueba las transiciones de misión con los tres ministros iniciales, el Suplente, el Pato y el reinicio. Emplea saltos de posición y de tiempo para aislar las reglas.
- En el editor, **Alt + F1 a F6** lleva a la sede, el kebab, las máquinas, el parque, la iglesia y Los Arge. Durante una partida, **Alt + F7** adelanta una hora, **Alt + F8** activa el Suplente y **Alt + F9** cambia el decreto. Algunos teclados de Mac requieren también Fn.

Con Play detenido, **Trollers → Compilar** genera las aplicaciones de escritorio en `Builds/Mac`, `Builds/Windows` o `Builds/Windows-ARM64` junto al proyecto. Para web usa `python3 scripts/unity.py web` desde la raíz del repositorio y `python3 scripts/web.py --local --open`. Para generar Windows x64 desde Mac se utiliza Windows Build Support (Mono).

La versión 0.8 cubre una noche individual, el paseo y el combate opcional. Los vehículos, el cooperativo, la campaña y los demás proyectos del catálogo quedan fuera de esta entrega.
