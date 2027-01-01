# Personajes y peatones

La selección se guarda por índice de [Cabinet](../Trollers%20Town/Assets/Trollers/Runtime/Cabinet.cs). Se conserva el orden de las 18 plazas y la lectura de partidas y recibos. La revisión local utiliza dos bases atléticas del mismo autor. María usa la segunda y el resto la primera. Los 18 personajes tienen una primera versión personalizada a partir de Formación. La mochila sigue en el inventario, sin accesorio en la espalda.

| Uso | Modelo | Responsable de la instancia |
| --- | --- | --- |
| Portada, probador y personaje jugable | `Figure` con un índice de `Cabinet` | [Portada](../Trollers%20Town/Assets/Trollers/Runtime/Portada.cs), [Roster](../Trollers%20Town/Assets/Trollers/Runtime/Roster.cs) y [Friday](../Trollers%20Town/Assets/Trollers/Runtime/Friday.cs) |
| Suplente | `Figure` con el mismo índice y `phantom=true` | [Shadows](../Trollers%20Town/Assets/Trollers/Runtime/Shadows.cs) |
| Transeúntes | `Walker` con estilo propio | [Pedestrians](../Trollers%20Town/Assets/Trollers/Runtime/Pedestrians.cs) |
| Rivales | `Walker` con `enemy=true` | [Combate](../Trollers%20Town/Assets/Trollers/Runtime/Combate.cs) |
| Otros jugadores de sala | `Figure` con el índice remoto | [Salas](../Trollers%20Town/Assets/Trollers/Runtime/Salas.cs) |

## Modelos y animación

[Universal Base Characters](https://quaternius.com/packs/universalbasecharacters.html) y [Universal Animation Library](https://store.godotengine.org/asset/quaternius/universal-animation-library/) son de Quaternius, CC0. El [conversor y las fuentes](../Trollers%20Town/Tools/LEEME.md#dos-modelos-y-seis-clips-de-quaternius) permiten reproducir `Resources/Anatomia.bytes`. La revisión local ocupa 516.414 bytes antes de comprimir.

El horneado suaviza la diferencia de anchura entre tórax y cintura, ajusta la caída de los hombros y reduce el relieve del antebrazo y la pantorrilla. La transformación se aplica en la pose T a la superficie y a los centros de giro a la vez. El reposo recoge los codos, relaja los dedos, alinea las piernas y mantiene la respiración de la pista. En marcha se ajusta la separación de las manos por base. En trote y esprint se acercan los brazos al cuerpo conservando la flexión del codo. Son ajustes del recurso compartido. El jugador, las salas y el probador reproducen los mismos datos sin recalcular el contorno en cada fotograma.

| Base | Vértices | Triángulos | Huesos | Pesos por vértice |
|---|---:|---:|---:|---:|
| Superhero Male FullBody | 7.433 | 14.710 | 24 | Hasta 2 |
| Superhero Female FullBody | 7.744 | 15.452 | 24 | Hasta 2 |
| El Limón · Formación | 7.964 | 15.234 | 24 | Hasta 2 |
| Roberto Bernabeu · Formación | 7.628 | 14.802 | 24 | Hasta 2 |
| Ramón García · Formación | 7.827 | 15.396 | 24 | Hasta 2 |
| Pepe Pastor · Formación | 7.972 | 15.346 | 24 | Hasta 2 |
| Carlos Robles · Formación | 7.880 | 14.992 | 24 | Hasta 2 |
| Jose Alberto Oltra · Formación | 7.750 | 15.194 | 24 | Hasta 2 |
| Rubén Agulló · Formación | 7.804 | 15.074 | 24 | Hasta 2 |
| Manuel Rocamora · Formación | 7.701 | 15.148 | 24 | Hasta 2 |
| Martín Olivares · Formación | 7.560 | 14.884 | 24 | Hasta 2 |
| Stivo Martínez · Formación | 7.776 | 15.298 | 24 | Hasta 2 |
| Carlos Micó · Formación | 7.677 | 14.922 | 24 | Hasta 2 |
| Alex Moltó · Formación | 7.932 | 15.460 | 24 | Hasta 2 |
| Alejandro Gisbert · Formación | 7.607 | 14.876 | 24 | Hasta 2 |
| María García · Formación | 7.747 | 15.270 | 24 | Hasta 2 |
| Juan Lozano · Formación | 7.602 | 14.944 | 24 | Hasta 2 |
| David Bernabeu · Formación | 7.674 | 15.004 | 24 | Hasta 2 |
| Ezequiel Díaz · Formación | 7.908 | 15.442 | 24 | Hasta 2 |
| Iván Gabriel Micluti · Formación | 7.556 | 14.878 | 24 | Hasta 2 |

[FigureRig](../Trollers%20Town/Assets/Trollers/Runtime/FigureRig.cs) comparte las mallas y los clips por base. Cada figura posee una jerarquía, un `SkinnedMeshRenderer`, una submalla, un material y una paleta RGBA de 128 × 256 para los uniformes o 256 × 256 para El Limón, Roberto, Ramón, Pepe, Robles, Oltra, Rubén, Manuel, Martín, Stivo, Micó, Alex, Alejandro, María, Juan, Iván, David y Ezequiel. La textura deja de ser legible en CPU tras la subida. El formato UAL3 conserva 22 pistas y añade un pivote de nudillos en cada mano. Los cuatro dedos largos de cada lado se cierran juntos en función del ritmo y del agarre. El pulgar se mantiene ligado a la palma. El calzado se deforma con el pie y los metatarsos.

Ezequiel Díaz (`Cabinet.Ezequiel`, índice 17) es la figura central confirmada en la [foto de Formación](../PERSONAJES/Ezequiel_Diaz/Ficha.md). Lleva gafas redondeadas azul violáceo, bigote y barba corta. Las lentes son opacas con reflejos en el atlas. La chaqueta marina sobre camiseta clara, el pantalón y el calzado son interpretaciones del encuadre parcial.

David Bernabeu (`Cabinet.David`, índice 16) es la figura delantera a la derecha en la [foto de Formación](../PERSONAJES/David_Bernabeu/Ficha.md), confirmada por el equipo. Pelo levantado, bigote fino y mechón bajo el labio. La camisa oscura de cuello abierto, el pantalón y el calzado son interpretaciones.

Iván Gabriel Micluti (`Cabinet.Ivan`, índice 15) lleva tupé oscuro y barba completa según la [foto de Formación](../PERSONAJES/Ivan_Gabriel_Micluti/Ficha.md). La sudadera negra, el vaquero oscuro y las zapatillas se interpretaron a partir del primer plano.

Juan Lozano (`Cabinet.Juan`, índice 14) corresponde a la persona de la derecha en la [foto de Formación](../PERSONAJES/Juan_Lozano/Ficha.md). Lleva sombrero de montaña, gafas deportivas oscuras con patillas amarillas y camiseta azul. La espalda, el pantalón y las zapatillas son interpretaciones.

María García (`Cabinet.Maria`, índice 13) corresponde a la persona del centro con camiseta de rayas en la [foto de Formación](../PERSONAJES/Maria_Garcia/Ficha.md). Lleva media melena oscura y pendientes de aro. La espalda, el corte del pantalón caqui y las zapatillas de puntera blanca se han interpretado a partir de la vista parcial. Conserva el esqueleto y las animaciones de la segunda base.

Alejandro Gisbert (`Cabinet.Alejandro`, índice 12) viste de arlequín según la [referencia de Formación](../PERSONAJES/Alejandro_Gisbert/Ficha.md). Lleva máscara blanca, gafas, nariz roja, gorro de dos puntas y traje de rombos. La espalda, la pernera completa y los zapatos son interpretaciones.

Alex Moltó (`Cabinet.Alex`, índice 11) lleva melena rizada castaña, pendiente y camisa negra abierta según la [referencia de Formación](../PERSONAJES/Alex_Molto/Ficha.md). Se omite la copa para dejar las manos libres. La espalda, el pantalón y los zapatos son interpretaciones.

Carlos Micó (`Cabinet.Mico`, índice 10) lleva flequillo ladeado, barba corta, sudadera negra SCORPIUM y pantalón claro según la [referencia de Formación](../PERSONAJES/Carlos_Mico/Ficha.md). Se omiten las gafas que sostiene para mantener las manos libres. La espalda y el calzado son interpretaciones.

Stivo Martínez (`Cabinet.Stivo`, índice 9) conserva la sudadera gris de canalé sobre camiseta negra de la [referencia de Formación](../PERSONAJES/Stivo_Martinez/Ficha.md). Las referencias adicionales guían el pelo corto rizado, las mejillas, la sonrisa leve y la barba oscura. El bigote sigue el contorno del labio y la barba da volumen a la mandíbula. La espalda, los vaqueros y las zapatillas son interpretaciones.

Martín Olivares (`Cabinet.Martin`, índice 8) aparece sin gafas y conserva la camiseta roja de la [referencia de Formación](../PERSONAJES/Martin_Olivares/Ficha.md). Las fotos adicionales guían el pelo ondulado, las cejas arqueadas, los párpados, las mejillas y la sonrisa asimétrica. El bigote sigue el labio superior. El cuello se acorta en la malla, sin modificar los huesos compartidos. El pantalón, las zapatillas y la espalda son interpretaciones.

Manuel Rocamora (`Cabinet.Manuel`, índice 7) corresponde a la persona en primer plano con gorra clara en la [referencia de Formación](../PERSONAJES/Manuel_Rocamora/Ficha.md). Lleva visera curva, barba corta y camiseta gris carbón. La espalda, los vaqueros y las zapatillas son interpretaciones.

Rubén Agulló (`Cabinet.Ruben`, índice 6) lleva sudadera verde grisácea con capucha recogida, cordones, flequillo y gafas sobre la cabeza según la [foto de Formación](../PERSONAJES/Ruben_Agullo/Ficha.md). La copa se omite para dejar las manos libres. La cara frontal, el estampado completo, la espalda, el pantalón y el calzado son interpretaciones.

Jose Alberto Oltra (`Cabinet.Oltra`, índice 5) lleva camiseta blanca con una franja verde, pelo corto y mascarilla blanca plisada según la [foto de Formación](../PERSONAJES/Jose_Alberto_Oltra/Ficha.md). La mascarilla y los elásticos siguen la cabeza. Las mangas, la espalda, el pantalón y el calzado son interpretaciones.

Carlos Robles (`Cabinet.Robles`, índice 4) conserva la camisa de rayas, las gafas de sol y el resto del conjunto de [Formación](../PERSONAJES/Carlos_Robles/Ficha.md). Las referencias adicionales se usaron para ajustar la mandíbula, las mejillas, la nariz, la sonrisa, las cejas, la barba y el corte de pelo. La textura reserva más resolución a la boca y al bigote. Las lentes siguen siendo opacas y se omite la geometría ocular cubierta. Las fotografías quedan fuera del juego.

Pepe Pastor (`Cabinet.Pepe`, índice 3) lleva americana oscura, cuello rosa de lunares, corbata estampada y rizos claros con los laterales cortos según su [foto de Formación](../PERSONAJES/Pepe_Pastor/Ficha.md). El volumen del pelo y el flequillo forman parte de la malla. La nuca, la espalda, el pantalón y el calzado son interpretaciones.

Ramón García (`Cabinet.Ramon`, índice 2) lleva gorro de punto con pompón, gafas de montura oscura, bufanda y abrigo acolchado según la [ficha de Formación](../PERSONAJES/Ramon_Garcia/Ficha.md). La espalda, el pantalón y el calzado son interpretaciones. La montura deja ver los ojos sin material transparente. El pompón sigue la cabeza y las manos conservan las animaciones del juego.

Roberto Bernabeu (`Cabinet.Roberto`, índice 1) lleva gorro verde de cuartel, borla roja, barba corta y camisa gris abierta según la foto de Formación. Espalda, bolsillos, pantalón oscuro y zapatos marrones son interpretaciones. Los flecos de la borla son fijos. El cuello se deforma con el pecho y la cabeza, sin arrastre de las clavículas en la nuca. El doble comparte geometría con paleta propia. `Resources/Roberto.bytes` ocupa 261.581 bytes.

La skin de El Limón (`Cabinet.Eduardo`, índice 0) toma de la foto de Formación la americana azul, la camisa, la corbata, las gafas oscuras, la barba cobriza y el puro. Las mangas y el pantalón se ajustan por secciones y el bajo de la americana sigue la pelvis y la zona lumbar. La parte de atrás, el pantalón y los zapatos son interpretaciones. Las gafas opacas, la barba y el puro están integrados en la malla, sin humo animado. El doble usa la misma geometría y otra paleta. `Resources/Limon.bytes` ocupa 268.925 bytes e incluye el atlas indexado. Se genera sin incorporar las fotos ni duplicar los clips.

La mirada se reparte entre el cuello y la cabeza. Las orientaciones se filtran en el espacio del personaje para conservar las oscilaciones del clip sin copiar un salto instantáneo de cámara. La mandíbula se pondera hacia la cabeza. El brazo y la muñeca tienen tiempos de respuesta distintos. Al soltar un objeto se mantiene el último objetivo relativo al jugador mientras disminuye la influencia del agarre. Las manos describen un arco hacia fuera al volver al costado.

[Figure](../Trollers%20Town/Assets/Trollers/Runtime/Figure.cs) interpola las rotaciones locales y la traslación de pelvis. Los clips proceden de `Idle_Loop`, `Walk_Loop`, `Jog_Fwd_Loop`, `Sprint_Loop`, `Jump_Loop` y `Sitting_Idle_Loop`. La conversión recoge la pierna retrasada en reposo, eleva la mirada y mezcla el trote con un 34 % de marcha en fase. Se mide la planta deformada para ajustar la altura de cada base. La transición entre marchas conserva la fase del ciclo.

Al andar se planta el talón y se transfiere el apoyo a los metatarsos. En el trote el apoyo se acorta y en el esprint se recibe el peso con la parte delantera. El conversor compensa el avance del personaje en el punto inferior del calzado, resuelve el alcance de la rodilla y conserva el vuelo entre pasos. Las pistas de trote y esprint se muestrean al doble de frecuencia durante la conversión. Durante las mezclas con el reposo o entre ritmos, `Figure.Sole` estima el nivel de la planta antes de escribir los huesos y eleva la pelvis si la mezcla hunde los pies. Esta corrección no inmoviliza el pie en el mundo durante los giros o las frenadas.

[Stride](../Trollers%20Town/Assets/Trollers/Runtime/Stride.cs) continúa controlando la velocidad del motor. El sonido de los pasos usa la longitud del ciclo de la figura. El giro, la mirada, las manos con carga y la diferencia de altura entre apoyos se ajustan en ejecución. No hay clips independientes de arranque, parada, giro lateral o retroceso. Al ir hacia atrás se recorre el ciclo en sentido inverso. Al frenar, el pie en vuelo termina el paso al ritmo que va perdiendo la pista. Al invertir la marcha cerca de cero se acorta la duración del paso de recuperación.

Al desplazarse de lado, el pie exterior abre la zancada y el interior se recoge. La separación y la cadencia se ajustan a la velocidad. La mezcla de la postura lateral y el sentido de avance se suavizan por separado para poder cambiar entre A y D sin pasar por una zancada frontal. El personaje puede seguir sujetando la carga hacia delante.

En partida hay un rayo base por pie hacia la capa 8 cerca de la puntera. Se consulta también el talón si el suelo baja, al retroceder o al abrir el paso lateral. Durante la marcha se estima una vez por paso si la siguiente huella cae sobre una arista y se corrige la longitud antes de apoyar. En vuelo se sondea el suelo por delante para salvar desniveles. Las consultas adicionales son condicionales. Una bajada breve de la cápsula desde el último suelo firme conserva el paso, sin modificar la gravedad ni las colisiones.

Cada pie usa la normal filtrada para orientar el calzado y compara la misma marca del talón, antepié o puntera en dos poses consecutivas. Se limita la torsión y se suelta la corrección durante el vuelo. En la parada el personaje puede recolocar cada pie por separado. La pelvis baja según el alcance de las piernas y las rodillas conservan el plano de flexión de la captura. El cálculo se hace antes de escribir los huesos. El probador, el doble, el salto y la postura sentada prescinden del anclaje. Perder el suelo o desplazar la raíz más de un metro de golpe borra el apoyo anterior. Las consultas puntuales pueden omitir una esquina estrecha o un borde en diagonal.

## Probador y relevo

El probador aísla los modelos en la capa 10 y usa tiempo sin escala. `SwitchActor` cambia la figura, la habilidad y el aspecto del doble. Debe conservar la misma noche, posición, reloj, cámara, mochila y carga.

En el probador, **Caminar** muestra una marcha a 1,5 m/s. En partida, sin Shift, el personaje recorre 4,1 m/s y trota. Para comparar cambios de animación conserva la velocidad en ambas tomas. Observa de perfil si la pierna se estira al pasar el peso sobre el pie, si el talón de atrás se levanta antes de despegar y si la pelvis vuelve a bajar al recibir el siguiente paso. **Esprint** alcanza 7,6 m/s. Prueba también el primer plano, el giro de la vista, el cambio al índice 13 y **Carga**. Las fotografías del prototipo y el banco de caras se conservan para el editor. Los nuevos avatares prescinden de esos recursos. Mantén las fotos, coordenadas y atlas históricos sujetos a las mismas restricciones de privacidad.

## Vida de las calles

[Walker](../Trollers%20Town/Assets/Trollers/Runtime/Walker.cs) y [WalkerSkin](../Trollers%20Town/Assets/Trollers/Runtime/WalkerSkin.cs) construyen cuerpos articulados, caras, peinados y ropa mediante secciones de malla y una paleta local. Los identificadores de estilo son independientes de `Cabinet`. Cada peatón usa un solo `SkinnedMeshRenderer`. Los tres estilos de rival separan tronco, cabeza y extremidades para el modo opcional. Si se usa `Detach`, el propietario del encuentro debe retirar también las ramas separadas.

`Friday.StartRun` crea el vecindario bajo la raíz de la partida. `Pedestrians.Tick` selecciona tramos cercanos de `AtlasRoads`, el callejero de `BakedTown` y cruces de las plazas. Antes de avanzar comprueba suelo, pendiente y obstáculos. Los peatones ajustan el rumbo, se miran, ceden espacio, hacen pausas y reaccionan a `Friday.Noise` mediante `Alert`. No tienen colisionadores propios. En espacios estrechos pueden solaparse o dar media vuelta.

El límite es de 12 peatones en escritorio y 7 al compilar con `UNITY_WEBGL`. Las figuras se reutilizan y las poses lejanas se actualizan con menor frecuencia. Es una simulación local. Al volver a un barrio puede cambiar la población. El límite web es una decisión de presupuesto y queda por medir el rendimiento en cada navegador de destino.

Los peatones y las seis variantes de infectado comparten únicamente la base facial genérica de [Anatomia.cs](../Trollers%20Town/Assets/Trollers/Runtime/Anatomia.cs), derivada de la malla canónica de MediaPipe bajo Apache 2.0. Las proporciones y la superficie cambian con el estilo. El infectado añade mandíbula articulada y dos niveles de detalle. La sombra de contacto sigue los tobillos y las cajas con una máscara local reutilizable de 256 × 256 en equipos con textura R8.

## Cambios y validación

- Para añadir un personaje conserva todos los índices previos. Actualiza `Cabinet`, habilidades, mapas de origen, límites de selección, paletas, asignación de base, servidor y pruebas.
- **Nueva variante de calle.** Amplía los estilos y paletas de `WalkerSkin.Pattern` y la selección de `Pedestrians`. Conserva su generador aleatorio independiente. Para ajustar el tránsito, registra los tramos bloqueados y comprueba los colisionadores antes de añadir desvíos.
- Desde el menú de inicio en Play ejecuta [A19](PRUEBAS.md). Inspecciona los dos cuerpos en plano, después comprueba pendientes, salto, asiento y agarre en tercera persona. Los presupuestos de geometría no miden el coste de GPU.
- **Prueba en calle.** En partida y paseo, observa `Vecindario` en la jerarquía. Comprueba cambios de dirección, cruces, pendientes, frenadas, avisos por ruido y regreso al menú. Repite con carga y al cambiar de cámara. En el Profiler compara tiempo de CPU, asignaciones y cantidad de mallas tras varias entradas y salidas.
