# Avinguda de Joaquín Vilanova · Del Ayuntamiento al extremo norte

El recorrido del eje 309 enlaza 15 tramos del [plan de Ibi](IBI-PLAN.md). El origen junto a les Eres está en **38.62672826, −0.57272965**. El final en el extremo industrial está en **38.63188311, −0.57122080**. Los impares quedan al oeste, a la izquierda según se sube. El **Ayuntamiento** corresponde al edificio 4173 de les Eres, 48. El número 1 de la avenida es una vivienda distinta.

## Volúmenes en revisión

En junio de 2025, las vistas de [Vilanova 9 y 11](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6274292,-0.5723951&heading=291&pitch=13) muestran dos terrazas que dejan libre el eje del portal y una fachada blanca con celosía. [Entre el 17 y el 21](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6279777,-0.5721134&heading=292&pitch=13) los paños centrales avanzan entre las terrazas y [el 23](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6281159,-0.5719993&heading=296&pitch=19) cambia a terrazas corridas. Se han ajustado también el vuelo del 2 y los dos balcones con terraza superior del 10.

Los ocho alzados suman 92,0 m. [El generador compartido](IBI-FRENTES-AVENIDA.md) conserva el cuerpo de fondo, incluido el último nivel del 10. Pendientes el fondo real de las terrazas, la curva de la esquina del 23 y las posiciones exactas de los toldos.

## Recorrido y desnivel

Los [perfiles del inventario](ibi_progress.json) proporcionan las cotas del [MDT05 del IGN](https://servicios.idee.es/wcs-inspire/mdt?SERVICE=WCS&VERSION=2.0.1&REQUEST=GetCapabilities). Las pendientes son medias de cada tramo. La columna de juego estima la variación de altura sobre la triangulación de origen de Unity. La aproximación del terreno se separa mucho del perfil geográfico en la parte norte. Allí no debe darse por verificada la pendiente real. La salida de cada fila reutiliza el punto final de la anterior.

| Tramo | Final X, Z | Longitud | Cota inicial → final | Pendiente IGN | Desnivel del juego |
| --- | --- | ---: | ---: | ---: | ---: |
| `6-0309-01` | 292.71, -171.39 | 31.317 m | 754.40 → 756.65 m | +7.19 % | +1.40 m |
| `6-0309-02` | 306.77, -206.60 | 37.913 m | 756.65 → 759.21 m | +6.75 % | +1.95 m |
| `5-0309-03` | 322.86, -244.36 | 41.045 m | 759.21 → 761.87 m | +6.48 % | +2.33 m |
| `5-0309-04` | 338.92, -283.51 | 42.316 m | 761.87 → 764.94 m | +7.24 % | +2.77 m |
| `5-0309-05` | 346.94, -302.52 | 20.633 m | 764.94 → 766.41 m | +7.15 % | +1.51 m |
| `5-0309-06` | 368.44, -349.03 | 51.239 m | 766.41 → 770.05 m | +7.10 % | +3.54 m |
| `5-0309-07` | 389.86, -402.46 | 57.626 m | 770.05 → 774.15 m | +7.11 % | +3.70 m |
| `5-0309-08` | 392.15, -451.91 | 49.545 m | 774.15 → 778.30 m | +8.38 % | +4.28 m |
| `5-0309-09` | 393.32, -501.44 | 49.545 m | 778.30 → 780.96 m | +5.37 % | +2.74 m |
| `5-0309-10` | 395.12, -550.95 | 49.545 m | 780.96 → 783.09 m | +4.28 % | +0.86 m |
| `5-0309-11` | 397.08, -600.46 | 49.545 m | 783.09 → 785.53 m | +4.93 % | -0.34 m |
| `14-0309-12` | 398.30, -617.50 | 17.084 m | 785.53 → 786.19 m | +3.84 % | -0.25 m |
| `14-0309-13` | 398.62, -620.69 | 3.206 m | 786.19 → 786.21 m | +0.85 % | -0.04 m |
| `14-0309-14` | 406.09, -667.41 | 47.318 m | 786.21 → 785.42 m | -1.68 % | -0.46 m |
| `14-0309-15` | 413.56, -714.14 | 47.318 m | 785.42 → 785.00 m | -0.88 % | -0.24 m |

## Inventario visual

Se cruzaron las [direcciones de Ibi](https://www.catastro.hacienda.gob.es/INSPIRE/Addresses/03/03079-IBI/A.ES.SDGC.AD.03079.zip) con las [plantas catastrales](https://www.catastro.hacienda.gob.es/INSPIRE/Buildings/03/03079-IBI/A.ES.SDGC.BU.03079.zip). Cada clave enlaza con la fotografía pública de su parcela. En el repositorio solo quedan los datos de trabajo, sin copiar fotos ni panoramas. Los rótulos y usos visibles en fuentes históricas requieren verificación de vigencia. Los huecos y materiales se han interpretado a partir de las fotos.

La abscisa mide la distancia al origen sobre el eje del juego hasta la proyección del centro de la fachada. Ancho y alto son dimensiones del modelo. La altura es la diferencia entre el centro de la base y el alero horneado. Los paños de chaflán se cuentan por separado. Un punto de dirección por sí solo no fija una puerta.

| Paño | Tramo | Abscisa | Ancho | Alto | Huecos de calle | Referencia y adaptación |
| --- | --- | ---: | ---: | ---: | ---: | --- |
| [JV1](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1383501YH1718S) | 6-0309-01 | 16.3 m | 20.12 m | 10.0 m | 4 | Esquina crema, balcones laterales, rejas, garaje y azotea. |
| [JVE43](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1584001YH1718S) | 6-0309-01 | 19.1 m | 11.68 m | 6.6 m | 3 | Retorno de les Eres 43, cerrajería de hierro y terraza. |
| [JV3](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1484004YH1718S) | 6-0309-02 | 38.6 m | 10.03 m | 6.9 m | 3 | Esquina gris en dos tonos, recercado blanco y pérgola de azotea. |
| [JV2](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1584033YH1718S) | 6-0309-02 | 43.9 m | 7.39 m | 6.6 m | 1 | Ladrillo visto y balcón continuo sobre el ingreso lateral. |
| [JV5](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1484005YH1718S) | 6-0309-02 | 47.9 m | 8.51 m | 6.8 m | 4 | Ocre con pilastras de ladrillo, tres rejas, puerta de madera y galería. |
| [JV4](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1584031YH1718S) | 6-0309-02 | 55.1 m | 15.16 m | 18.3 m | 3 | Fachada clara con paños ciegos entre bandas horizontales de vidrio. |
| [JVRP12](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1484006YH1718S) | 6-0309-02 | 57.7 m | 11.14 m | 10.0 m | 3 | Retorno de Rafael Pascual 12, terracota y galería central. |
| [JV6](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1584030YH1718S) | 6-0309-02 | 64.9 m | 4.40 m | 6.3 m | 2 | Esquina de ladrillo claro, portón rojizo y balcón corrido. |
| [JV9](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1384606YH1718S) | 5-0309-03 | 77.0 m | 11.39 m | 10.1 m | 4 | Bajo de ladrillo con base de piedra, dos balcones corridos y persianas. |
| [JVSE1](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1585038YH1718S) | 5-0309-03 | 85.1 m | 19.56 m | 12.9 m | 5 | Retorno de Santa Elena 1, huecos verticales, balcones exentos y terraza. |
| [JV11](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1384607YH1718S) | 5-0309-03 | 88.1 m | 10.96 m | 7.0 m | 3 | Portón central, puerta enrejada y volumen saliente sobre el garaje. |
| [JV13](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1384608YH1718S) | 5-0309-03 | 97.2 m | 7.10 m | 7.2 m | 2 | Piedra a media altura y recercados claros. |
| [JV13C](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1384608YH1718S) | 5-0309-03 | 102.2 m | 4.71 m | 6.9 m | 1 | Chaflán de la esquina, vano enrejado. |
| [JV10](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1585036YH1718S) | 5-0309-03 | 105.3 m | 20.77 m | 15.9 m | 7 | Bajo marrón con dos accesos de garaje, barandilla oscura y ático. |
| [JV15C](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1485006YH1718S) | 5-0309-04 | 116.4 m | 4.59 m | 10.6 m | 1 | Chaflán de ladrillo con bandas claras, cierre plegable y dintel comercial. |
| [JV15](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1485006YH1718S) | 5-0309-04 | 122.9 m | 9.26 m | 10.2 m | 3 | Recercado en piedra, escaparate entre ventana y portal. |
| [JV17](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1485007YH1718S) | 5-0309-04 | 131.8 m | 8.62 m | 13.5 m | 4 | Tres pisos con bandas de terracota, toldos verdes y balcones asimétricos. |
| [JV19](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1485008YH1718S) | 5-0309-04 | 141.4 m | 10.54 m | 13.6 m | 3 | Portal de barrotes flanqueado por dos cierres de garaje. |
| [JV12](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1585035YH1718N) | 5-0309-04 | 145.7 m | 14.53 m | 5.5 m | 2 | Nave industrial junto al patio de acceso. Lectura parcial de sus huecos. |
| [JV21](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1485009YH1718S) | 5-0309-04 | 151.7 m | 10.00 m | 13.7 m | 3 | Continuación escalonada de los balcones laterales. |
| [JV23](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1485010YH1718S) | 5-0309-05 | 162.7 m | 12.36 m | 14.2 m | 3 | Final de manzana con antepechos de obra y toldos verdes. |
| [JV23C](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1485010YH1718S) | 5-0309-05 | 170.2 m | 3.94 m | 13.4 m | 1 | Chaflán de dos huecos por piso y cierre de garaje. |
| [JV14A](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1686004YH1718N) | 5-0309-06 | 206.5 m | 12.40 m | 7.7 m | 3 | El Patronato, ala corta con vanos apuntados. |
| [JV16](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1686003YH1718N) | 5-0309-07 | 232.7 m | 6.93 m | 3.3 m | 3 | Base ocre con ventanas enrejadas. Falta resolver la altura de la planta superior. |
| [JV14](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1686004YH1718N) | 5-0309-07 | 233.2 m | 33.79 m | 6.1 m | 7 | El Patronato, portal de piedra, vanos ojivales pareados y remate central. |
| [JV18](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1686202YH1718N) | 5-0309-07 | 245.1 m | 9.13 m | 5.5 m | 1 | Nave encalada con cierre metálico. |
| [JV20](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1686001YH1718N) | 5-0309-07 | 270.4 m | 17.40 m | 5.8 m | 2 | Paramento de nave blanqueado y cubierta de teja. |
| [JV22](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1586603YH1718N) | 5-0309-08 | 294.4 m | 5.40 m | 6.4 m | 0 | Construcción retranqueada tras tapia blanca y escalera. |
| [JV24](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1586602YH1718N) | 5-0309-08 | 299.7 m | 4.17 m | 3.3 m | 1 | Portón marrón y balaustrada sobre aplacado. |
| [JV26](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1586601YH1718N) | 5-0309-08 | 305.4 m | 7.21 m | 6.7 m | 1 | Vivienda tras cerramiento cerámico y acceso de reja. |
| [JV27](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1386058YH1718N) | 5-0309-08 | 316.8 m | 5.53 m | 4.0 m | 1 | Vivienda arbolada retranqueada y frente corto de garaje. |
| [JV31](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1386057YH1718N) | 5-0309-09 | 377.7 m | 20.79 m | 5.1 m | 2 | Ala de ladrillo del equipamiento deportivo, patio al lado del frente. |
| [JV30](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1588406YH1718N) | 14-0309-15 | 553.4 m | 54.14 m | 12.3 m | 3 | Nave industrial en tonos salmón con huecos fabriles en bandas. |

### Entornos que conviene revisar en el juego

- **Cruce del Ayuntamiento.** Desde X 282,17 y Z −141,90 se ve la entrada a la avenida. El primer cruce de este eje es el de les Eres.
- **Esquina del 15.** En X 326,66 y Z −253,61 se distingue el [chaflán de ladrillo](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.627735,-0.572219&heading=255) y el escaparate. La foto catastral de esa esquina identifica «La Morenilla». El 15 y el chaflán comparten referencia.
- **El Patronato.** [Turismo Ibi](https://turismoibi.net/visitar/el-patronato/) confirma la ubicación en el número 14. Las ventanas ojivales se construyen sobre dos aristas del modelo. [El plan municipal de movilidad](https://ibi.es/wp-content/uploads/2024/07/EDICTO_APROBACION_DEFINITIVA_PMUS_-_SEFYCU_37697162.pdf#page=62) menciona las paradas del Patronato y Sanchis Banús. Falta ubicar físicamente los postes.
- **Extremo industrial.** [CLR](https://clr.es/es) confirma su sede en el 30. El frente largo tiene bandas de ventanas de fábrica, pilares y zócalo oscuro. La zona de contenedores frente a la empresa figura en [una intervención municipal](https://www.ibi.es/contenedores/). Su geometría y posición actuales quedan pendientes.

## Implementación y control de calidad

[Vilanova.cs](../Trollers%20Town/Assets/Trollers/Runtime/Vilanova.cs) sigue los vértices del eje y abre las aceras en los cruces. Conserva el asfalto del modelo con una semianchura de trabajo de unos 4,2 m. Los bordes exteriores se ajustan por secciones a las alineaciones de los portales, con bandas de estacionamiento en la zona ancha. Los rebajes de paso, losetas, farolas dobles y pintura se sitúan donde las fotografías muestran esos elementos, con posición aproximada. No se han medido sobre el terreno ni sustituyen los colisionadores.

Los vanos, ejes y colores se definen en [FrentesIbi.json](../Trollers%20Town/Assets/Trollers/Resources/FrentesIbi.json). La fila `ciego` sin ejes evita repetir ventanas residenciales en un paño industrial o una coronación baja. Los detalles de esas piezas se construyen en `FormasVilanova`. La prueba `python3 -B verificar_frentes.py` de [Tools/Cartografia](../Trollers%20Town/Tools/Cartografia) coteja ambos lotes de cada sector, comprueba los vanos y muestrea el encuentro con los 1,15 m de acera junto a la fachada. Es una prueba geométrica. No acredita la semejanza visual.

Siguen sin resolverse el acceso 12A, los frentes vegetales del 25 y 29, la dirección duplicada del 29 y el 33, la planta superior del 16 y los muros de las parcelas retranqueadas del 22 al 27. Las referencias de otras calles que asoman a la avenida solo se incluyen si se identifica el retorno. Los tramos sin paños en esta tabla contienen trazado vial, no se consideran manzanas terminadas.
