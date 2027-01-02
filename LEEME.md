# The Trollers · One More Friday

**Versión 0.11.5** · Un jugador y salas en línea · Teclado y ratón · Unity 6000.7.1f1

Es viernes en Ibi. Son las 20:00. Tienes que recoger la cena, comprar bebidas y montar una quedada junto al estanque. **Vuelve a la sede y confirma el cobro antes de las 07:00** para conservar los puntos de la noche.

## Abrir el juego

En el repositorio puedes [descargar la aplicación de tu plataforma](https://github.com/crm107-ua/trollers-town/blob/main/Builds/README.md). Si recibiste un ZIP, extrae todo su contenido antes de empezar.

- **Mac con chip de Apple o procesador Intel**. Abre `Builds/Mac/Trollers Town.app`.
- **Windows x64**. Abre `Builds/Windows/Trollers Town.exe`. Mantén el ejecutable, la carpeta de datos y las bibliotecas juntos.
- **Ubuntu x64**. Extrae todo el paquete y ejecuta `./"Trollers Town.x86_64"` desde `Builds/Ubuntu`. Si el gestor de archivos perdió el permiso, usa `chmod +x "Trollers Town.x86_64"`.
- **Windows ARM64**. En equipos con este procesador, abre `Builds/Windows-ARM64/Trollers Town.exe`. Mantén todos los archivos de esta versión juntos.

La aplicación universal de Mac tiene firma local y carece de notarización de Apple. Los ejecutables de Windows son versiones de prueba sin firma de distribución. La primera descarga de una aplicación de prueba puede mostrar un aviso del sistema.

## Elegir una partida

En la portada elige con el ratón o con las flechas y **Intro**.

| Opción | Qué puedes hacer |
|---|---|
| **El viernes** | Cumple tres encargos y vuelve a la sede antes de las 07:00. |
| **Todos contra todos** | Compite en línea contra los demás jugadores de la sala. |
| **Zombis** | Sobrevive en equipo a rondas de infectados cada vez más difíciles. |
| **Paseo libre** | Explora Ibi sin reloj, desgaste ni amenazas. |
| **Personajes** | Elige a uno de los 18 miembros y prueba sus poses. |
| **Más opciones** | Abre los ajustes, la ayuda o el álbum, cambia la semilla o inicia el combate sin conexión. |

En **Paseo libre**, sigue las indicaciones desde la Palla hasta la plaza de la Iglesia, pasa por Los Arge y regresa a la Palla. Puedes seguir caminando después de completar el paseo. Con **Esc** abres la pausa para volver al menú.

Para revisar las aceras pulsa **N**. Hay siete paradas por Santa Rita, Camí del Cementeri, Ourense, Xixona, Avinguda de la Província, Major y Vilanova. **Mayús + N** retrocede y **K** reinicia las dos rutas de inspección. En el editor puedes entrar directamente con **Trollers → Abrir paseo por Ibi** y el botón **Play**.

En **El viernes**, la semilla determina la posición del pedido y los posibles atascos. Si repites las decisiones, también se repiten los decretos y las opciones de mejora.

## Cámara y movimiento

En **El viernes**, **Paseo libre** y todos los combates empiezas en tercera persona. Usa **WASD** para caminar y el **ratón** para mirar. También puedes mantener **←** o **→** para girar y **↑** o **↓** para mirar arriba o abajo.

- Pulsa **V** para pasar de **tercera persona** a **primera persona**, después a **mira** y de nuevo a tercera persona. La mira queda activa hasta que vuelvas a pulsar **V**.
- Para apuntar solo un momento, mantén el **botón derecho** y suéltalo para recuperar la vista elegida. En el viernes, si llevas un objeto en las manos, el botón derecho sirve para girarlo.
- En combate, el aumento depende del arma. Bruma y Trueno tienen visor circular. Durante la recarga se retira el aumento.
- Con **L** enciendes o apagas la linterna. En el paseo y el viernes, **Tab** abre el móvil. En una sala en línea, mantén **Tab** para consultar a los jugadores.

- En **El viernes**, párate y mantén **M** (botón **MEAR** en táctil) para mear en cualquier sitio. Apunta con la cámara. Al soltar, moverte o abrir el móvil se interrumpe la acción y conservas lo que ya hayas vaciado. También puedes mantener **E** en un aseo.

## Probar la luz y el tiempo

En **Paseo libre**, pulsa **O** para recorrer Mossèn Guillem y Conill en siete vistas. **Mayús + O** retrocede. Pulsa **J** para avanzar por las 42 paradas del recorrido general. **Mayús + J** retrocede. Las paradas 10 y 11 muestran Maseros y la farmacia, 12 y 13 los dos lados de Major, 14 los toldos de Rico y 15 y 16 el Hotel Plata. En las paradas 17 y 18 verás la escalinata y Los Arge, en la 19 y 20 el Ayuntamiento, de la 21 a la 23 Joaquín Vilanova y de la 24 a la 28 Juan Carlos I. De la 29 a la 32 se sube a San Miguel y de la 33 a la 36 a Santa Lucía. Las paradas 37 y 38 recorren Manuel Soler y la 39 muestra el portal del 14 de la Palla. La 40 y la 41 muestran Sant Roc y la 42 vuelve al lado sur de la plaza. Con **U** puedes alternar entre el atardecer, la noche, el amanecer, el día y la hora automática. **K** lleva al mirador norte y reinicia el recorrido de **J**. Estos atajos solo están disponibles durante el paseo. Al acercarte al límite de Ibi aparece una línea dorada en el radar y una indicación de distancia. Puedes seguir caminando a lo largo del borde o dar la vuelta.

El paso normal alcanza 4,1 m/s. Con **Mayús** puedes correr a 7,6 m/s. Suelta el esprint para recuperar energía. En campaña el hambre, la sed, tus cartas y el personaje también influyen.

Con **Y** pasas por automático, sol, nubes, lluvia y aguacero. Con **U** eliges luz automática, atardecer, noche, amanecer o día. También puedes pulsar los dos botones de la pausa. Elige sol y noche para ver estrellas, o aguacero y noche para ver los charcos bajo las farolas. Deja unos segundos para que cambie el tiempo. En el paseo, la luz automática completa un ciclo en unos seis minutos. La hora límite del viernes se mantiene aunque cambies la iluminación.

En el navegador de escritorio, abre el juego con `python3 scripts/web.py --open` desde el repositorio. Usa las teclas **Y** y **U**. El navegador puede reservar F5 para recargar. Haz clic dentro del juego para activar el sonido y capturar el ratón. Consulta la [guía web](https://github.com/crm107-ua/trollers-town/blob/main/docs/WEB.md).

### Acceso web móvil

El juego web móvil está desactivado para todos los teléfonos, tabletas y navegadores táctiles. La portada muestra un aviso y no descarga Unity ni el mapa. Para jugar en web usa un ordenador con macOS, Windows o Linux. Las aplicaciones nativas de escritorio siguen disponibles.

## Salas en línea

**Todos contra todos** y **Zombis** comparten **3 salas de hasta 5 jugadores cada una**. Para jugar juntos, elegid el mismo modo en la portada y el mismo número de sala.

1. Si quieres que el equipo te reconozca, escribe un **apodo opcional** de hasta 16 caracteres. Puedes usar letras, números, espacios, punto, guion y guion bajo. Si lo dejas vacío se muestra el nombre del personaje. Pulsa **Intro** para salir del campo antes de usar los atajos.
2. En **Zombis**, elige la dificultad antes de crear la sala. Pulsa **Crear** en una sala disponible. Tus compañeros deben pulsar **Unirse** en esa sala. También puedes usar las teclas **1**, **2** o **3**. Si ves **Otro modo**, vuelve a la portada y elige el modo que aparece en la fila.
3. Cada jugador necesita un personaje distinto en esa sala. Pulsa **Ya elegido** para abrir el selector, confirma otro personaje con **Intro** y pulsa **Unirse**. Con **P** puedes cambiar de personaje tanto en la lista de salas como durante la partida. Conservas el apodo que escribiste al entrar.
4. En ambos modos empiezas con **Centella** y un escudo de 3 segundos. Mantén **Mayús** para correr. Si agotas la energía, suelta la tecla y camina o detente para recuperarla. La partida sigue en marcha mientras consultas el menú o eliges personaje.

### Chat de la sala

En **Todos contra todos** y **Zombis** pulsa **Intro**, escribe y pulsa **Intro** de nuevo. **Esc** cancela la edición. El texto se muestra a la derecha con tu apodo o el nombre del personaje. Mientras escribes sigues en la partida y te pueden atacar. Puedes enviar 96 caracteres por mensaje, una vez por segundo. El historial local se borra al salir.

### Invitar a alguien

En partida, pulsa **I** para copiar el enlace sin soltar el ratón. También puedes pulsar **Esc → Compartir sala**. En el navegador, el botón dorado **Compartir sala** está bajo el juego mientras la partida esté abierta. Pega el enlace en el canal que uséis para comunicaros. Si el navegador bloquea la copia, pulsa **Copiar enlace** en el cuadro que aparece o copia el texto seleccionado con **Ctrl+C** o **⌘C** en Mac.

El enlace abre la sala en el navegador. Elige un personaje libre, añade un apodo si quieres y pulsa **Unirse** o **Intro**. La invitación no reserva una plaza. Si aparece **Enlace caducado**, pide un enlace nuevo o pulsa **Ver todas** para elegir otra sala.

La insignia **HOST** señala al anfitrión de la sala. Si sale o pierde la conexión, pasa automáticamente al participante conectado que entró antes. La ronda, los puntos y la invitación siguen vigentes. La última salida cierra la sala. Caer en combate no cuenta como abandonar.

Arriba a la izquierda aparece la clasificación en directo. Cada baja vale un punto. Al lado de los puntos aparecen las caídas en **Todos contra todos** y los rescates realizados en **Zombis**. Los avisos identifican quién ha abatido a quién o quién ha reanimado a un compañero. Si el apodo está vacío se ve el nombre del personaje. Los nombres sobre los jugadores siguen su movimiento.

Mantén **Tab** para ver el número de sala, el modo, la dificultad de Zombis y la lista de jugadores con su apodo, personaje, salud y bajas.

### Todos contra todos

Disparar cancela el escudo. Cada rival abatido suma una baja. Si caes, reapareces a los 4 segundos con Centella y un nuevo escudo.

El personaje del puro se llama **El Limón** en el juego. La brasa y el humo se ven en la portada, el selector y en tercera persona. Los disparos tienen retroceso propio. Puedes reducir el movimiento de cámara y los destellos en **Ajustes**.

### Zombis

Empiezas de noche. Sigue las marcas de tus compañeros en el minimapa y usa la distancia al caído para llegar a tiempo. El sonido de los infectados ayuda a localizar ataques fuera de cámara. **U** cambia la luz solo en esa partida de Zombis.

La dificultad se fija al crear la sala. Si te unes a una partida, juegas con el nivel que aparece en su fila. Al subir la dificultad, los infectados se mueven más rápido, aparecen con menos intervalo y atacan con más frecuencia.

La primera ronda tiene estas cifras si hay **dos jugadores al terminar la cuenta atrás inicial**.

| Dificultad | Infectados | Salud por infectado | Daño por golpe |
|---|---:|---:|---:|
| Fácil | 6 | 42 | 10 |
| Normal | 8 | 54 | 14 |
| Difícil | 10 | 64 | 18 |
| Extrema | 12 | 76 | 23 |

En **Normal** hay cuatro infectados por jugador en la primera ronda, seis en la segunda y ocho en la tercera. Si cambia el número de participantes, se ajustan las apariciones pendientes. Los infectados que ya ves permanecen en la calle. Hay un máximo de 24 simultáneos y 160 por ronda.

Protege a tus compañeros y elimina a todos los infectados. **En este modo puedes disparar sin dañar al equipo ni perder el escudo.** Abajo a la izquierda, las marcas de la ronda se agrupan de cinco en cinco. Arriba a la derecha aparecen las bajas del equipo y los infectados restantes, incluidos los que todavía tienen que aparecer.

1. Busca la **cruz blanca sobre turquesa** del radar. Acércate al botiquín y pulsa **E** para recogerlo. Puedes llevar **dos** a la vez. La recogida muestra una barra breve y puedes seguir caminando.
2. Si un compañero cae, sigue el **rombo naranja**. Acércate a **3,2 m o menos** sin paredes entre los dos. Comprueba el nombre que aparece en pantalla y pulsa **F** para reanimar al compañero más cercano. Gastas un botiquín y tu compañero vuelve donde cayó, con 65 de salud, 3 segundos de escudo y su inventario. La reanimación tiene una animación de progreso y no bloquea tu movimiento.
3. Si te quedas en el suelo y alguien sobrevive, vuelves automáticamente al comenzar la siguiente ronda con 100 de salud y tu inventario. Esta vuelta no consume botiquines. Aprovecha la cuenta atrás para reagruparte y busca nuevas cajas al empezar la ronda.

**La partida termina en cuanto cae el último jugador**, aunque queden botiquines. Pulsa **Intro** o **Esc** para volver a la portada. Si dejas el resultado abierto, la sala se libera automáticamente tras 50 segundos.

### Conexión

El juego intenta conectarse a `wss://game.trollers.es/v1` de forma predeterminada. Las invitaciones copiadas apuntan a `https://game.trollers.es/`, incluso si juegas en un servidor local. Las salas públicas requieren que el servicio esté disponible. Si falla la conexión, puedes seguir con **El viernes**, **Paseo libre** o **Combate en la plaza** sin conexión.

Para jugar en un servidor local, abre la versión web desde [el puerto 4644](http://127.0.0.1:4644/) o pulsa **Túnel local** en la aplicación de escritorio. En ambos casos hace falta un servidor de partidas o un túnel configurado en ese puerto. Consulta la [guía del servidor](https://github.com/crm107-ua/trollers-town/blob/main/server/README.md).

## Combate en la plaza · sin conexión

En **Más opciones** elige **Combate en la plaza** para enfrentarte a tres rivales ficticios con barra roja. Empiezas con **Ráfaga** y **Martillo**. Los peatones se apartan del ruido y quedan fuera de los blancos. Puedes activar **Desmembramiento** antes de empezar. Está desactivado al abrir el juego. El encuentro es independiente del viernes, sin recibos ni recompensas. Al ganar o caer, pulsa **Intro** para repetir.

## Controles de combate

En los combates en línea y en la plaza sin conexión, busca en el radar las pistolas y los cartuchos. En la calle, las cajas turquesa tienen armas y las de color ámbar tienen munición. Acércate por un lado despejado y pulsa **E**.

| Teclas | Acción |
|---|---|
| WASD y ratón | Caminar y mirar |
| ← y → · ↑ y ↓ | Girar a la izquierda o a la derecha y mirar arriba o abajo |
| Mayús y Espacio | Correr y saltar |
| E | Recoger un arma o munición. En Zombis también recoge botiquines |
| F | En Zombis, usar un botiquín para reanimar a un compañero a 3,2 m o menos |
| 1–5 | Seleccionar un arma que tengas. **1** Ráfaga · **2** Martillo · **3** Centella · **4** Bruma · **5** Trueno |
| Rueda o G | Cambiar entre las armas que llevas |
| Rueda del ratón | Abrir el selector radial con iconos y aplicar el objeto elegido al instante |
| Clic izquierdo | Disparar |
| Mantener el botón derecho | Apuntar temporalmente |
| R | Recargar si queda munición de reserva |
| V | Pasar por tercera persona, primera persona y mira |
| L | Encender o apagar la linterna |
| Mantener Tab | En línea, consultar jugadores, personajes, salud y bajas |
| I | En línea, copiar la invitación |
| P | Cambiar de personaje |
| Esc | Abrir el menú. **En línea, la partida continúa**. En la plaza sin conexión, se pausa |

La [guía del arsenal](https://github.com/crm107-ua/trollers-town/blob/main/docs/ARMAS.md) explica cómo distinguir los cinco modelos por su forma, sus acabados y sus animaciones.

## Los 18 personajes

Pulsa **P** en la portada, en la lista de salas o durante una partida. También puedes abrir **Cambiar personaje** en la pausa.

1. Elige un nombre con el ratón o con las flechas. La marca naranja indica tu personaje actual.
2. Arrastra el modelo o pulsa **A** y **D** para girarlo. Alterna entre el primer plano y el cuerpo entero con **V**. Prueba las poses de reposo, marcha, carrera y carga.
3. Pulsa **Enter** para confirmar o **Esc** para cancelar. Durante el viernes el reloj se detiene mientras eliges. Conservas la misión, el estado, el pedido, lo que llevas en la mochila y la posición. La nueva habilidad actúa a partir de ese momento. La selección que confirmas se recuerda al volver a abrir el juego.

Cada personaje tiene una ventaja distinta durante las misiones.

| Personaje | Habilidad durante el viernes |
|---|---|
| Eduardo Payá | Recibe el aviso del Pato dos segundos antes. |
| Roberto Bernabeu | Pierde 20 de salud por golpe del Pato. |
| Ramón García | El Pato oye la música a 18 m de distancia. |
| Pepe Pastor | Acumula un 40 % menos de cansancio al caminar. |
| Carlos Robles | Pierde la mitad de cordura en las persecuciones. |
| Jose Alberto Oltra | La sed aumenta un 25 % más despacio. |
| Rubén Agulló | Cada encargo suma 5 puntos menos de desfase. |
| Manuel Rocamora | Recupera 4 de salud por bocado de bocadillo, hasta 12 por unidad. |
| Martin Olivares | Correr consume un 20 % menos de energía. |
| Stivo Martínez | Gana 4 € extra por encargo. |
| Carlos Micó | Cada rotura suma solo 2 de desfase. |
| Alex Moltó | Recupera hasta 15 de cordura al descansar. |
| Alejandro Gisbert | El hambre aumenta un 30 % más despacio. |
| María García | Cada trago solo sube 10 puntos la vejiga. |
| Juan Lozano | Acumula un 35 % menos de cansancio al correr. |
| Iván Gabriel Micluti | Recupera energía un 25 % más rápido. |
| David Bernabeu | Recibe un bocadillo por encargo. |
| Ezequiel Díaz | Puede correr con cargas pesadas. |

## Orientarte por Ibi

El [radar](https://github.com/crm107-ua/trollers-town/blob/main/docs/RADAR.md) gira contigo. La flecha turquesa marca tu posición y el extremo rojo de la brújula indica el norte. Busca el rombo dorado del objetivo y la línea turquesa de la ruta. En combate, los triángulos rojos invertidos señalan rivales.

Durante los encargos, sigue el rombo turquesa hacia el siguiente giro. La parte superior de la pantalla indica la distancia que falta y los nombres de las calles cercanas a tu posición y al destino. Pulsa **Tab** y elige **Ruta** para abrir el mapa. El norte está arriba. Tu posición aparece en rojo y el recorrido en turquesa.

| Vista | Qué muestra |
|---|---|
| **Todo Ibi** | El conjunto de calles incluido en el juego y los seis destinos. |
| **Trayecto** | La ruta entre tu posición y el objetivo actual. La escala se ajusta al recorrido. |
| **A mi alrededor** | Las calles próximas y los servicios. F indica fuente, B indica banco y W indica aseo. Estas letras son símbolos del plano. |

Pasa el cursor por una calle para consultar su nombre. El móvil también muestra el saldo, las mejoras, los decretos y el altavoz desde la fase del parque. En **Cuidados** puedes ver tus necesidades y provisiones. Cierra el móvil con **Tab** o **Esc**.

## La primera noche

El reloj arranca al salir del entorno de la sede. Un minuto del juego equivale a dos segundos reales. Dispones de hasta 22 minutos de juego activo. La pausa, la elección de cartas y la lectura inicial de un decreto detienen el reloj. **El tiempo sigue corriendo mientras consultas el móvil.**

1. **Kansas · 30 puntos.** Ve a Asia Kebab, en la Tartana. Colócate delante del pedido **K**. Pulsa **E** para recoger la bolsa y **F** para guardarla. Mantén **E** para encajar los dos vasos K en el portavasos. Llévalo en la mano hasta la mesa junto a las máquinas y mantén **E** para entregar. Si se rompen los vasos, vuelve al mismo mostrador para reponerlos gratis.
2. **Vodafone · 45 puntos.** Compra dos latas y una botella de agua por 2 € cada una. Pulsa **E** para comprar, suelta y vuelve a pulsar **E** para recoger la bebida. Guárdala con **F**. Si hay un atasco, acércate al lateral naranja y mantén **E** dos segundos. El producto ya está pagado.
3. **Real Míchigan · 90 puntos.** Recoge el altavoz de la mesa y camina al Derramador. Dentro del círculo, sigue los avisos de **E** para colocar el altavoz, descargar las bebidas, desplegar la silla y encender la música. Acumula **180 segundos** de música a menos de 20 m de la reunión. Si te alejas o la música se apaga, el contador se detiene. Tras 15 segundos seguidos de interrupción, pierde un segundo de avance por cada segundo que pase.
4. **Regreso.** Tras cada encargo, elige una de las tres mejoras. Puedes marcar la vuelta a la sede en el móvil para cobrar antes de completar la ruta. Si terminas los tres encargos, sumas 165 puntos antes de las mejoras. Recupera el altavoz y llévalo a la sede para sumar 40 más. Acércate a la mesa, pulsa **E** y confirma el cobro.

Si oyes dos chasquidos, busca al **Suplente** y apunta la linterna hacia él durante dos segundos. Guarda la distancia. Un graznido avisa de que **el Pato** está alerta. Usa los obstáculos para que te pierda de vista y aléjate. El altavoz pesa 9 kg y normalmente impide correr. Puedes soltarlo y volver a buscarlo.

## Controles del viernes

| Teclas | Acción |
|---|---|
| WASD y ratón | Caminar y mirar |
| ← y → · ↑ y ↓ | Girar a la izquierda o a la derecha y mirar arriba o abajo |
| Mayús y Espacio | Correr y saltar sin carga |
| E | Interactuar. Mantén la tecla cuando lo indique la pantalla |
| Clic izquierdo y rueda | Coger o soltar un objeto y ajustar su distancia |
| Mantener el botón derecho | Sin carga, acercar la vista. Con carga, girar el objeto |
| R | Enderezar un objeto |
| 1, 2, 3 y F | Seleccionar un hueco de la mochila y guardar o sacar la pieza |
| I o Tab → Provisiones | Abrir el bolsillo de 8 productos, consultar efectos y elegir qué llevar en la mano. En la sede puedes comprar, rellenar agua y reciclar envases. El saldo reservado para encargos queda protegido. |
| Mantener Q o C sin moverte | Beber o comer por porciones. Soltar la tecla, moverte o abrir el móvil interrumpe el gesto. Solo se descuentan los tragos y bocados completos. |
| F con una provisión en la mano | Guardarla en el bolsillo, separado de los tres huecos de carga. |
| Tab → Efectos | Consultar alcohol, absorción pendiente, náuseas, resaca, equilibrio y penalizaciones activas. |
| Mantener X o VOMITAR durante 1,1 s | Vomitar cuando queden al menos 1 punto por absorber o 15 de náuseas. La acción tiene 32 s de espera. |
| Pantalla táctil durante El viernes | Abre MÓVIL → Provisiones. Con las manos libres de carga, mantén COMER o BEBER. Usa GUARDAR para conservar el producto y SOLTAR o COGER para dejarlo o recogerlo. |
| Clic izquierdo con una provisión o apuntando a ella | Soltar o recoger el producto con su contenido restante. Caben ocho objetos en el suelo. Al llegar al límite se reutiliza un envase vacío si lo hay, salvo la cantimplora. |
| B | Comprar un bocadillo en las máquinas por 3 € |
| Mantener E junto al servicio | Descansar en un banco, rellenar en la fuente o usar el aseo |
| Mantener H o G en la mesa de la sede | Comer gratis o rellenar la cantimplora |
| P | Abrir el panel de personajes |
| L | Encender o apagar la linterna |
| V | Pasar por tercera persona, primera persona y mira |
| Tab y Esc | Abrir o cerrar el móvil y acceder a la pausa |

**Alcohol y resaca en El viernes.** Desde la sede, pulsa I, entra en Comprar y pasa a Bebidas con alcohol. Selecciona la bebida en el bolsillo, sácala en la mano y mantén Q. El atajo con las manos vacías solo elige bebidas sin alcohol. Los valores son puntos del juego por envase, repartidos entre los tragos.

| Bebida | Tragos | Alcohol | EUR |
|---|---:|---:|---:|
| Radler | 3 | 5 | 2 |
| Cerveza | 3 | 8 | 2 |
| Tinto de verano | 3 | 12 | 3 |
| Chupito | 1 | 15 | 2 |
| Cubata | 3 | 20 | 4 |
| Cazalla | 1 | 22 | 3 |
| Vino | 5 | 25 | 5 |
| Litrona | 6 | 28 | 4 |

La absorción sigue durante la preparación y con el móvil abierto. Comer la ralentiza. Entre 10 y 54 puntos se pierde menos cordura al huir. A partir de 55, correr y girar bruscamente puede provocar una caída y soltar la carga. Con 85 se bloquea la carrera y con 95 llega un desmayo de cuatro segundos en el mismo sitio. El reloj de la noche sigue su curso normal.

Con 90 puntos de náuseas el personaje vomita automáticamente. Pierde hidratación y aumenta el hambre. Se elimina una parte del alcohol pendiente. La resaca puede durar después de quedarse sobrio. El agua, la comida y los bancos ayudan a recuperarse. En Ajustes desactiva Balanceo para quitar la oscilación y la visión doble, y Destellos para suprimir los pulsos, parpadeos y cambios de color.

Para silenciar todo, pulsa el **altavoz** junto a **trollers.es** o la tecla **M** en la portada. Vuelve a pulsar para recuperar la mezcla. El enlace abre la web de Trollers.

En **Más opciones → Ajustes** o en **Pausa → Ajustes** puedes cambiar el volumen o silenciar cada canal por separado. **Música** controla la banda sonora y el altavoz de la misión. **Ambiente** incluye lluvia, viento, calle y fuentes. **Sonidos y avisos** incluye menús, señales, recompensas y los avisos de cambio de arma, cargador vacío y linterna. **Efectos** controla pasos, voces, objetos, disparos e impactos. El silencio general conserva el estado de cada canal. Si has apagado los cuatro por separado, el altavoz indica **Activar todos** y recupera los niveles guardados o el valor inicial de los canales que dejaste a cero. **Guardar y volver** o **Esc** recuerda los cambios en ese navegador. **Restablecer audio** recupera los niveles iniciales. También puedes cambiar la sensibilidad del ratón, el balanceo y los destellos.

## Progreso

El efectivo caduca al terminar la noche. Al cobrar, el prestigio queda guardado. Con 30 puntos se abre el álbum de recibos, con 100 se desbloquea la mochila verde y con 200 aparece un distintivo. Al perder o abandonar, conservas el prestigio de los viernes anteriores. Una noche interrumpida no se puede reanudar.

El perfil se llama `viernes.json` y tiene una copia `.bak`. Se guarda en la carpeta de datos persistentes de Unity, normalmente `~/Library/Application Support/The Trollers/Trollers Town` en macOS y `%USERPROFILE%\AppData\LocalLow\The Trollers\Trollers Town` en Windows.

## Abrir el proyecto

En Unity Hub, abre **Trollers Town** con **6000.7.1f1**. Elige **Trollers → Abrir el viernes** o **Trollers → Abrir paseo por Ibi** y pulsa **Play**. Los menús **Trollers → Pruebas** y **Trollers → Compilar** permiten ejecutar ensayos y generar las aplicaciones. El archivo `ESTADO.md` describe las escenas, los recursos y las pruebas.

La ciudad combina calles, plantas de edificios y relieve de fuentes públicas con decorados artísticos y ubicaciones de juego provisionales. El plano sirve para orientarte dentro del juego. La documentación original del grupo, en `Trollers_Docs` y `Assets/Trollers/Editor/Documentacion`, incluye material de la zona de miembros. Los personajes incorporan imágenes del grupo. Consulta `CREDITOS.txt` para conocer las fuentes y las condiciones de uso del material personal.

## Vehículos

La conducción, los asientos, la radio PCM original y la sincronización de sala
están descritos en [docs/VEHICULOS.md](docs/VEHICULOS.md). Los comandos son
`W/S`, `A/D`, `Espacio`, `G` y `R`. La build de servidor continúa siendo Linux.
