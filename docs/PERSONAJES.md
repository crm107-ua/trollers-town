# Personajes y peatones

El proyecto mantiene dos familias de modelos. El reparto jugable utiliza las referencias del grupo. Los peatones y los rivales opcionales son adultos ficticios generados con geometría propia. Estos últimos son adecuados para probar animaciones, capturar incidencias y medir rendimiento sin exponer retratos personales.

| Uso | Modelo | Responsable de la instancia |
| --- | --- | --- |
| Portada, probador y personaje jugable | `Figure` con un índice de `Cabinet` | [Portada](../Trollers%20Town/Assets/Trollers/Runtime/Portada.cs), [Roster](../Trollers%20Town/Assets/Trollers/Runtime/Roster.cs) y [Friday](../Trollers%20Town/Assets/Trollers/Runtime/Friday.cs) |
| Suplente | `Figure` con el mismo índice y `phantom=true` | [Shadows](../Trollers%20Town/Assets/Trollers/Runtime/Shadows.cs) |
| Transeúntes | `Walker` con estilo propio | [Pedestrians](../Trollers%20Town/Assets/Trollers/Runtime/Pedestrians.cs) |
| Rivales | `Walker` con `enemy=true` | [Combate](../Trollers%20Town/Assets/Trollers/Runtime/Combate.cs) |

## Lectura a escala de juego

El personaje con ID 0 usa el nombre visible **El Limón** cuando el jugador no escribe un apodo. Su clave de recursos sigue siendo `Eduardo_Paya` para conservar fotos y partidas. Los 18 personajes conservan su fotografía proyectada. [Expression.cs](../Trollers%20Town/Assets/Trollers/Runtime/Expression.cs) articula los párpados y las córneas. [Retrato.shader](../Trollers%20Town/Assets/Trollers/Resources/Retrato.shader) distingue tejido, piel, pelo, ojos y lentes. Contrasta los bordes de la mandíbula y las gafas girando el modelo. Una sola foto frontal deja sin documentar el perfil y la nuca.

Los peatones y las seis variantes de infectado comparten únicamente la base facial genérica de [Anatomia.cs](../Trollers%20Town/Assets/Trollers/Runtime/Anatomia.cs), derivada de la malla canónica de MediaPipe bajo Apache 2.0. Las proporciones y la superficie cambian con el estilo. El infectado añade mandíbula articulada y dos niveles de detalle. La sombra de contacto sigue los tobillos y las cajas con una máscara local reutilizable de 256 × 256 en equipos con textura R8.

## Del material original al retrato

Para jugar basta con el recurso preparado `Assets/Trollers/Resources/Rostros.asset`. Si falta o solo contiene un puntero de Git LFS, consulta [Montaje](MONTAJE.md). Regenerar las caras es una operación de producción separada.

1. El índice `PERSONAJES/Personajes.json` enlaza fichas y referencias. El orden persistente lo define [Cabinet](../Trollers%20Town/Assets/Trollers/Runtime/Cabinet.cs). Los seis primeros elementos del JSON se leen en el orden `1, 3, 5, 0, 2, 4` para corresponder con el reparto. Los demás mantienen su posición.
2. [detect.py](../Trollers%20Town/Tools/Personajes/detect.py) busca la cara más próxima al centro indicado para cada toma y guarda 468 puntos por detección en `vertices.json`. Usa la referencia de Formación salvo el índice 6, que emplea el avatar de Minijuego. En una foto de grupo, comprueba el encuadre antes de aceptar la detección.
3. [fit.py](../Trollers%20Town/Tools/Personajes/fit.py) ajusta los puntos a la malla de referencia de MediaPipe, compensa la perspectiva y combina muestras del lado visible en zonas ocultas. La máscara del índice 12 tiene una proyección manual. El resultado intermedio es `Tools/Generado/Editor/Caras.bytes`.
4. [FaceBake](../Trollers%20Town/Assets/Trollers/Editor/FaceBake.cs) lee la copia del binario en `Assets/Trollers/Editor`, proyecta las fotos a texturas de 512 × 512 y completa el cráneo. Actualiza en paralelo las mallas `heads`, los materiales `faces` y los materiales del doble `echoes`. Sigue la [guía de generadores](../Trollers%20Town/Tools/LEEME.md) sobre una copia. **Preparar rostros reemplaza los recursos compartidos.**
5. En ejecución, [Visage](../Trollers%20Town/Assets/Trollers/Runtime/FaceBank.cs) coloca el retrato y toma muestras de la piel para aproximar el color del cuello y las orejas. [Expression](../Trollers%20Town/Assets/Trollers/Runtime/Expression.cs) refina la superficie de las caras visibles a menos de unos 6,2 m de la cámara principal. La malla pasa de 900 a 3.561 vértices y mantiene la textura compartida. Los párpados, cejas y labios se animan según la visibilidad de esos rasgos en cada referencia.

**Privacidad.** El atlas preparado sigue mostrando rasgos reconocibles. Trata también las coordenadas, las fichas y las capturas como material del grupo. En incidencias usa índices, pasos de reproducción y medidas técnicas. Evita adjuntar fotos, archivos de detección o nombres personales. Para incorporar nuevas tomas, revisa su procedencia y el alcance de la autorización con el equipo. Consulta [Derechos](../DERECHOS.md) y [Créditos](../CREDITOS.txt).

## Qué comparar en el probador

Los números de esta tabla son índices internos desde cero. El selector muestra la posición desde uno. [Hair](../Trollers%20Town/Assets/Trollers/Runtime/Hair.cs) construye peinados, orejas y complementos. [FigureRig](../Trollers%20Town/Assets/Trollers/Runtime/FigureRig.cs) genera el cuerpo, las prendas y la mochila.

| Índices | Detalles de referencia para revisar |
| --- | --- |
| 0–2 | Corte corto, gafas, barba y puro en 0. Gorro con borla en 1. Gorro de lana, bufanda y gafas en 2. |
| 3–5 | Rizos claros y traje en 3. Polo de rayas verticales, cuello oscuro y gafas en 4. Mascarilla, pliegues y tiras en 5. |
| 6–8 | Flequillo y sudadera en 6. Gorra clara en 7. Pelo alto, camiseta roja y montura fina en 8. |
| 9–11 | Barba y prenda gris en 9. Estampado legible en 10. Pelo largo rizado y camisa oscura en 11. |
| 12–14 | Máscara, nariz y gorro de arlequín en 12. Pelo largo, aros y rayas horizontales en 13. Sombrero de ala ancha y gafas en 14. |
| 15–17 | Pelo peinado de lado y barba en 15. Camisa clara y pelo levantado por delante en 16. Montura fina y barba corta en 17. |

El ajuste parte de una vista principal por personaje. La resolución original, las sombras de las gafas y las oclusiones limitan el parecido. El perfil, la nuca, las proporciones corporales y las prendas fuera del encuadre se completan mediante decisiones artísticas. Conviene revisar frente, tres cuartos, perfil y espalda antes de validar un cambio.

## Movimiento y relevo

[Stride](../Trollers%20Town/Assets/Trollers/Runtime/Stride.cs) suaviza la velocidad mundial antes de mover el `CharacterController`. Distingue aceleración, frenada, inversión, carga y control en el aire. Tras un teletransporte, `Warp` reinicia ese impulso. [Figure.Animate](../Trollers%20Town/Assets/Trollers/Runtime/Figure.cs) recibe la velocidad efectiva en ejes locales, el estado de salto, la carga, el asiento y la inclinación de cámara.

- El esqueleto corporal conserva 15 articulaciones. Los pies usan cinemática inversa de dos segmentos, apoyo en el terreno de la capa 8 y rotación de talón y punta. La pelvis ajusta la altura y el peso lateral. Los hombros compensan el giro.
- La tela reparte el giro entre pelvis y pecho hasta las costillas bajas. En los trajes, la transición termina en la base de las solapas. El pecho se flexiona al cargar la pierna. La cervical amortigua hasta 9 mm del rebote local y orienta la mirada respecto al personaje para que el giro de los hombros no ladee la cabeza.
- La mano sigue el punto de carga en coordenadas mundiales. Las deformaciones de agarre, mochila y respiración se aplican antes del movimiento de los huesos. El pelo largo tiene su propio movimiento secundario.
- El probador aísla los modelos en la capa 10 y usa tiempo sin escala. `SwitchActor` cambia la figura, la habilidad y el aspecto del doble. Debe conservar la misma noche, posición, reloj, cámara, mochila y carga.

## Vida de las calles

[Walker](../Trollers%20Town/Assets/Trollers/Runtime/Walker.cs) y [WalkerSkin](../Trollers%20Town/Assets/Trollers/Runtime/WalkerSkin.cs) construyen cuerpos articulados, caras, peinados y ropa mediante secciones de malla y una paleta local. Los identificadores de estilo son independientes de `Cabinet`. Cada peatón usa un solo `SkinnedMeshRenderer`. Los tres estilos de rival separan tronco, cabeza y extremidades para el modo opcional. Si se usa `Detach`, el propietario del encuentro debe retirar también las ramas separadas.

`Friday.StartRun` crea el vecindario bajo la raíz de la partida. `Pedestrians.Tick` selecciona tramos cercanos de `AtlasRoads`, el callejero de `BakedTown` y cruces de las plazas. Antes de avanzar comprueba suelo, pendiente y obstáculos. Los peatones ajustan el rumbo, se miran, ceden espacio, hacen pausas y reaccionan a `Friday.Noise` mediante `Alert`. No tienen colisionadores propios. En espacios estrechos pueden solaparse o dar media vuelta.

El límite es de 12 peatones en escritorio y 7 al compilar con `UNITY_WEBGL`. Las figuras se reutilizan y las poses lejanas se actualizan con menor frecuencia. Es una simulación local. Al volver a un barrio puede cambiar la población. El límite web es una decisión de presupuesto y queda por medir el rendimiento en cada navegador de destino.

## Malla corporal y flexión

En `FigureRig`, el torso usa 31 anillos de 40 lados, el cuello 32 lados y cada palma 12. Las puntadas de los tirantes son superficies de dos triángulos. La palma y el antebrazo comparten la misma transición de pesos en la muñeca. Si cambian las longitudes de `Figure`, revisa también los centros de mezcla en reposo de rodilla (0,495 m), codo (1,098 m) y muñeca (0,831 m).

En Unity 6000.7.1f1 para Windows, al recorrer los 18 índices con `new Figure(parent, i)`, la suma de las mallas corporales pasó de 224.114 a 157.550 vértices y de 365.754 a 241.194 triángulos respecto a d27fd03. Lee `vertexCount` y `GetIndexCount(0) / 3` del `sharedMesh` del renderizador de la raíz. El recuento incluye la mochila y excluye la cabeza, el pelo y los accesorios de otros renderizadores.

A19 comprueba por cuerpo un máximo de 9.600 vértices y 15.000 triángulos, una submalla y hasta dos pesos normalizados por vértice. Al comparar siluetas, revisa también las muñecas con carga y la cara interna de las rodillas al sentarse.

## Cómo revisar la marcha

En el probador, **Caminar** muestra una marcha a 1,5 m/s. En partida, sin Shift, el personaje recorre 4,1 m/s y trota. Para comparar cambios de animación conserva la velocidad en ambas tomas. Observa de perfil si la pierna se estira al pasar el peso sobre el pie, si el talón de atrás se levanta antes de despegar y si la pelvis vuelve a bajar al recibir el siguiente paso.

La revisión se apoya en la [comparación de locomoción procedural con captura de movimiento](https://locomotion.pablopx.com/docs/naturalness.html) para separar la postura por fases y en el [análisis de Little Polygon](https://blog.littlepolygon.com/posts/loco2/) para el recorrido del pie al aterrizar. No se han importado clips ni datos de captura.

## Cambios y validación

- **Nuevo personaje.** Añade su índice al final. Los recibos y `tt_actor` guardan números. Actualiza `Count`, las tablas de `Cabinet`, habilidades, mapas de origen, encuadres, límites del selector, vestuario y peinado. Comprueba el tamaño real de los tres arrays serializados de `FaceBank`. Revisa los límites fijos de 18 en generadores, caché de pelo y pruebas.
- **Nueva variante de calle.** Amplía los estilos y paletas de `WalkerSkin.Pattern` y la selección de `Pedestrians`. Conserva su generador aleatorio independiente. Para ajustar el tránsito, registra los tramos bloqueados y comprueba los colisionadores antes de añadir desvíos.
- **Prueba automática.** Desde el menú de inicio en Play ejecuta [A19](../Trollers%20Town/Assets/Trollers/Editor/CastCheck.cs) según [Pruebas](PRUEBAS.md). Verifica los 18 cambios con carga, sus dobles y 108 poses. Este ensayo comprueba estructura y continuidad. El parecido, los deslizamientos y la circulación requieren inspección visual.
- **Prueba en calle.** En partida y paseo, observa `Vecindario` en la jerarquía. Comprueba cambios de dirección, cruces, pendientes, frenadas, avisos por ruido y regreso al menú. Repite con carga y al cambiar de cámara. En el Profiler compara tiempo de CPU, asignaciones y cantidad de mallas tras varias entradas y salidas.
- **Mejoras futuras.** Prioriza vistas laterales autorizadas para resolver oclusiones, utiliza secuencias de giro para detectar solapes de cuello y pelo y mide el desplazamiento del pie durante el apoyo. Para ampliar el vecindario, prueba primero rutas bloqueadas y tiempos de fotograma con la densidad actual.
