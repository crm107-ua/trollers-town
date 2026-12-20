# Ermitas de San Miguel y Santa Lucía

[ErmitasIbi.cs](../Trollers%20Town/Assets/Trollers/Runtime/ErmitasIbi.cs) genera los dos conjuntos sobre el terreno de Unity. El [sendero](../Trollers%20Town/Assets/Trollers/Runtime/SenderosIbi.cs) llega a cada explanada. Los metros y giros que siguen se refieren al juego, con este en +X y norte en −Z.

## Auditoría previa de las huellas

Se cotejaron las [direcciones de Ibi](https://www.catastro.hacienda.gob.es/INSPIRE/Addresses/03/03079-IBI/A.ES.SDGC.AD.03079.zip), las fotos de las parcelas, el callejero, la [ortofoto PNOA de Máxima Actualidad](https://pnoa.ign.es/pnoa-imagen/visualizadores-y-servicios-web) y las imágenes de Turismo Ibi. Las fotos y ortofotos se usan como referencia visual. Las superficies se construyen con geometría y materiales del juego.

| Emplazamiento | Dato heredado | Decisión |
|---|---|---|
| San Miguel | El cuerpo 1759 medía unos 6 por 10 m y estaba por delante de la iglesia. | La [ortofoto](https://www.ign.es/wms-inspire/pnoa-ma?SERVICE=WMS&VERSION=1.3.0&REQUEST=GetMap&LAYERS=OI.OrthoimageCoverage&STYLES=&CRS=EPSG:25830&BBOX=710335,4278098,710411,4278174&WIDTH=760&HEIGHT=760&FORMAT=image/jpeg) y la [planta OSM](https://www.openstreetmap.org/way/1298838740) sitúan la nave más al oeste. El antiguo volumen coincidía aproximadamente con la explanada. Se distingue el rectángulo de la nave del recinto abierto. |
| Santa Lucía | El cuerpo 3884 contiene diez vértices. Una elevación automática adicional, 7616, ocupaba el ala occidental. | La [ortofoto](https://www.ign.es/wms-inspire/pnoa-ma?SERVICE=WMS&VERSION=1.3.0&REQUEST=GetMap&LAYERS=OI.OrthoimageCoverage&STYLES=&CRS=EPSG:25830&BBOX=711195,4278395,711271,4278471&WIDTH=760&HEIGHT=760&FORMAT=image/jpeg) y la [planta OSM](https://www.openstreetmap.org/way/1572082541) permiten separar nave, casa del ermitaño y galería. La sustitución reconoce los paños por sus extremos, con dos centímetros de tolerancia. |

### San Miguel

La [fotografía catastral de Fernova 17](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=0482502YH1708S) permite distinguir el frente de piedra, los sillares de las esquinas, el pie encalado, la portada, el vestigio de ladrillo sobre la puerta y la espadaña. La [descripción de la ermita](https://elblogdeibi.blogspot.com/2014/01/la-ermita-de-san-miguel.html) confirma la orientación al este. Las [vistas de Turismo Ibi](https://turismoibi.net/visitar/ermita-de-san-miguel/) y su [fotografía de la subida](https://turismoibi.net/wp-content/uploads/2020/12/ibi-234.jpg) muestran el ventanuco meridional, la cubierta a dos aguas, el muro blanco del mirador, un ciprés junto a la subida y afloramientos calizos entre los pinos.

El eje del portal está en X −639,61 y Z −152,975. El testero y el frente quedan separados 17,51 m. La anchura del frente entre los vértices NE −640,40 / −159,11 y SE −638,82 / −146,84 es 12,37 m. La representación incluye puerta de tablas y herrajes, mampostería irregular, campana con yugo y badajo dentro del hueco real de la espadaña, explanada y pretiles sobre un zócalo de piedra. El [camino de subida](https://www.openstreetmap.org/way/782691348) termina en −633,92 / −154,61. En planta, ese punto queda a 0,13 m del eje del paso de 2,15 m.

### Santa Lucía

La [foto catastral de Santa Lucía 1](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1386054YH1718N) recoge el alto muro encalado, los tres arcos, el campanario y los cipreses. La [ficha de Campaners](https://www.campaners.com/php/campanar.php?numer=10398) documenta la casa anexa y el campanario de planta cuadrada con un hueco principal y otro menor. Las [fotos municipales](https://turismoibi.net/visitar/ermita-de-santa-lucia/) permiten distinguir el [acceso occidental enrejado](https://turismoibi.net/wp-content/uploads/2020/12/que-ver-en-ibi-turismo-interior-de-alicante-oficina-de-turismo-de-ibi-1-1078x720-1.jpg), la [galería hacia el pueblo](https://turismoibi.net/wp-content/uploads/2020/12/ibi-217.jpg) y la [inscripción del azulejo](https://turismoibi.net/wp-content/uploads/2021/01/IMG_20201118_111428-225x300.jpg). Se reproduce el texto de reconstrucción entre 1976 y 1979 con marco cerámico simplificado.

El frente de la galería une 236,19 / −421,18 con 224,70 / −418,81. Cada arco tiene intradós y deja ver el fondo del atrio. En el giro occidental se abre el arco de entrada. El último punto de la [subida](https://www.openstreetmap.org/way/167794273) se ajusta a 222,70 / −420,12 para dirigir al jugador al hueco entre el pretil y la casa. Queda a 0,27 m del eje de la puerta, sobre la primera huella. Los cinco peldaños absorben en torno a 0,94 m entre el camino y la reja en la retícula de cuatro metros del terreno.

## Cubierta vegetal y lectura a distancia

[PinarIbi.cs](../Trollers%20Town/Assets/Trollers/Runtime/PinarIbi.cs) incorpora 54 centros de copa en [San Miguel](https://www.ign.es/wms-inspire/pnoa-ma?SERVICE=WMS&VERSION=1.3.0&REQUEST=GetMap&LAYERS=OI.OrthoimageCoverage&STYLES=&CRS=EPSG:25830&BBOX=710246,4278009,710500,4278263&WIDTH=512&HEIGHT=512&FORMAT=image/jpeg) y 67 en [Santa Lucía](https://www.ign.es/wms-inspire/pnoa-ma?SERVICE=WMS&VERSION=1.3.0&REQUEST=GetMap&LAYERS=OI.OrthoimageCoverage&STYLES=&CRS=EPSG:25830&BBOX=711144,4278344,711322,4278522&WIDTH=512&HEIGHT=512&FORMAT=image/jpeg). Fuente de la detección de manchas de vegetación perenne © Instituto Geográfico Nacional, PNOA-MA. Consulta [fuentes y créditos](../CREDITOS.txt). El material de juego usa únicamente posiciones y fracción de cubierta, sin imágenes embebidas.

Las dos muestras EPSG:25830 se leyeron a 512 × 512. La máscara conserva puntos con el canal verde entre 24 y 112, superior al rojo y al menos dos unidades por encima del azul. Se filtró la densidad con una gaussiana de 2,6 m, seleccionando máximos locales por encima del 12 %. Entre candidatos se dejan al menos 4,4 m. Se excluyeron los caminos con 3,12 m de margen, los edificios con 2,4 m y el entorno próximo ya modelado. Las agrupaciones pueden abarcar varios árboles o matorrales. La especie, altura y forma de cada copa son interpretaciones.

Los cerros conservan el perfil bajo la nave en la capa del horizonte. La malla derivada del terreno lleva un pequeño retranqueo vertical para evitar que coincida con el suelo de alta resolución. Solo este último colisiona. La franja de transición de materiales se restringe a las laderas. Los focos cálidos del portal y la galería nocturna son un efecto artístico de sombreado y no consumen luces adicionales.

## Verificación y límites

- Para revisar San Miguel desde el este, mirar desde −620 / −155 hacia la puerta y después desde la explanada, en −634 / −154. Revisar la superposición de la piedra con la cal, la apertura de la espadaña y la posición del pretil a ambos lados de la llegada.
- Para Santa Lucía, mirar desde 232 / −404 hacia los arcos. Acercarse por poniente desde 210,45 / −414,38 para ver el acceso y el encuentro con los escalones.
- Repetir con **U**. Los puntos cálidos del atrio y la hornacina utilizan la respuesta nocturna del material. Su intensidad y ubicación son artísticas. No se cuenta con un levantamiento lumínico.
- `Ermita(lucia, false)` conserva la geometría principal, el arbolado de silueta y los vanos. `Ermita(lucia, true)` añade rejas, juntas, carpintería, vegetación baja y piezas pequeñas. Se puede desactivar el segundo lote sin duplicar la arquitectura.
- Se han comprobado las coordenadas del acceso contra los ejes de los caminos y el terreno de referencia. La planta se simplifica a partir del callejero y Catastro. La perspectiva de las fotos permite estimar proporciones, sin determinar dimensiones exactas de la cubierta, la piedra, el ancho de cada peldaño o cada árbol. La cámara no dispone de un recorrido interior. Los encuentros y la iluminación requieren comprobación visual en el navegador para cada nueva versión del relieve.

Fuentes geográficas de [© OpenStreetMap contributors](https://www.openstreetmap.org/copyright), ODbL, y del [Sistema Cartográfico Nacional y PNOA](https://pnoa.ign.es/), [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).
