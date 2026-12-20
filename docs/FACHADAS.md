# Fachadas y pendientes de Ibi

En el juego, la **rasante** es la altura de la calle frente a un edificio. Una puerta que parece correcta en el extremo bajo de una manzana puede quedar enterrada varios metros al otro lado. El juego trata cada puerta, escaparate o ventana de planta baja como un vano independiente y conserva su dintel horizontal.

## Primera reconstrucción por tramos

En el [sector 1](IBI-PLAN.md), la malla de terreno, el colisionador y los detalles usan las mismas cotas de [CotaCasco.cs](../Trollers%20Town/Assets/Trollers/Runtime/CotaCasco.cs). La cuadrícula del IGN tiene un paso de 5 m. La reconstrucción usa triángulos de 4 m y una zona de empalme con el terreno anterior. Los 23 paños identificados en el [inventario de alzados](IBI-FRENTES.md) tienen sus propios portales, ventanas, balcones y materiales. Los 34 paños de [Major y el Trinquet](IBI-MAJOR.md) utilizan el mismo registro. [El hotel](IBI-HOTEL.md) dispone de malla propia. Los escaparates y los letreros usan el [atlas de comercios](IBI-POIS.md). La descripción de la generación anterior sigue aplicándose a los frentes que aún no tienen ficha individual.

La geometría conserva +X hacia el este y +Z hacia el sur. [OrientacionIbi.cs](../Trollers%20Town/Assets/Trollers/Runtime/OrientacionIbi.cs) corrige la presentación de la calle antes del posprocesado, sin mover las colisiones ni el recorrido en red. Las inscripciones centradas compensan la inversión en el plano local de la placa. Los indicadores en pantalla, el radar, los controles de giro y la escucha estéreo comparten ese cambio de lado. El mapa del móvil ya coloca el norte arriba y la portada tiene su propio encuadre.

## Qué representa la ciudad

| Elemento | Base y alcance |
|---|---|
| Contornos y patios | Geometría de [Catastro INSPIRE BU de Ibi](https://www.catastro.hacienda.gob.es/INSPIRE/Buildings/03/03079-IBI/A.ES.SDGC.BU.03079.zip) simplificada y recortada para el juego. |
| Alturas | [El conversor](../Trollers%20Town/Tools/Cartografia/buildings/convert.py) elige el número de plantas sobre rasante que cubre mayor superficie de cada edificio. Cuando falta el dato usa una planta. [El generador](../Trollers%20Town/Tools/Cartografia/generate.py) estima los metros con 3,12 m por planta, ajustes por uso y desnivel y excepciones para hitos. Una cubierta plana puede representar cuerpos de altura distinta. |
| Vías y relieve | Ejes y nombres de OpenStreetMap. El relieve proviene de Copernicus GLO-30, suavizado y nivelado en zonas de juego. La pendiente calculada corresponde a la calle jugable. La resolución de origen no permite recuperar cada escalón o bordillo real. |
| Aspecto a pie de calle | Portales, tipologías de comercio, vanos, acabados, bajantes, cables y balcones son decisiones artísticas. En la Palla se combinan tonos crema, ocre y salmón con zócalos de piedra, toldos cortos y forja oscura. [Turismo Ibi](https://turismoibi.net/visitar/plaza-de-la-palla/) describe el entorno comercial y hostelero de la plaza. Los rótulos genéricos no acreditan el establecimiento que ocupa hoy un local. |

Las [fuentes y atribuciones](../CREDITOS.txt) acompañan a la cartografía. Los datos disponibles no fijan los colores exactos, el ancho de cada portal, la posición de cada balcón ni los interiores de cada inmueble. El vidrio simula profundidad mediante el ángulo de visión. Los espacios que se ven detrás del cristal no son habitaciones transitables.

## Cómo se adapta la geometría

1. [GeoIbi](../Trollers%20Town/Assets/Trollers/Runtime/GeoIbi.cs) y [Facade](../Trollers%20Town/Assets/Trollers/Runtime/Facade.cs) producen la malla base. La generación original toma la cota más baja del contorno y resta 18 cm para cerrar huecos. Esa referencia común explica por qué los portales del lado alto podían desaparecer bajo el suelo.
2. Tras enlazar la ciudad, [IbiFacades](../Trollers%20Town/Assets/Trollers/Runtime/IbiFacades.cs) asocia los lotes opacos y luminosos por sector. Usa el terreno de la capa 8. Aplica la misma corrección al prefab existente y a nuevos horneados que mantengan esa estructura.
3. [IbiGrade](../Trollers%20Town/Assets/Trollers/Runtime/IbiGrade.cs) agrupa los triángulos del terreno en celdas de 12 m. Recorta cada triángulo contra el ancho del vano más 18 cm por lado, desde 10 cm detrás del plano de referencia hasta 94 cm hacia la calle. El máximo de los vértices recortados da la cota más alta de la superficie triangular en esa franja. Esto detecta también un resalto entre los extremos.
4. El umbral queda 34 mm sobre ese máximo para evitar solapamientos. Se recolocan juntos el hueco, sus accesorios, la rotulación y el toldo. Las ventanas luminosas se asocian por posición horizontal. Se conserva la cota de cubierta y se redistribuyen los pisos visibles. Si entre la planta baja y el alero falta altura para mantener un piso completo, se ocultan sus elementos en ese vano. Un pequeño remate respalda los portales altos de algunas naves.
5. [FacadeRelief](../Trollers%20Town/Assets/Trollers/Runtime/FacadeRelief.cs) utiliza ya las posiciones corregidas para construir escalones, cerrajería, vierteaguas, toldillos y expositores. El cambio es visual y mantiene los colisionadores del edificio. Los escalones decorativos no crean un acceso físico.

Las mallas originales se conservan. Se corrigen copias hasta 415 m y se liberan al superar 485 m, con un límite de cámara de 395 m para los edificios. Los detalles próximos se agrupan en celdas de 18 m, entran a 48 m y se retiran a 68 m. Para ajustar el alcance, revisa también las distancias de cámara en `Friday`. Si cambia el orden de los vértices, la numeración del atlas o los nombres de lote, adapta el lector y repite la prueba completa.

## Acabados y nitidez

[El shader de fachadas](../Trollers%20Town/Assets/Trollers/Resources/FachadasIbi.shader) combina el color del atlas con fotografías de material, normales, envejecimiento y reflejos. El enlucido se repite a escala de 2 m y la teja a 2,5 m. Una segunda muestra de grano girada atenúa las repeticiones del revoco.

Las muestras CC0 de Poly Haven son [Plastered Wall](https://polyhaven.com/a/plastered_wall) y [Clay Roof Tiles 02](https://polyhaven.com/a/clay_roof_tiles_02). Los originales instalados tienen 2048 × 2048 píxeles. La importación de WebGL limita estos cuatro mapas a 1024 × 1024. Los archivos con sufijo `_n` son normales OpenGL de tres canales importadas como textura convencional con sRGB desactivado. Mantén ese formato porque el shader lee los tres canales directamente.

## Validación reproducible

En Unity, con el proyecto compilado, abre **Trollers → Pruebas → Comprobar todas las rasantes de Ibi**. [FacadeChecks](../Trollers%20Town/Assets/Trollers/Editor/FacadeChecks.cs) también expone `TT.FacadeChecks.Run()`, que devuelve el informe como texto. Lee el prefab guardado y aplica el cálculo en memoria. Puede ejecutarse con la reproducción detenida y no guarda cambios.

| Referencia sobre la malla de esta entrega | Resultado numérico |
|---|---|
| Cobertura | 18.572 fachadas, 53.384 vanos clasificados, 14.431 ventanas luminosas asociadas. |
| Vanos con superficie de calle | 53.256. Los 128 restantes pertenecen al decorado más allá del límite del terreno. Se mantienen sobre su base y se indican aparte. |
| Portales, garajes y escaparates parcialmente hundidos | 9.236, 8.943 y 814 antes de corregir. Cero de cada tipo después, donde hay terreno. |
| Altura libre mínima de los toldos comerciales | 2,304 m en 643 toldos de la malla base y 2,197 m en 821 representaciones de detalle. Ambas capas se superponen en algunos locales. |

Para reproducir dos casos extremos, localiza las coordenadas del informe en la escena. En el portal de X 210,05 y Z −294,47, el umbral pasa de Y 11,155 a 23,918 m sobre una calle a 23,884 m. En el escaparate de X 262,09 y Z −343,53, pasa de Y 26,485 a 34,709 m sobre una calle a 34,675 m.

El resultado **APTO** comprueba la cobertura de los vanos reconocidos, la asociación de ventanas luminosas, los huecos interiores de terreno y las holguras calculadas. La prueba mide geometría y dimensiones de los toldos comerciales. Para revisar transparencias aparentes, iluminación, solapes, pasos peatonales y cambios de nivel de detalle, completa el ensayo en Play y pasa las [pruebas de calles](PRUEBAS.md).

## Afinar una calle a mano

1. Elige un tramo entre dos cruces y registra qué lado de la calle se está mirando. Trabaja con observaciones propias o referencias autorizadas. Anota fecha, orientación, número de plantas visibles, orden de portales, persianas y escaparates, proporciones y colores. Distingue dimensiones medidas de estimaciones visuales.
2. Localiza los extremos en el [callejero](../Callejero-Ibi.geojson). La Palla es el origen. En metros, `x = (longitud + 0.57597) × 87080` y `z = (38.62545 − latitud) × 111010`. El este aumenta X y el sur aumenta Z. Comprueba en Unity la normal del muro para evitar que un cambio se aplique a la acera opuesta.
3. Para un acabado concreto, restringe la selección por punto medio y orientación dentro de `IbiGrade.Front`. Conserva la fila de revocos del atlas. Para una variante de local, sigue el ejemplo de `IbiGrade.SquareShop` y `FacadeRelief.Display`. Usa un margen pequeño y verifica que solo coincide el vano buscado. Vincula cualquier cambio en el vuelo del toldo con su anchura de muestreo y la comprobación de altura.
4. Si faltan huecos o la planta del edificio está mal, corrige el generador correspondiente. La [guía de cartografía](../Trollers%20Town/Tools/LEEME.md) explica cómo preparar un horneado separado. Ajusta la ruta de `FacadeChecks` si la copia utiliza otro nombre de prefab.
5. Repite el informe y compara la misma vista a plena luz y de noche. Camina hacia la fachada en ambos sentidos, mira el umbral desde la esquina más alta y aléjate hasta que desaparezca el detalle cercano. Conserva las coordenadas, las capturas propias y las diferencias todavía visibles junto al resultado de la prueba.
