# Radar de Ibi

El minimapa muestra la calle desde arriba y gira con el personaje. La flecha turquesa indica tu posición. El extremo rojo de la brújula apunta al norte y la cifra de la esquina superior derecha indica el rumbo en grados. La barra inferior del plano mide 10 m en horizontal. La cámara está inclinada, así que las distancias verticales de la imagen se ven algo acortadas.

La cámara de calle corrige la orientación de la cuadrícula que emplea +Z hacia el sur. La miniatura invierte su coordenada horizontal de textura y proyecta las marcas con el mismo eje. La flecha norte y el rumbo se comprueban en el primer punto de Paseo libre, mirando al templo. Con la tecla de giro a la derecha el rumbo pasa de 106° hacia el sureste.

El perímetro jugable se dibuja en dorado. El aviso numérico se activa al estar a menos de 48 m. Para verlo en el navegador pulsa **K** en Paseo libre. Si cambias el polígono, revisa [Termino.cs](../Trollers%20Town/Assets/Trollers/Runtime/Termino.cs) y [termino.go](../server/termino.go) en el mismo cambio.

## Cómo orientarse

Camina con **WASD** y gira con el **ratón**. Pulsa **V** para cambiar de cámara sin alterar el rumbo del plano. Fuera del combate, **Tab** abre el móvil para consultar el itinerario completo. Consulta los [controles del juego](../LEEME.md) para el resto de acciones.

| Símbolo | Significado | Tipo en el código |
|---|---|---|
| Rombo dorado | Objetivo. Si queda fuera del plano, el rombo y una punta señalan su dirección desde el borde. | 3 |
| Pistola sobre fondo crema | Arma | 0 |
| Cartuchos sobre fondo verde | Munición | 1 |
| Triángulo rojo invertido | Rival o infectado | 2 |
| Silueta sobre fondo azul | Compañero de equipo en Zombis | 4 |
| Cruz blanca en un círculo turquesa | Botiquín de reanimación en Zombis | 5 |
| Rombo naranja con exclamación | Compañero caído en Zombis | 6 |

En **Zombis** se reservan primero las marcas de los compañeros. El marcador de la esquina superior izquierda permite relacionar apodo, rescates y puntos. Los nombres de los compañeros se mantienen sobre el personaje. En competición la línea de visión decide si se muestra al rival.

En **Zombis** busca la cruz blanca, recoge un botiquín y acércate al rombo naranja para ayudar a un compañero caído. El radar mantiene el botiquín y el caído más cercanos en el borde cuando quedan fuera del plano. Al acercarte mucho, una línea une cada símbolo con su posición para que puedas ver la flecha del jugador.

La franja inferior indica la distancia al elemento más próximo de cada categoría activa. Admite cinco distancias. Si hay seis categorías de combate, la distancia al compañero caído sustituye a la del compañero en pie. Ambos siguen teniendo símbolo en el mapa. Cuando el objetivo coincide con el destino del móvil, se dibuja una línea turquesa por las calles y la distancia sigue el itinerario peatonal. En los demás casos se mide en línea recta sobre el plano, incluso si hay un edificio en medio. El radar puede omitir símbolos secundarios que taparían a otros. La ausencia de un marcador no garantiza que el camino esté despejado.

## Cómo se construye

[RadarIbi.cs](../Trollers%20Town/Assets/Trollers/Runtime/RadarIbi.cs) extrae calles, aceras, pasos de peatones, plazas, agua, parques, paredes y cubiertas de las mallas del prefab. Añade árboles y fuentes simplificados. La iglesia y el estanque del Derramador tienen modelos propios porque también se construyen por separado en la ciudad. [RadarIbi.shader](../Trollers%20Town/Assets/Trollers/Resources/RadarIbi.shader) usa el hormigón y la teja del proyecto. Su iluminación independiente conserva el contraste de noche.

El radar reúne la geometría cercana en una sola malla de la capa 29. Reconstruye el recorte después de recorrer 24 m. La cámara ortográfica apunta 11 m por delante del jugador, con 67° de inclinación y las alturas reducidas al 54 % para que los tejados dejen ver las calles. La escena principal conserva su cámara.

| Configuración | Textura de cámara | Intervalo normal con movimiento |
|---|---|---|
| Editor y escritorio | 648 × 486 | 77 ms |
| Reproductor WebGL | 432 × 324 | 106 ms |

Son ajustes de refresco del plano, independientes de los fotogramas por segundo del juego. En reposo se reutiliza la última textura y los marcadores pueden seguir moviéndose. Un salto de posición grande fuerza el refresco.

## Integración y cambios

1. Crea una instancia con `new RadarIbi(this)` en [Friday](../Trollers%20Town/Assets/Trollers/Runtime/Friday.cs), después de `town.Attach(city)` y antes de `IbiFacades.Install(city, cam)`. El radar necesita las mallas fuente legibles antes de que las [fachadas](FACHADAS.md) instalen copias de GPU.
2. En cada actualización jugable llama a `ClearMarkers()`, añade las posiciones vigentes con `Mark(posicion, tipo)` y termina con `Tick(dt)`. Usa coordenadas mundiales de Unity. El tipo 3 debe coincidir con el final de la ruta de [Footpaths](../Trollers%20Town/Assets/Trollers/Runtime/Footpaths.cs) a menos de 2,5 m para activar el trazado.
3. Llama a `Draw(x, y)` con la matriz de interfaz de 1280 × 720 ya aplicada. Reserva 220 × 190 unidades desde la esquina superior izquierda indicada. Al destruir el controlador, llama a `Dispose()` para liberar cámara, malla, material, texturas y suscripción de renderizado.
4. Los índices del radar son independientes del protocolo del servidor. `Kind=6` en la lista de objetos del servidor se dibuja con `Mark(posicion, 5)`. Para un compañero caído usa `Mark(posicion, 6)` y vuelve a 4 en cuanto recupere salud.
5. Si añades una categoría, actualiza los identificadores, `Types`, la tabla de color, la prioridad de dibujo y la forma en `Symbol`. Comprueba que se distingue también sin color.

## Verificación en Play

- En la Palla, gira una vuelta completa y compara el norte y la salida hacia la siguiente calle con el móvil. Sigue un giro, retrocede y alterna cámaras. Comprueba que la línea termina en el objetivo o continúa hacia el borde.
- Recorre más de 24 m y observa la transición entre recortes. En el editor, **Alt + F1** a **Alt + F6** permiten visitar los seis destinos. Revisa la cúpula y las torres en la iglesia y la lámina de agua en el parque.
- En combate, acércate a un arma o una caja de munición. Comprueba que cambia la distancia y desaparece el marcador al recogerla. Verifica los rivales y, cuando estén disponibles, los compañeros.
- En Zombis, comprueba los seis tipos de combate a la vez con un compañero en pie y otro caído. Verifica las cinco distancias sin solaparse, gira al alejarte de un botiquín y vuelve a acercarte. Recógelo y comprueba el cambio de rombo naranja a silueta azul al reanimar al compañero.
- En el depurador de fotogramas, busca **Ibi · Cámara del plano** durante un giro y comprueba que solo dibuja la miniatura. En reposo debe dejar de actualizarse. Tras volver a entrar en una partida verifica que no se acumulen cámaras.
- Repite la prueba en la [compilación web local](WEB.md). Comprueba los márgenes de la interfaz, el texto de las distancias y la lectura de los símbolos con el navegador a distintos tamaños.
