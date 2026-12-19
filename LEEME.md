# The Trollers · One More Friday

**Versión 0.8.0** · Un jugador · Teclado y ratón · Unity 6000.7.1f1

Es viernes en Ibi. Son las 20:00. Tienes que recoger la cena, comprar bebidas y montar una quedada junto al estanque. **Vuelve a la sede y confirma el cobro antes de las 07:00** para conservar los puntos de la noche.

## Abrir el juego

En el repositorio puedes [descargar la aplicación de tu plataforma](https://github.com/crm107-ua/trollers-town/blob/main/Builds/README.md). Si recibiste un ZIP, extrae todo su contenido antes de empezar.

- **Mac con chip de Apple o procesador Intel**. Abre `Builds/Mac/Trollers Town.app`.
- **Windows x64**. Abre `Builds/Windows/Trollers Town.exe`. Mantén el ejecutable, la carpeta de datos y las bibliotecas juntos.
- **Windows ARM64**. En equipos con este procesador, abre `Builds/Windows-ARM64/Trollers Town.exe`. Mantén todos los archivos de esta versión juntos.

La aplicación universal de Mac tiene firma local y carece de notarización de Apple. Los ejecutables de Windows son versiones de prueba sin firma de distribución. La primera descarga de una aplicación de prueba puede mostrar un aviso del sistema.

Para explorar sin reloj, desgaste ni amenazas, selecciona **Pasear por Ibi** en el menú. Sigue las indicaciones desde la Palla hasta la plaza de la Iglesia, pasa por Los Arge y regresa a la Palla. Puedes seguir caminando después de completar el paseo. Con **Esc** abres la pausa para volver al menú.

Para jugar el viernes, selecciona a un miembro del gabinete y pulsa **Enter**. La semilla determina la posición del pedido y los posibles atascos. Si repites las decisiones, también se repiten los decretos y las opciones de mejora.

## Probar la luz y el tiempo

Con **Y** pasas por automático, sol, nubes, lluvia y aguacero. Con **U** eliges luz automática, atardecer, noche, amanecer o día. También puedes pulsar los dos botones de la pausa. Elige sol y noche para ver estrellas, o aguacero y noche para ver los charcos bajo las farolas. Deja unos segundos para que cambie el tiempo. En el paseo, la luz automática completa un ciclo en unos seis minutos. La hora límite del viernes se mantiene aunque cambies la iluminación.

En el navegador de escritorio, abre el juego con `python3 scripts/web.py --open` desde el repositorio. Usa las teclas **Y** y **U**. El navegador puede reservar F5 para recargar. Haz clic dentro del juego para activar el sonido y capturar el ratón. Consulta la [guía web](https://github.com/crm107-ua/trollers-town/blob/main/docs/WEB.md).

## Combate en la plaza

Desde **Más opciones** puedes activar **Desmembramiento** antes de seleccionar **Combate en la plaza**. Está desactivado al abrir el juego. Los tres rivales ficticios llevan una barra roja. Los peatones se apartan del ruido y quedan fuera de los blancos. Es un encuentro independiente del viernes, sin recibos ni recompensas.

- **Clic izquierdo** dispara. **Botón derecho** aproxima la vista. **R** recarga ocho unidades.
- **G** alterna entre Ráfaga y Martillo. **4** y **5** los seleccionan directamente. Martillo consume dos unidades.
- **P** cambia de personaje, **V** cambia de cámara y **Esc** abre la pausa. Al ganar o caer, pulsa **Intro** para repetir.

## Los 18 personajes

La partida empieza en tercera persona. Usa **V** para cambiar a primera persona o volver a la vista exterior. Pulsa **P** en el menú, durante el paseo o en mitad de una misión. También puedes abrir **Cambiar personaje** en la pausa.

1. Elige un nombre con el ratón o con las flechas. La marca naranja indica tu personaje actual.
2. Arrastra el modelo o pulsa **A** y **D** para girarlo. Alterna entre el primer plano y el cuerpo entero con **V**. Prueba las poses de reposo, marcha, carrera y carga.
3. Pulsa **Enter** para confirmar o **Esc** para cancelar. El reloj se detiene mientras eliges. Conservas la misión, el estado, el pedido, lo que llevas en la mochila y la posición. La nueva habilidad actúa a partir de ese momento. La selección que confirmas se recuerda al volver a abrir el juego.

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
| Manuel Rocamora | Recupera hasta 12 de salud al comer. |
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

Sigue el rombo turquesa hacia el siguiente giro. La parte superior de la pantalla indica la distancia que falta y los nombres de las calles cercanas a tu posición y al destino. Pulsa **Tab** y elige **Ruta** para abrir el mapa. El norte está arriba. Tu posición aparece en rojo y el recorrido en turquesa.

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

## Controles

| Teclas | Acción |
|---|---|
| WASD y ratón | Caminar y mirar |
| Mayús y Espacio | Correr y saltar sin carga |
| E | Interactuar. Mantén la tecla cuando lo indique la pantalla |
| Clic izquierdo, botón derecho y rueda | Coger o soltar, girar una carga y ajustar la distancia |
| R | Enderezar un objeto |
| 1, 2, 3 y F | Seleccionar un hueco de la mochila y guardar o sacar la pieza |
| Q y C | Mantener dos segundos sin moverte para beber o comer |
| B | Comprar un bocadillo en las máquinas por 3 € |
| Mantener E junto al servicio | Descansar en un banco, rellenar en la fuente o usar el aseo |
| Mantener H o G en la mesa de la sede | Comer gratis o rellenar la cantimplora |
| P | Abrir el panel de personajes |
| L y V | Encender la linterna y cambiar entre primera y tercera persona |
| Tab y Esc | Abrir o cerrar el móvil y acceder a la pausa |

En **Ajustes** puedes modificar la sensibilidad del ratón, los volúmenes, el balanceo y los destellos.

## Progreso

El efectivo caduca al terminar la noche. Al cobrar, el prestigio queda guardado. Con 30 puntos se abre el álbum de recibos, con 100 se desbloquea la mochila verde y con 200 aparece un distintivo. Al perder o abandonar, conservas el prestigio de los viernes anteriores. Una noche interrumpida no se puede reanudar.

El perfil se llama `viernes.json` y tiene una copia `.bak`. Se guarda en la carpeta de datos persistentes de Unity, normalmente `~/Library/Application Support/The Trollers/Trollers Town` en macOS y `%USERPROFILE%\AppData\LocalLow\The Trollers\Trollers Town` en Windows.

## Abrir el proyecto

En Unity Hub, abre **Trollers Town** con **6000.7.1f1**. Elige **Trollers → Abrir el viernes** o **Trollers → Abrir paseo por Ibi** y pulsa **Play**. Los menús **Trollers → Pruebas** y **Trollers → Compilar** permiten ejecutar ensayos y generar las aplicaciones. El archivo `ESTADO.md` describe las escenas, los recursos y las pruebas.

La ciudad combina calles, plantas de edificios y relieve de fuentes públicas con decorados artísticos y ubicaciones de juego provisionales. El plano sirve para orientarte dentro del juego. La documentación original del grupo, en `Trollers_Docs` y `Assets/Trollers/Editor/Documentacion`, incluye material de la zona de miembros. Los personajes incorporan imágenes del grupo. Consulta `CREDITOS.txt` para conocer las fuentes y las condiciones de uso del material personal.
