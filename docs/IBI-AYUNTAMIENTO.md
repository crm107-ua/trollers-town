# Ayuntamiento de Ibi · Carrer de les Eres 48

## Auditoría previa

La [sede actual](https://www.ibi.es/te-interesa/contacto/) se sitúa frente a la desembocadura de Joaquín Vilanova. El [antiguo ayuntamiento](https://sendasyleyendas.com/2022/11/que-ver-en-ibi-alicante/) está en la plaza de les Corts y alberga el Archivo Municipal. La [ficha catastral de Joaquín Vilanova 1](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1383501YH1718S) corresponde a la vivienda de enfrente.

| Fuente | Observación empleada |
|---|---|
| [Catastro, 1483201YH1718S](https://ovc.catastro.meh.es/OVCServWeb/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1483201YH1718S) | Composición frontal, basamento de mampostería con dos rejas, escalera central, tres planos de balconada, dos tramos de ventanas arriba y ático dividido. |
| [Catastro, Les Eres 50](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1483801YH1718S) | Callejón peatonal contiguo al este, pavimento rojizo y paso de peatones. |
| [Vista oblicua publicada por Alicante Plaza](https://d31u1w5651ly23.cloudfront.net/articulos/articulos-149185.jpg) y [vista frontal](https://d31u1w5651ly23.cloudfront.net/articulos/articulos-165099.jpg) | Se prioriza la configuración de estas fotos, con luminarias cónicas, jardineras de piedra vacías, focos empotrados en madera, acceso de vidrio, dos placas de ascensor y galería lateral acristalada. La foto catastral previa todavía muestra faroles dobles y setos. |
| [Símbolos municipales](https://www.ibi.es/ayuntamiento/simbolos-institucionales/) | El rótulo «AJUNTAMENT» y el escudo de tono oscuro se representan por separado en el atlas. Las fotografías sirven de referencia y no forman parte del material gráfico del juego. |

## Planta y ejecución

Los [edificios del Catastro](https://www.catastro.hacienda.gob.es/INSPIRE/Buildings/03/03079-IBI/A.ES.SDGC.BU.03079.zip) y las [direcciones](https://www.catastro.hacienda.gob.es/INSPIRE/Addresses/03/03079-IBI/A.ES.SDGC.AD.03079.zip) permiten cotejar la huella y el portal. El acceso catastral se sitúa en X 282,39 y Z −133,01. El sólido simplificado 4173 de [IbiCartografia.bytes](../Trollers%20Town/Assets/Trollers/Editor/IbiCartografia.bytes) es la referencia de juego, en metros locales. Su cubierta está en Y 25,462.

| Paño | Inicio X/Z | Final X/Z | Longitud |
|---|---|---|---|
| 0 oeste | 269,35 / −112,78 | 276,12 / −133,79 | 22,07 m |
| 1 Les Eres | 276,12 / −133,79 | 290,69 / −130,04 | 15,04 m |
| 2 este | 290,69 / −130,04 | 283,46 / −107,51 | 23,66 m |
| 3 sur | 283,46 / −107,51 | 269,35 / −112,78 | 15,06 m |

[AyuntamientoIbi.cs](../Trollers%20Town/Assets/Trollers/Runtime/AyuntamientoIbi.cs) identifica los cuatro pares ordenados de vértices con tolerancia de dos centímetros. La entrada ocupa el segundo paño. Se retira su pared visual para dar profundidad al zaguán. La escalinata reparte las huellas a ambos lados de la alineación original del edificio. Se mantiene la colisión del perímetro y el límite de recorrido está en el tramo intermedio. El vestíbulo es una representación exterior. No hay acceso jugable al interior ni cambios a la navegación multijugador.

Las farolas, apliques, luminarias inferiores de la balconada y acristalamientos iluminados utilizan la respuesta de los materiales del juego al cambio día/noche, sin luces de escena adicionales. Las medidas del balcón, las alturas, los nueve peldaños, la posición de las luminarias y las banderas plegadas son una interpretación fotográfica. Falta contraste fotogramétrico de los laterales y la trasera. Se conserva el volumen en esos lados y se evita atribuirles rótulos, huecos o comercios sin verificar.

## Encuadres de revisión en web

- Frontal desde Joaquín Vilanova, X 287,393 y Z −147,410. Giro −14,43° e inclinación −12°. Revisar la lectura del escudo, el ático y el acristalamiento entre los dos cuerpos de piedra.
- Vista oblicua desde Les Eres, X 272,560 y Z −141,934. Giro 47,27° e inclinación −13°. Revisar el vuelo de la balconada y las cotas del primer peldaño y el bordillo.
- Repetir con **U** de noche. Comprobar el encendido de las cuatro luminarias cónicas, los focos del techo de madera y los cristales del piso superior. Recorrer la acera hasta el paso de peatones para detectar elementos repetidos o accesos tapados.
