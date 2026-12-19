# Dirección artística del arsenal

Los cinco modelos son utilería original del juego. La silueta y el acabado permiten identificar cada pieza cuando aparece en el suelo, en las manos o de espaldas al jugador. La paleta combina acero frío, detalles cálidos y pequeños puntos de luz. El contraste se concentra en la parte superior y trasera, que ocupa más pantalla en primera persona.

## Identidad de cada modelo

| ID | Modelo | Silueta, acabado y movimiento que conviene comprobar |
| --- | --- | --- |
| 0 | Ráfaga | Cuerpo compacto pavonado, inserciones turquesa, visor abierto y banda de color en la carga curva. La pieza lateral retrocede y vuelve a su sitio. |
| 1 | Martillo | Dos tubos paralelos, madera veteada y placas grabadas con espirales doradas. El frente bascula y la carga acompaña el giro. |
| 2 | Centella | Perfil corto de pistola, corredera plateada, acentos de cobre y referencias luminosas de dos colores. La carga sale por la empuñadura. Carece de culata. |
| 3 | Bruma | Perfil alargado de precisión, acabado verde, almohadillas oscuras y mira telescópica con anillos, torretas y reflejo azulado. La pieza móvil combina giro y traslación. |
| 4 | Trueno | Silueta de asalto, acabado arena, carril largo, óptica cilíndrica y aro delantero. La culata tiene espacios abiertos y la carga presenta nervaduras. |

Los índices son compartidos con el resto del juego. Conserva su orden y usa `WeaponView.Name(id)` para el nombre corto. La presentación gráfica se puede revisar con independencia de las reglas del encuentro.

## Impactos y sonido

[WeaponMarks.cs](../Trollers%20Town/Assets/Trollers/Runtime/WeaponMarks.cs) reutiliza una malla para un máximo de 144 marcas y 192 partículas. Los bordes se comprueban antes de fijar la huella. Los efectos distinguen paredes, losas, asfalto, metal, madera, tierra y agua según la geometría física. La lluvia y la iluminación modifican la lectura de la superficie.

Las cinco armas tienen impulsos, fogonazos y sonidos propios en [ArmasAudio.cs](../Trollers%20Town/Assets/Trollers/Runtime/ArmasAudio.cs). Los demás clientes reconstruyen el disparo a partir de la dirección aceptada por el servidor. Las marcas son temporales y locales. El decorado sin colisión independiente utiliza la superficie que hay detrás. Los impactos no derriban estructuras ni cambian la navegación o las líneas de tiro.

## Cámaras y miras

**V** recorre tercera persona, primera libre y primera con mira fija. Con el botón derecho se apunta de manera temporal. [Camara.cs](../Trollers%20Town/Assets/Trollers/Runtime/Camara.cs) calcula la distancia de seguimiento con detección de paredes y adapta el campo de visión y la sensibilidad angular a cada visor. Ráfaga ofrece 1,6×, Martillo 1,3×, Centella 1,45×, Bruma 4,5× y Trueno 2,4×. Los dos últimos usan un aro óptico que se compone sobre la imagen de la cámara principal. No se renderiza una segunda escena.

## De la geometría al fotograma

[Arsenal.cs](../Trollers%20Town/Assets/Trollers/Runtime/Arsenal.cs) contiene `TT.WeaponView`. La raíz se orienta hacia +Z con +Y hacia arriba. El origen visual está en el cuerpo central, encima de la empuñadura. [WeaponSculpt](../Trollers%20Town/Assets/Trollers/Runtime/WeaponSculpt.cs) genera perfiles redondeados, tubos, aristas biseladas y adornos a partir de secciones sucesivas. Al cerrar cada grupo, calcula las normales, suaviza las costuras y sube la malla a la GPU.

[WeaponModels](../Trollers%20Town/Assets/Trollers/Runtime/WeaponModels.cs) divide cada modelo en cuerpo, conjunto móvil, carga y culata. Cada grupo reúne muchas formas en una malla. Durante el movimiento cambian sus transformaciones. [WeaponGloves](../Trollers%20Town/Assets/Trollers/Runtime/WeaponGloves.cs) aporta los dos guantes, las dos mangas y el fogonazo compartidos.

- `new WeaponView(parent)` prepara la vista equipada. `Select(id)` intercambia referencias a las mallas. La primera selección de cada modelo genera su geometría.
- `Pose(position, rotation, recoil, reload, firing, firstPerson, aim)` recibe posición y rotación base en el mundo. La propia vista aplica los giros de retroceso y recarga. Pasarlos también en la rotación base duplicaría el movimiento.
- `recoil` va de 0 a 1. `reload` es la fracción de tiempo restante y desciende de 1 a 0. La entrada `firing` habilita un destello breve. Con los destellos desactivados debe permanecer en falso.
- En primera persona se oculta la culata, las mangas se adaptan a las muñecas y la mano de apoyo acompaña la recarga. En tercera se ocultan las extremidades auxiliares y se ven los brazos del personaje.
- `WeaponView.Pickup(parent, id)` devuelve una raíz de exposición con los mismos acabados. El sistema que crea esa raíz controla su posición y duración.

## Materiales y luz

[Armas.shader](../Trollers%20Town/Assets/Trollers/Resources/Armas.shader) utiliza el sombreado físico de URP. El color de vértice aporta la base y su canal alfa codifica el tipo de superficie. Mantén el mismo código en todos los vértices de una cara para evitar que la interpolación mezcle acabados incompatibles.

[WeaponLease](../Trollers%20Town/Assets/Trollers/Runtime/WeaponLease.cs) genera una textura lineal RGBA de 256 × 256 con niveles de detalle. Sus canales contienen cepillado metálico, veta de madera, tejido y desgaste. El shader los combina con la metalicidad, el pulido, el relieve superficial y la humedad del escenario. Las pequeñas señales y el destello usan emisión.

Las lentes son opacas y simulan una reflexión según el ángulo de vista. La retícula dibujada en el mundo de juego debe quedar libre por encima del modelo al apuntar. El reflejo de la lente y las marcas de la óptica son detalles visuales. Los brazos se ajustan mediante transformaciones de las mangas y los guantes, con un gesto común para los cinco modelos.

## Presupuesto gráfico

Recuento estático de las mallas completas, incluidas las piezas que se ocultan en determinadas vistas.

| Recurso | Vértices | Triángulos | Bytes de malla estimados |
| --- | ---: | ---: | ---: |
| Ráfaga | 8.756 | 8.120 | 363.936 |
| Martillo | 7.715 | 6.688 | 317.868 |
| Centella | 4.336 | 3.948 | 179.784 |
| Bruma | 8.414 | 7.096 | 345.480 |
| Trueno | 9.562 | 8.092 | 392.784 |
| Guantes, mangas y fogonazo | 4.964 | 5.318 | 210.612 |

El cálculo usa 36 bytes por vértice y dos por índice. Con los cinco modelos, los extras y 349.524 bytes de textura, el total estimado es de **2.159.988 bytes, unos 2,06 MiB**. Esta cifra excluye programas de shader, materiales, transformaciones, memoria temporal y sobrecostes del controlador gráfico.

En Play, `WeaponView.BufferBytes` y `WeaponView.TriangleCount` cuentan los recursos compartidos ya creados. Se puede contrastar el presupuesto tras seleccionar los cinco modelos. Para medir consumo real, revisa el Profiler en el dispositivo de destino y las llamadas de dibujo en Frame Debugger. Las pasadas de profundidad y sombras también cuentan.

Cada raíz conserva una referencia al banco común. Destruye el objeto raíz al retirarlo de forma definitiva. Desactivarlo conserva los recursos para su reutilización. Al destruir la última raíz se liberan las mallas, el material y la textura.

## Ampliación y rendimiento

1. Añade el modelo al final de las tablas de `WeaponView`. Revisa los límites de índices, el tamaño del banco, el selector de `WeaponSculpt.Build` y los consumidores del ID.
2. Dibuja primero la silueta y comprueba su encuadre. Agrupa el detalle fijo con el cuerpo y reserva mallas independientes para los elementos que cambien de pose. Una pieza ausente puede devolver una malla nula.
3. Reutiliza el material y los acabados existentes. Para añadir un acabado, asigna un código libre de vértice y define su respuesta en el shader. Mantén el formato de índices de 16 bits o actualiza el cálculo de memoria si cambia.
4. Ajusta la altura de la óptica, la mano de apoyo, el origen del destello y las curvas de movimiento. Revisa las transiciones completas en ambos sentidos.
5. Para WebGL, compara el coste de la primera selección con los cambios posteriores. Si hay pausas, distribuye la generación entre varios fotogramas. Si predominan las llamadas de dibujo, evalúa una malla simplificada por modelo para objetos lejanos. Mide el coste adicional de conservar esas copias.

## Primera persona en Unity

Estas capturas corresponden al mismo punto de la Palla en Play a 1920 × 1080. La cámara se renderizó sin superponer el HUD. El contador al seleccionar los cinco modelos dio 39.262 triángulos y 2.159.988 bytes de recursos compartidos.

| Ráfaga | Martillo |
| --- | --- |
| [![Ráfaga](imagenes/Arma0.png)](imagenes/Arma0.png) | [![Martillo](imagenes/Arma1.png)](imagenes/Arma1.png) |
| **Centella** | **Bruma** |
| [![Centella](imagenes/Arma2.png)](imagenes/Arma2.png) | [![Bruma](imagenes/Arma3.png)](imagenes/Arma3.png) |

[![Trueno](imagenes/Arma4.png)](imagenes/Arma4.png)

## Verificación visual

- [ ] Examina los cinco perfiles en el suelo, de frente, por detrás y a tres cuartos. Busca tapas invertidas, huecos, aristas negras o superficies que parpadean.
- [ ] Comprueba primera y tercera persona, reposo y movimiento, formato panorámico y ventana estrecha. Revisa la unión de manos, puños y mangas.
- [ ] Alterna la vista normal y la de apuntado. Verifica que el centro de pantalla queda despejado, especialmente con Bruma y Trueno.
- [ ] Observa una recarga completa y un cambio de modelo. Comprueba el regreso a la pose de reposo y que el destello desaparece al soltar la entrada.
- [ ] Compara sol, sombra, noche y lluvia. Revisa que los metales conserven volumen y que luces y reflejos no oculten los contornos.
- [ ] Repite entradas y salidas del encuentro. Comprueba que los contadores se estabilizan al reutilizar modelos y vuelven a cero tras destruir la última raíz.
