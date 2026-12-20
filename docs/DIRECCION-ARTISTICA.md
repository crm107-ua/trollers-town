# Dirección artística · Ibi a pie de calle

**Objetivo**. Que alguien de Ibi pueda reconocer su calle al entrar por una esquina, encontrar su portal y distinguir a los miembros del grupo por la cara, la silueta y la forma de caminar. El acabado buscado es fotorrealista tanto de cerca como en movimiento. La versión 0.11 sigue siendo una interpretación 3D. Las alturas de pisos, los accesorios de las fachadas y los perfiles faciales requieren más referencias.

El [plan por tramos](IBI-PLAN.md) determina cómo pasar del modelo anterior a una reconstrucción comprobable. Para cada fachada distingue las medidas topográficas, la planta catastral y la interpretación de la vista de calle. Registra el año de la referencia. Conserva el hueco observado si falta el nombre de un comercio y deja constancia de la duda en su ficha. Retira los rótulos por categoría al revisar un frente. El primer control visual es la [plaza de la Iglesia](IBI-PLAZA.md).

![La Palla desde la entrada sur, en Play](imagenes/Plaza2.png)

## Plaza de la Iglesia y montañas en 0.11

- En **Paseo libre**, pulsa **J**. La fachada se ve desde el oeste de la plaza. [PlazaIglesia.cs](../Trollers%20Town/Assets/Trollers/Runtime/PlazaIglesia.cs) adapta el bloque del templo del prefab. Busca las columnas y el friso, el reloj, las dos torres y sus arcos abiertos. La cúpula se aprecia mejor desde el lateral. Se conservan las colisiones del edificio base. Se consultaron [fotografías locales](https://www.tuscasasrurales.com/que-ver-en-ibi-315.htm), [la restauración del templo](https://www.plazatio.com/es/proyecto/restauracion-iglesia-de-la-transfiguracion-del-senor) y [una propuesta urbanística para la plaza](https://www.blesarqestudio.com/es/proyectos/urbanismo/plaza-de-la-iglesia-ibi). Esta última representa un proyecto.
- Pulsa **K**. La vista del norte usa [Sierra.cs](../Trollers%20Town/Assets/Trollers/Runtime/Sierra.cs) y el sombreado de [la sierra](../Trollers%20Town/Assets/Trollers/Resources/Sierra.shader). El modelo de elevaciones Copernicus cubre 36 × 36 km. La separación entre muestras aumenta de 50 a 100 y 300 m. Una segunda malla de 6.171 edificios por sectores de 360 m conserva las cubiertas y el perfil urbano más allá de la distancia de detalle. La proyección comprime la distancia lejana para conservar el contorno sin recortar cumbres con el plano de cámara. El perímetro jugable es menor que el relieve visible.
- El Catastro aporta 12.055 partes de edificios. Sobre la primera lectura de la planta predominante se recuperan 902 volúmenes superiores. Las plantas y la forma de esos salientes se apoyan en datos. Las 1.649 ventanas adicionales, los materiales y las alturas en metros se estiman. En web la distancia de dibujo de la capa principal sube de 170 a 285 m y el suelo de 420 a 560 m.
- [AmbienteUrbano.cs](../Trollers%20Town/Assets/Trollers/Runtime/AmbienteUrbano.cs) distribuye aparcabicis, buzones, jardineras, bolardos y otros elementos sobre aceras despejadas. Son decorativos. [Parajes.cs](../Trollers%20Town/Assets/Trollers/Runtime/Parajes.cs) agrupa vegetación en celdas de 80 m. El archivo incluye 60.054 ubicaciones recreadas según usos del suelo y alineaciones de OpenStreetMap. Las posiciones de cada árbol y objeto son aproximadas.

## Revisión de los cinco modos en 0.10

Estas imágenes de Unity en Play se tomaron con la cámara a 1920 × 1080 en Mac, sin superponer los controles ni el radar. Son capturas de la partida. Los demás jugadores pueden estar fuera de cuadro. La exposición, los materiales y las sombras de contacto se comparten entre los modos. En el [encuadre anterior](imagenes/Plaza2Antes.png) y el [revisado](imagenes/Plaza2.png) se pueden comparar las juntas del suelo, las zonas de sombra y la fachada derecha con la misma cámara.

| Modo | Plano | Detalle a revisar |
|---|---|---|
| El viernes | [Farolas](imagenes/Farolas.png) | Luz rasante sobre el revoco, noche y legibilidad de la calle. |
| Paseo libre | [La Palla](imagenes/Plaza2.png) y [aguacero](imagenes/Lluvia.png) | Las juntas se filtran antes de desplazar las filas y el relieve responde a la humedad. |
| Combate en la plaza | [Encuentro](imagenes/Encuentro.png) y [primera persona](ARMAS.md) | Siluetas de los tres rivales y encuadre del arma. |
| Todos contra todos | [Competitiva](imagenes/Competitiva.png) | Cajas, visibilidad de las salidas y cámara de seguimiento. |
| Zombis | [Ronda en equipo](imagenes/Zombis.png) y [primer plano](imagenes/Infectados.png) | Movimiento de las amenazas, materiales de piel y tejido e identificación a distancia. |

## Personaje e impactos

En [El Limón](imagenes/ElLimon.png) la brasa sigue el extremo del puro mientras el humo asciende. En [el ensayo de impactos](imagenes/Impactos.png) se ven las marcas de las cinco armas sobre madera. Al repetir el ensayo, comprueba también el retorno de la mira al soltar el disparador y la dispersión del humo.

## La Palla en 0.10

Compara [el encuadre anterior](imagenes/Plaza2Antes.png) y [el actualizado](imagenes/Plaza2.png). La cámara está en (−3,20, 1,65, −7,20), mira a (2,50, 3,80, −26) con 53° verticales. La referencia de [Información, abril de 2023](https://www.informacion.es/alcoy/2023/04/27/chequeo-simbolo-vegetal-ibi-86581826.html) permite leer el tronco dividido, el banco circular, la [cubierta del quiosco](imagenes/Quiosc.png) y el mobiliario de terraza. Se modelaron en [PlacaIbi.cs](../Trollers%20Town/Assets/Trollers/Runtime/PlacaIbi.cs) y [Terrazas.cs](../Trollers%20Town/Assets/Trollers/Runtime/Terrazas.cs). Su situación y dimensiones son aproximadas. El rótulo interpreta la imagen de esa fecha.

El resto de las calles combina huellas cartográficas con carpinterías, forja, portales y persianas generadas. Para validar una fachada concreta hacen falta imágenes de esa dirección y una altura medida. Las pruebas de rasante detectan hundimientos, pero no verifican que el balcón o el comercio correspondan a esa dirección.

## Referencias que guían la escena

- La [plaza en Maps](https://www.google.com/maps/search/?api=1&query=Pla%C3%A7a+de+la+Palla+Ibi+Alicante) y la [vista a pie de calle](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6255236,-0.5760743&heading=12&pitch=7) sirven para cotejar escala y distribución. La panorámica revisada en el número 16 lleva fecha de noviembre de 2018. El enlace puede abrir imágenes más recientes. Se compararon losas rectangulares, bancos bajos, alcorques, el asiento alrededor del árbol, un quiosco y la alternancia de revoco, persianas, zócalos y forja. Los modelos son propios. Los comercios actuales y su rotulación quedan por contrastar.
- [Turismo Ibi](https://turismoibi.net/visitar/plaza-de-la-palla/) y la [ficha de la fuente](https://ibi.es/wp-content/uploads/2024/08/CATLG-11.pdf) complementan la lectura de la plaza. Consultar [fachadas](FACHADAS.md) antes de modificar pendientes. El Catastro da superficies y datos de plantas. Faltan alzados medidos de cada frente.
- En [Afterlight](https://afterlight-piscine-des-ormes.openai.chatgpt.site/) se inspeccionaron la escena y el JavaScript público distribuido al navegador. Interesan las siluetas a contraluz, el polvo dentro de los rayos, el relieve según material y la separación de planos por color. En Unity se implementan con recursos propios y URP. No se distribuye código, modelos, texturas ni capturas de esa experiencia.
- En la portada, deja espacio a la izquierda para leer las seis acciones. A la derecha, el personaje conserva mirada, respiración y movimiento de hombros. La cámara deriva suavemente y otros miembros cruzan por detrás. El selector usa las mismas caras. Ver [personajes](PERSONAJES.md) para encuadres, articulaciones y procedencia.

## Planos para comparar cambios

Las imágenes se renderizaron con la cámara del juego en Play. El ensayo aisló la vista 3D sin dibujar el HUD. Usa 1920 × 1080 en escritorio, el perfil de calidad habitual y la semilla 2712. En la tabla, los puntos son coordenadas XYZ de Unity en metros y el ángulo indica el campo de visión vertical.

| Referencia | Posición | Mirar hacia | Ángulo | Qué revisar |
|---|---|---|---|---|
| [Plaza](imagenes/Plaza2.png) | −3.2, 1.65, −7.2 | 2.5, 3.8, −26 | 53° | Árbol, agua, losas, altura de comercios y banco circular. |
| [Cruce](imagenes/Cruce.png) | −10, 1.53, −2 | −16, 2, 18 | 62° | Umbral, herrajes, alfeizar, tela del toldo, zócalo y pendiente. |
| [Aguacero](imagenes/Lluvia.png) | −3.2, 1.65, −7.2 | 2.5, 3.8, −26 | 53° | Charcos, respuesta a las luces, gotas y contraste del peatón. |
| [Cielo despejado](imagenes/CieloIbi.png) | −3.2, 1.65, −7.2 | 2.5, 9, −26 | 65° | Estrellas sobre las cubiertas y transición del azul al ámbar de las farolas. |
| [Retrato](imagenes/RetratoCarlos.png) | Portada | Actor 4 | Variable | Foco en los ojos, reflejo en las gafas, pelo y costuras. |

| Tras la lluvia | Noche despejada |
|---|---|
| ![La fuente y el suelo bajo la lluvia](imagenes/Lluvia.png) | ![Estrellas desde la plaza](imagenes/CieloIbi.png) |

## Criterios de aceptación para los siguientes tramos

1. **Situar antes de decorar.** Registrar calle, esquina, lado, coordenadas, fecha y fuente de cada referencia. Revisar primero la Palla, la iglesia, la Tartana, Reis Catòlics y el Derramador. Distinguir lo contrastado en foto, lo medido y lo inferido. Mantener una lista de discrepancias por tramo. Los elementos genéricos siguen marcados como aproximaciones.
2. **Comparar contra la calle desde ambos extremos.** Contar plantas visibles, ejes de huecos y balcones. Contrastar longitud del frente, cubiertas, zócalo, rótulos, tipo de persiana y altura relativa del portal. En una pendiente repetir la prueba desde la acera opuesta y de noche. Comprobar la alineación de las ventanas iluminadas. Ningún hueco medible debe quedar bajo la superficie local.
3. **Probar el material a tres distancias.** A un metro buscar juntas, fibra, desgaste, profundidad en marcos y rugosidad. A diez metros revisar repetición y cambios bruscos en el detalle. A cincuenta metros comprobar la lectura de la manzana y que las aristas no parpadeen. Repetir con sol rasante y lluvia. Usar albedo sRGB y normales lineales. Evitar sombras pintadas que contradigan la posición solar.
4. **Revisar el reparto en movimiento.** Comparar de frente, a tres cuartos y de perfil con fotos autorizadas. Probar marcha, frenado, giros, carrera, escalones, manos con carga y cambio de personaje. Registrar qué zonas carecen de referencia. Los 18 modelos comparten el esqueleto y conservan rasgos estilizados. Quedan por afinar pelo, tejidos, ojos, manos, expresiones y diferencias individuales de marcha.
5. **Medir antes de publicar.** Conservar imágenes del antes y el después, plataforma, resolución, tiempos de cuadro, peso de descarga y ruta. Repetir el giro completo en la plaza y una calle larga en [navegador](WEB.md). El objetivo es 60 fps en escritorio y al menos 30 fps sostenidos en el perfil web de referencia. Son metas pendientes de medición en varios equipos.

## Dónde intervenir

La corrección de cotas vive en `IbiGrade` e `IbiFacades`. El detalle próximo lo construye `FacadeRelief`. El conjunto de la plaza y la vegetación se reparten entre `PlacaIbi` y `Breeze`. `Fotografia` gestiona exposición, ACES, antialiasing y profundidad de campo. `TiempoIbi` controla luz, viento, lluvia y humedad. Los shaders y texturas están en [Resources](../Trollers%20Town/Assets/Trollers/Resources). Los materiales externos con atribución están en [créditos](../CREDITOS.txt).
