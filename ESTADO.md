# Estado de producción · One More Friday 0.11.5

Juego en desarrollo con modos individuales, competitivos y cooperativos para macOS universal, Windows x64, Windows ARM64, Ubuntu x64 y navegador de escritorio con WebGL 2. Proyecto en Unity 6000.7.1f1 con URP y el nuevo Input System. Las dos escenas comparten la ciudad y permiten recorrerla a pie.

## Estado de seguridad actual

La producción vuelve al punto estable `alfa-1.0`, con mapa WebGL monolítico completo. El juego web móvil está desactivado para todos los dispositivos. `scripts/web/index.html` bloquea Android, iPhone, iPad, iPod, iPadOS en modo escritorio, navegadores táctiles y superficies estrechas antes de solicitar el cargador o los datos de Unity. El juego web queda disponible desde macOS, Windows y Linux de escritorio.

## Cambios de la versión 0.11.5

WebGL publica un favicon SVG de calavera con la misma identidad cobre y azul noche del menú. El selector radial de inventario se abre con la rueda del ratón y reúne armas, botiquines y consumibles en una única interacción. La rueda usa iconos vectoriales, estados de disponibilidad y selección instantánea con cursor, rueda, teclas 1–5 o cruceta. En Zombis, recoger un botiquín y gastarlo para reanimar muestran una barra y un pulso de asistencia sin bloquear el movimiento del jugador.

En Zombis, el servidor filtra los puntos de aparición a un mínimo de ocho metros de cualquier jugador y evita la acumulación entre infectados. Cada aparición comunica su progreso y su contexto, con una animación de suelo, puerta o ventana en el cliente. La persecución empieza al completar la entrada. Los infectados derrotados se ocultan y reducen su escala de forma progresiva antes de retirarse.

## Cambios de la versión 0.11.4

El reloj ambiental queda centralizado en `EnvironmentManager`. `Friday` consume sus minutos, clima, viento y fases de luz tanto en automático como en los cuatro presets manuales, y deriva la fase visual de lluvia desde ese estado. El fallback heredado solo se usa cuando una escena no tiene un gestor activo. Las salas tampoco vuelven a imponer su edad de red sobre el reloj ambiental. Esto elimina la doble progresión de clima y evita desincronizaciones entre lluvia, humedad, cielo y farolas.

La compilación WebGL y el servidor publican la versión `0.11.4`. El despliegue comprueba la misma versión en `/health` antes de marcar el commit como activo.

## Cambios de la versión 0.11.3

En **Paseo libre**, **J** y **Mayús + J** recorren [36 vistas](docs/IBI-INSPECCION.md). La [auditoría](docs/IBI-AUDITORIA-0113.md) distingue las medidas de las reconstrucciones visuales. Se revisaron las huellas de la iglesia, los alcorques y la forja. Los Arge incorpora nueve arcos de galería, persianas curvas y un rótulo iluminado. El [Ayuntamiento](docs/IBI-AYUNTAMIENTO.md) tiene planta y alzado propios.

Los [15 tramos de Vilanova](docs/IBI-VILANOVA.md) y [145 de Juan Carlos I](docs/IBI-AVENIDA.md) se añaden al recorrido. El recuento conjunto es de 175 paños y 538 vanos de calle. Hay 26 fichas y 32 recortes en el atlas. Las fotografías catastrales son de distintas fechas y no certifican la vigencia de cada negocio.

Los cerros de [San Miguel y Santa Lucía](docs/IBI-ERMITAS.md) usan un núcleo del MDT05 y una transición a la malla anterior. Las [sendas](docs/IBI-SENDEROS.md) conservan la pendiente. Las salas comparten 6.416 ubicaciones de reparto y 69.010 segmentos. Tres ubicaciones se trasladan a repisas transitables sin renumerar el inventario.

## Entrega anterior 0.11.2

**Paseo libre** recorre 16 vistas con **J**. El [sector de la iglesia](docs/IBI-FRENTES.md) y [Carrer Major](docs/IBI-MAJOR.md) suman 57 paños medidos en la malla, 128 huecos a pie de calle y 12 fichas de intervención, incluido el [Hotel Plata](docs/IBI-HOTEL.md) modelado aparte en la esquina de Sant Roc. Las tres primeras calles se han revisado de nuevo y hay 34 paños adicionales hasta el Trinquet. La versión sigue usando el terreno sincronizado con las salas. Las diferencias de pendiente con MDT05, las fincas sin huella y las medidas sin confirmar constan en las fichas.

La [clasificación](docs/IBI-POIS.md) abarca los 5.161 tramos y 453 elementos de OSM. Hay 112 propuestas de ubicación, 341 elementos sin tramo inequívoco y 37 sin tipo resuelto. Las propuestas no autorizan la colocación automática de un cartel. Las 15 piezas del atlas se dibujan en una malla compartida con los vidrios de los escaparates.

## Entrega anterior 0.11.1

La portada permite silenciar el juego con el altavoz o con **M**. Los niveles se guardan por separado en **Ajustes**. El sitio muestra **trollers.es** y la carga entra directamente desde el título.

**Paseo libre** tenía cinco vistas sucesivas con **J**. La cámara y el radar corrigen los lados de la calle para que el este quede a la derecha al mirar al norte. Para el sector 1 se han interpretado 23 frentes y laterales individualmente, con 55 huecos de calle y ajustes en el templo, los materiales y las marcas del pavimento. El MDT05 del IGN sustituye la nivelación de los puntos de misión en esta zona y enlaza con la malla anterior. Las pendientes provienen del terreno a 5 m, con alturas de portal y sección de calle aún por medir. El plano detallado recorre 133,73 m de la Iglesia a Major. El resto de la ciudad conserva sus alzados anteriores salvo la retirada de textos comerciales generados por categorías. Se mantienen los negocios y puestos de la historia.

El [plan de Ibi](docs/IBI-PLAN.md) y el [registro por tramo](docs/ibi_progress.json) distinguen el inventario geográfico de la comprobación a pie de calle. Hay obras en la plaza. No se certifica el estado actual de cada fachada, letrero o local.

## Cambios de la versión 0.11

- En toda partida en red, **Intro** abre y envía el chat de la sala. **Esc** cancela el mensaje. El anfitrión sigue pasando al participante conectado que entró antes.
- El paso sube de 3,34 a 4,1 m/s y el esprint de 6 a 7,6 m/s. La resistencia base de campaña baja 7,5 puntos por segundo durante el esprint. Al dejar de correr, se recuperan 14 por segundo tras 0,6 s. En línea se cobra por distancia.
- En Zombis normal hay cuatro infectados por jugador al comienzo y dos más por persona en cada ronda, hasta 160 en total y 24 simultáneos. El recuento responde también a entradas y salidas durante la ronda. El equipo conserva las bajas ya conseguidas. La velocidad inicial va de 2,45 a 3,41 m/s y llega hasta 5,25 m/s.
- **J** y **K** en Paseo libre permiten comprobar la plaza de la Iglesia y el mirador norte. Cambian el templo, los remates de las fachadas, las alturas, el mobiliario y la vegetación. La sierra usa un campo de elevaciones de 36 × 36 km. Desde las afueras, una malla ligera conserva la silueta de 6.171 edificios a distancia. La zona jugable queda acotada dentro de la malla de calles. Se han excluido del reparto los puntos del exterior.
- Las capturas anteriores de Unity y los ensayos de escritorio de la entrega 0.10 son referencias históricas. La revisión jugable de 0.11 se centra en el navegador. Dos pestañas del dominio público confirmaron la invitación, la reserva exclusiva, el chat y el relevo de anfitrión tanto en competición como en Zombis. Se verificó la derrota del equipo, el cierre de la última plaza, el acceso a la iglesia, la vista de la sierra y el límite norte. La arquitectura y los acabados conservan partes interpretadas.

## Cambios de la versión 0.10

La plaza gana un plátano de tronco dividido, banco de celosía, quiosco y terrazas. Los portales, persianas y balcones de los barrios siguen reglas de estilo. El alzado real de cada calle aún no se ha documentado. Se revisaron las caras del reparto, la anatomía de vecinos e infectados y el contacto de los pies con la calle.

El nombre de juego de Eduardo es **El Limón**. El puro tiene brasa animada y humo. Se ajustaron zancada, pisada y frenada, recuperación de la cámara tras el disparo y la reacción a impactos. La portada incluye el enlace a Trollers.

El anfitrión es el miembro conectado más antiguo de la sala. Se recalcula en el servidor después de cada salida o desconexión. Cuando se va el último jugador se retira la sala.

Las salas tienen **Compartir sala**, nombres sobre los personajes, puntos y avisos de bajas y reanimaciones. Los compañeros tienen prioridad en el radar. Zombis abre con luz de noche, bruma, farolas con oscilación de intensidad y nuevos sonidos. Los impactos distinguen superficies y dejan marcas temporales sin destrucción estructural.

**Todos contra todos** y **Zombis** reúnen a los jugadores de las cinco compilaciones en la plaza. Hay tres salas públicas de hasta cinco jugadores. Cada partida usa un reparto aleatorio e independiente. Al quedar vacía se borra. Las recogidas, el inventario, las recargas, los impactos, la puntuación y la reaparición se resuelven en el servidor. La campaña del viernes y sus recibos siguen siendo individuales. El combate sin conexión conserva los tres rivales de la plaza.

La portada distingue campaña, competición, cooperativo y paseo. Un personaje solo se puede reservar una vez por sala. La pantalla de selección muestra «Ya elegido» y el servidor también rechaza las peticiones simultáneas. Soltar Mayús permite recuperar energía.

En **Zombis** hay seis variantes, sonidos espaciales, nuevas cajas por ronda y una pausa de siete segundos entre ataques. Las rondas no tienen final prefijado. Si cae todo el grupo se termina la partida. Si alguien sobrevive, sus compañeros reaparecen al comenzar la siguiente ronda. El servidor limita el número de infectados presentes a 24 por sala y el total de cada oleada a 160. El contador visual agrupa las marcas de cinco en cinco con la quinta cruzada.

El creador elige el nivel de los infectados al abrir sala. El servidor aplica la dificultad y valida el número de partida que llega con la invitación. El apodo es opcional, con un máximo de 16 caracteres. **I** copia la invitación, **Tab** muestra el grupo y **P** cambia de personaje sin perder la reserva de equipo. Una invitación antigua no puede crear una partida al quedar la sala vacía.

Los botiquines aparecen en ubicaciones aleatorias de los barrios y junto a la plaza. Cada jugador conserva hasta dos, distinguibles por la cruz turquesa del radar. La reanimación en la misma ronda con **F** requiere un aliado caído a menos de 3,2 m sin una pared entre ambos. Consume un botiquín y devuelve 65 de salud con tres segundos de protección. Si cae el último jugador se muestra el resultado y se libera la sala en un máximo de 50 segundos.

La cámara alterna entre tercera persona, primera persona y apuntado. El botón derecho permite apuntar de forma temporal y mantiene su función de girar objetos al transportarlos. La banda sonora original se genera al arrancar. Piano, cuerdas y percusión cambian de intensidad con la cercanía de enemigos, el descanso y la derrota.

Se han añadido cinco modelos originales con materiales, visores, guantes, piezas móviles y animación de recarga. El radar inclinado muestra el relieve de los edificios, las calles, el objetivo, los rivales y las recogidas. Se han revisado la luz, la vegetación, las sombras de contacto, las juntas entre baldosas y el relieve del revoco, la piedra y los metales. WebGL arranca con la escala de imagen al 100 % y ajusta la resolución del mundo al rendimiento. Queda trabajo de modelado por edificio y por personaje para alcanzar el objetivo fotorrealista.

### Pruebas y alcance

- Se comprobó el ciclo de tres vistas y el apuntado temporal en los cinco modos en Play. En una copia de Unity se completaron 758 comprobaciones, 108 poses, el paseo, los dos encuentros, el clima y la revisión de 18.572 fachadas. La altura mínima de acceso medible fue de 3,4 cm. Hay 128 vanos periféricos sin acera representada.
- En el VPS se ocuparon las cinco plazas de una sala, se rechazó un sexto cliente y se le admitió tras una salida. Se comprobó el relevo sucesivo del anfitrión hasta cerrar la sala en ambos modos. Las pruebas automáticas de Go incluyen la pérdida de conexión del anfitrión.
- Se probó el arranque en macOS con Metal en un M1 Pro. El Editor se conectó por WebSocket al servidor de prueba, recibió 691 suministros y detectó a un segundo jugador. Las pruebas de Go verificaron el máximo de salas y la exclusión de recogidas simultáneas. Dos clientes en el VPS confirmaron el bloqueo de personajes duplicados, seis bajas cooperativas en la primera ronda, ocho enemigos en la segunda y la derrota al quedarse sin supervivientes. En el modo competitivo observaron las mismas recogidas, daño, baja y reaparición. Se conectaron también dos clientes WebGL desde una invitación a través del túnel. Se comprobó el apodo frente al nombre por defecto, el marcador y «Ya elegido». En el navegador se recogió un botiquín y se confirmó la derrota con uno en reserva. Las sondas de red probaron la reanimación durante una ronda, el gasto de un solo botiquín, la conservación del inventario y el rechazo de enlaces caducados. El ensayo se hizo mediante un túnel de pruebas.
- En el navegador se comprobó la entrada, la creación de una sala y la copia del enlace en game.trollers.es. Cloudflare solicitó una verificación automática. Los clientes sin sesión web recibieron HTTP 403 en las comprobaciones directas. Los clientes nativos necesitan conectarse sin una página intermedia de verificación. Si no está disponible, los tres modos individuales siguen funcionando.
- El aforo es un límite configurado. No se ha medido el rendimiento del VPS con 15 jugadores reales, ni se ha probado el arranque en equipos Windows o Mac Intel. La simulación de red valida movimiento y líneas de tiro con geometría simplificada. No hay cuentas, emparejamiento, historial persistente ni compensación de latencia.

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

La revisión local usa dos cuerpos de Quaternius con 24 huesos y seis clips en `Assets/Trollers/Resources/Anatomia.bytes`. El banco fotográfico anterior queda en `Assets/Trollers/Editor/Rostros.asset`. Los 18 índices conservan sus habilidades y se distinguen en escena por el color de la equipación.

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

El cooperativo de 0.11 se limita a Zombis. El viernes, el paseo y el combate de la plaza siguen siendo individuales. Quedan fuera los vehículos y una campaña cooperativa de encargos.
