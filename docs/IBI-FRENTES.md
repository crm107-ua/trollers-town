# Sector 1 de Ibi · Frentes y aceras

En **Paseo libre**, pulsa **J** sucesivamente para comprobar iglesia, eje de la plaza, Casal Fester, les Corts y Major. **K** devuelve el índice al inicio desde el mirador. Sigue el [sentido de los tramos](IBI-PLAN.md). El modelo usa el norte en −Z. La vista del jugador y el radar corrigen la orientación lateral de la cámara de Unity. Los lados indicados aquí son los geográficos en sentido de avance.

## Datos y criterio de reconstrucción

- Usamos la planta simplificada de [Edificios](https://www.catastro.hacienda.gob.es/INSPIRE/Buildings/03/03079-IBI/A.ES.SDGC.BU.03079.zip) y contrastamos los portales con [Direcciones](https://www.catastro.hacienda.gob.es/INSPIRE/Addresses/03/03079-IBI/A.ES.SDGC.AD.03079.zip) del Catastro de Ibi, ediciones del 21 de agosto de 2026. Estos puntos no equivalen al centro de cada hoja de puerta. Hay portales desplazados hacia el eje de la calle. Cada clave identifica un paño o retorno del modelo, no una unidad registral.
- Las fotos catastrales consultadas datan de marzo de 2016. Se contrastaron con vistas de calle de junio de 2025 y con [Turismo Ibi](https://turismoibi.net/visitar/plaza-de-la-iglesia/), la [Comisión de Fiestas](https://www.guiacomercialibi.com/contacto/), el [Archivo Municipal](https://www.ibi.es/ciudadania/archivo-municipal/) y el [listado municipal de establecimientos](https://importacion.ibi.es/eniusimg/enius232/files/AHORA%20IBI%20POR%20BLOQUES%20BUENO.pdf#page=4). Los enlaces de Street View pueden pasar a panoramas de otra fecha. La [ficha del templo](IBI-PLAZA.md) explica qué elementos se conservan de antes de las obras.
- No se almacenan panoramas ni fotos de fachada en los archivos del juego. La composición de cada frente se define en [FrentesIbi.json](../Trollers%20Town/Assets/Trollers/Resources/FrentesIbi.json). La [malla en C#](../Trollers%20Town/Assets/Trollers/Runtime/FrentesIbi.cs) usa huecos, arcos y forja originales, con medidas interpretadas. Los textos se componen en Unity. No se han trasladado anuncios de particulares, teléfonos ni placas de vehículos.
- **Ancho** es la distancia local entre extremos de la malla, no una medición de campo. **Altura** es la diferencia estimada entre alero del juego y MDT05 en el centro del frente. **Niveles** cuenta el bajo y las filas modeladas, incluida la cámara bajo cubierta. Los colores son muestras de trabajo en sRGB. Las fotografías permiten distinguir acabados y contar huecos sin acreditar medidas, vigencia de un negocio o colores calibrados. Donde no hay prueba de un comercio se omite el rótulo.

## 1A · Izquierda desde les Eres, lado de Empedrat

[Comprobar el encuadre en Street View](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.627267,-0.575142&heading=162).

| Plano | Ancho | Altura | Niveles | Acabado | Referencia y adaptación |
| --- | ---: | ---: | ---: | --- | --- |
| E9 | 3.44 m | 3.5 m | 1 | `#E0DDD5` | Cerramiento junto a les Eres. La fotografía individual está ausente. El remate y la continuidad posterior son provisionales. |
| [E10](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1283055YH1718S) | 11.18 m | 3.8 m | 1 | `#F2EDE3` | Se usa el cerramiento blanco bajo con persianas metálicas visible en 2025, no el volumen de tres plantas de la foto de 2016. Incluye la alineación de 10A. |
| [E10S](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1283056YH1718S) | 5.08 m | 4.2 m | 1 | `#ECE7E2` | Retorno por Empedrat. Muro sin rótulos ni local inventado. No se fija como comercio la lona temporal de obra. |
| [E11](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183901YH1718S) | 8.22 m | 10.5 m | 3 | `#F2CD7B` | Esquina amarilla en Empedrat. Zócalo pétreo, carpintería de madera, persiana y dos balcones por planta. |
| [E11S](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183901YH1718S) | 9.91 m | 10.9 m | 3 | `#F2CD7B` | Retorno escalonado con tres ejes y señal de entrada prohibida. |
| [E12](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183902YH1718N) | 15.05 m | 10.1 m | 3 | `#DAC5A9` | Piedra crema, tres huecos de calle, contraventanas, tres balcones con molduras y respiraderos altos. |
| [E13](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183903YH1718S) | 21.46 m | 10.5 m | 4 | `#D6BEA0` | Frente conjunto con zócalo de mampostería, cancelas, dos pares de balcones y el paño claro de acceso con óculo. No se atribuye el uso de todo el frente a una sola finca. |

## 1A · Derecha desde les Eres, rumbo a Sant Antoni

[Comprobar el encuadre en Street View](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.627347,-0.575391&heading=352).

| Plano | Ancho | Altura | Niveles | Acabado | Referencia y adaptación |
| --- | ---: | ---: | ---: | --- | --- |
| [E6](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1184606YH1718S) | 4.73 m | 12.8 m | 4 | `#E9C07E` | Medianera de esquina, ocre, garaje, balcón corrido, otro individual y cámara. |
| [E6S](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1184606YH1718S) | 15.73 m | 12.1 m | 4 | `#DEBA7F` | Retorno hacia Sant Francesc. Forja, rejas y tendido. Distribución parcialmente visible. |
| [E5](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1184605YH1718S) | 6.99 m | 12.8 m | 4 | `#BD6346` | Ladrillo visto rojo, piedra en la base, portón y puerta de madera. Una barandilla corrida y cuatro balcones en dos alturas. |
| [E4](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1184604YH1718S) | 8.61 m | 12.7 m | 4 | `#F1EEE0` | Enlucido claro, dos cancelas y garaje de tablones verticales. Cuatro balcones de forja, jardineras y ventanas bajo cubierta. |
| [E3](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1184603YH1718S) | 3.63 m | 12.6 m | 4 | `#E6C588` | Paño estrecho de ocre sobre almagra. Dos cancelas oscuras, dos balcones, cámara superior. Prohibido parar y estacionar. |
| [E2](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1184602YH1718S) | 10.75 m | 9.7 m | 3 | `#C9AD86` | Casa del Casal Fester en piedra y estuco tostado. Rejas, puerta de cuarterones, balcón sobre ménsulas, galería de nueve arcos y dos apliques. Placa CASAL FESTER. |
| [E2S](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1184602YH1718S) | 18.92 m | 8.6 m | 3 | `#D9CCAD` | Lateral de Sant Antoni. Cuatro ejes de huecos y rejas con zócalo escalonado visualmente en la cuesta. |

## 1B · Izquierda hacia Major

[Comprobar el encuadre en Street View](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.627315,-0.575809&heading=90).

| Plano | Ancho | Altura | Niveles | Acabado | Referencia y adaptación |
| --- | ---: | ---: | ---: | --- | --- |
| [C1S](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183904YH1718S) | 4.79 m | 14.0 m | 3 | `#DFCBAC` | Retorno corto del inmueble de la esquina. La disposición de sus huecos es una interpretación. |
| [C1](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183904YH1718S) | 15.26 m | 14.3 m | 3 | `#DFCBAC` | Tres arcos acristalados, interior expositivo sugerido, balconada corrida y ventanas superiores. El archivo municipal figura en el número 1. |

## 1B · Derecha por la plaza de les Corts

[Comprobar el encuadre en Street View](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.627405,-0.575729&heading=0).

| Plano | Ancho | Altura | Niveles | Acabado | Referencia y adaptación |
| --- | ---: | ---: | ---: | --- | --- |
| [C5](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1184901YH1718S) | 13.73 m | 10.6 m | 3 | `#E4D6BF` | Fachada histórica con galería de nueve arcos, ménsulas, pilastras, balcón continuo y rejería. Rótulo de fondo amarillo con LOS ARGE sobre la entrada y tres persianas alicantinas desplegadas hacia la baranda. Se reproduce la referencia visible de junio de 2025, no se afirma que siga abierto. |
| [C4](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1184115YH1718S) | 5.60 m | 11.3 m | 3 | `#E1C5A3` | Esquina hacia Santa Teresa, base de tonos rojizos y mirador. |
| [C3](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1184023YH1718S) | 11.16 m | 11.9 m | 3 | `#DFAB76` | Tonos albaricoque y teja, dos registros de miradores con persianas y rejas en el bajo. |

## 1C · Izquierda al bajar por Major

[Comprobar el encuadre en Street View](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.627198,-0.575823&heading=183).

| Plano | Ancho | Altura | Niveles | Acabado | Referencia y adaptación |
| --- | ---: | ---: | ---: | --- | --- |
| [M1](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183401YH1718S) | 9.87 m | 15.1 m | 4 | `#E4CD9E` | Finca de esquina con pilastras ocres, bajo de persianas metálicas y ventanas alineadas. |

## 1C · Derecha al bajar por Major

[Comprobar el encuadre en Street View](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.627198,-0.575823&heading=210).

| Plano | Ancho | Altura | Niveles | Acabado | Referencia y adaptación |
| --- | ---: | ---: | ---: | --- | --- |
| [M2](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1184022YH1718S) | 7.80 m | 11.8 m | 3 | `#D2C0A2` | Embocadura de Major, tono piedra, persianas de metal y balcones de forja. A.O.C.D-IBI en azul sobre panel claro y cierre gris con rejilla. La inscripción sigue sin actividad confirmada. |
| [M4](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1184021YH1718S) | 5.94 m | 12.3 m | 4 | `#D2B895` | Enlucido envejecido, base oscura, carpintería de madera, balcones y huecos superiores. |
| [M6](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1184020YH1718S) | 7.12 m | 15.5 m | 4 | `#BC5D52` | Estuco salmón y aplacado claro en todo el bajo según la toma de 2025, posterior a la foto de Catastro. Dos vanos y banderola de RNB con corchetes oscuros y letras rojas. |

## Control de locales en 1A–1C

Las [fichas comerciales](IBI-POIS.md) distinguen la identificación de una fachada de la actividad presente. Las placas del Casal y de Los Arge se han redibujado en el atlas. Las tres arcadas de C1 tienen vidrio, molduras, mesas y caballete. La exposición interior es una interpretación. M2 conserva sus siglas sin asignación comercial y M6 incorpora la banderola de seguros. Los demás accesos conservan su estructura documentada mientras se investiga el uso. Una cancela cerrada no demuestra que haya una tienda. Los paños E9, E10, la trasera de E13 y los solares de Major necesitan referencias nuevas.

## Empalmes y límites de la evidencia

En la cabecera de 1A están el templo del número 8 y el acceso al ámbito norte del 7. El giro hacia 1B se reconoce por el lateral del Casal Fester y el quiebro del cerramiento de la plaza. No se han inventado edificios para los huecos sin edificar junto al aparcamiento y la Mitja Volta en 1C. Revisar expresamente los números 3 y 8 de Major, los retornos cortos y los usos actuales del 9 y 10. Las placas de esquina sustituyen cuatro postes de orientación genéricos. La posición de esas placas se ha interpretado a partir del cruce. Siguen pendientes los anchos y rebajes de acera, las señales completas, las cotas de los umbrales y la medición del estado final de las obras.

Los tres tramos constan en revisión. Al avanzar, conserva los extremos medidos en coordenadas del juego y define los huecos por fracción de fachada. Comprueba los dos lotes del modelo, opaco y luminoso, antes de excluir el detalle anterior. Valida con el inventario y los [ensayos de rasante](PRUEBAS.md). Los hitos del viernes y las colisiones de las parcelas siguen siendo los originales.
