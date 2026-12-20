# Ibi · Puntos de interés y locales

El [inventario de puntos de interés](ibi_pois.json) cruza datos de OpenStreetMap con los [5.161 tramos de inspección](IBI-PLAN.md). Úsalo para localizar una posible actividad y decidir qué comprobar sobre el terreno. **Un nombre en el mapa no acredita el texto de un rótulo, la vigencia del negocio ni la ubicación de su entrada.** El inventario se genera fuera de Unity y no modifica las fichas artísticas.

## Alcance del extracto

La copia del 19 de diciembre de 2026 contiene 453 puntos de interés, de los que 149 tienen nombre. Se conservaron 244 nodos, 208 vías o áreas y una relación multipoligonal. Se incluyen comercios, hostelería, servicios y referencias de orientación como cruces, plazas o jardines. En esta copia hay 16 etiquetas `shop`, 86 `amenity`, 50 `tourism`, 11 `cuisine` y 6 `healthcare`. Un elemento puede tener varias. El filtro también admite `craft`, sin registros en esta descarga.

| Resultado de la búsqueda | Cantidad |
| --- | ---: |
| Pares de punto y tramo a un máximo de 35 m | 3.133 |
| Tramos con algún candidato en ese radio | 1.329 |
| Puntos con propuesta por dirección y proximidad | 8 |
| Puntos con propuesta solo por proximidad | 104 |
| Tramos distintos con al menos una propuesta | 97 |
| Puntos sin asignación a un tramo concreto | 341 |
| Puntos sin clasificación de actividad | 37 |

Las dos últimas filas pueden solaparse. Los números corresponden a la extracción inicial. El campo `resumen` se actualiza al regenerar. Un tramo sin candidatos sigue pendiente de inspección.

## Empezar por el centro

Las referencias de la tabla enlazan al objeto de OSM. Su ficha en línea puede cambiar después del corte. La [fuente reducida](../Trollers%20Town/Tools/Cartografia/osm_pois.json) conserva identificador, versión, fecha de modificación, etiquetas seleccionadas y caja geográfica del elemento consultado.

| Referencia | Tramo o candidato | Lectura |
| --- | --- | --- |
| [Plaça de l'Església](https://www.openstreetmap.org/way/167656648) y [templo](https://www.openstreetmap.org/way/851544758) | 1A | El centro de la caja del templo queda más cerca de les Eres. Para orientar su portada usa la [inspección de la plaza](IBI-PLAZA.md). |
| [Plaça de les Corts](https://www.openstreetmap.org/way/167792049) | 1B | El centro del área queda a 4,13 m del eje. Su etiqueta identifica la plaza. |
| [Aparcamiento sin nombre](https://www.openstreetmap.org/way/167826367) | 1C | Centro a 11,15 m de Major y a 7,89 m de la Mitja Volta. Acceso pendiente de confirmar. |
| [Pastelería Rico](https://www.openstreetmap.org/node/7918207386) | 2-0352-05 | `addr:street=Calle Mayor`, número 20. El [eje bilingüe](https://www.openstreetmap.org/way/167826378) lo relaciona con Carrer Major. La etiqueta `amenity=cafe` conserva la clase `cafe`. El nombre por sí solo no activa la plantilla de pastelería. |
| [Maribel Ruiz Martos Abogados](https://www.openstreetmap.org/node/6595926070) | 2-0352-06 | `office=lawyer`. Posición a 5,23 m de Major. Queda por documentar la planta y la placa. |
| [Plata](https://www.openstreetmap.org/node/1792379289) | 2-0605-01 | El nodo queda a 5 m tanto de Major como de Sant Roc. La dirección Calle San Roque 1 permite proponer Sant Roc. |
| [Hotel del Juguete](https://www.openstreetmap.org/node/2956203724) | 6-0359-02 | El nodo indica Calle Escoleta. Su última edición en el extracto es de 2014. Comprobar el frente actual. |
| [Jiménez](https://www.openstreetmap.org/node/1792296406) | 9-0407-02 | `amenity=pharmacy` y `healthcare=pharmacy`. La distancia al eje es 6,07 m. |
| [Mania](https://www.openstreetmap.org/node/1792379292) | 2-0671-02 | `amenity=fast_food` y `cuisine=kebab`. La distancia al eje es 12,04 m. No identifica el negocio de la misión de La Tartana. |

## Consultas y regeneración

Ejecuta estos comandos desde la raíz con Python 3.10 o posterior. El [generador](../Trollers%20Town/Tools/Cartografia/pois.py) usa la biblioteca estándar y funciona sin red. El modo de consulta por tramo muestra todos los candidatos dentro del radio, incluso si se ha propuesto otro tramo.

```sh
python3 "Trollers Town/Tools/Cartografia/pois.py" --tramo 1A
python3 "Trollers Town/Tools/Cartografia/pois.py" --tramo 2-0352-05
python3 "Trollers Town/Tools/Cartografia/pois.py" --tipo pharmacy
python3 "Trollers Town/Tools/Cartografia/pois.py" --tipo unknown
python3 "Trollers Town/Tools/Cartografia/pois.py" --check
```

Para actualizar después de cambiar geometrías o reglas, comprueba los tramos, regenera los puntos y valida el resultado.

```sh
python3 "Trollers Town/Tools/Cartografia/tramos.py" --check
python3 "Trollers Town/Tools/Cartografia/pois.py"
python3 "Trollers Town/Tools/Cartografia/pois.py" --check
```

### Qué significa cada campo

- `pois` contiene una entrada por identificador OSM con el prefijo `node/`, `way/` o `relation/`. `nombre` corresponde literalmente a `name` y queda vacío si falta. `modificado` indica la edición de ese objeto. La fecha de descarga figura en `procedencia`.
- `lon` y `lat` son grados. `x` crece hacia el este y `z` hacia el sur, en metros respecto a La Palla. Un nodo conserva su posición. En vías y relaciones se usa el centro de la caja delimitadora de los vértices exteriores, que puede quedar fuera de una geometría cóncava.
- `candidatos` se ordena por la distancia horizontal al punto más cercano de cada polilínea dentro de 35 m. `pk_m` mide desde el inicio del tramo. El lado se calcula mirando hacia el final. Se deja en `null` al proyectar en un extremo o a menos de 40 cm del eje.
- Para un punto con `addr:street`, el generador compara el nombre de la vía y los nombres alternativos en castellano y valenciano del extracto. Normaliza mayúsculas, tildes y espacios. Si no coincide ninguna dirección, o dos tramos compatibles difieren en menos de 1 m de distancia, deja `tramo` en `null`.
- Sin dirección, solo se propone un nodo a 15 m o menos si el siguiente tramo está al menos 3 m más lejos. Los centros de áreas sin dirección conservan sus candidatos sin elegir una entrada. Estos umbrales de revisión son decisiones del proyecto.
- `por_tramo` conserva los 5.161 identificadores. Cada lista recoge únicamente las propuestas seleccionadas. `metodo` explica la elección o el motivo de la falta de asignación. Para relacionar una inspección visual con estos datos utiliza el identificador OSM y conserva por separado la evidencia manual.

## Plantillas de inspección

[shop_templates.json](../Trollers%20Town/Tools/Cartografia/shop_templates.json) contiene 38 plantillas. El campo `tipo` identifica el uso propuesto y `grupo` lo agrupa por actividad. Cada objeto de `reglas` exige coincidencia exacta de todas sus etiquetas. Se elige la regla con mayor número de campos coincidentes. En caso de empate entre tipos o de falta de coincidencia, se devuelve `unknown` y se conservan las clases posibles.

Los campos `elementos` y `revisar` sirven de lista de inspección. Añade un toldo, una terraza, una cruz o un rótulo solo cuando tengas pruebas del local correspondiente. Si se documenta un cambio de actividad o nombre, registra la fecha, la referencia y el vano observado en la [ficha de fachadas](IBI-FRENTES.md). Editar a mano el inventario generado perdería esos datos en la siguiente actualización.

## Procedencia y renovación de la fuente

La base derivada se distribuye con atribución a [© OpenStreetMap contributors](https://www.openstreetmap.org/copyright) bajo [ODbL 1.0](https://opendatacommons.org/licenses/odbl/1-0/). El recorte abarca de −0,619° a −0,551° de longitud y de 38,598° a 38,643° de latitud. El fichero de trabajo reduce las etiquetas a las necesarias para inspección, sin cuentas de editores, teléfonos ni correos. La huella SHA-256 original figura en `procedencia.sha256_descarga`.

Para una revisión posterior usa una nueva [respuesta JSON del mismo rectángulo](https://api.openstreetmap.org/api/0.6/map.json?bbox=-0.619,38.598,-0.551,38.643) almacenada fuera del repositorio. Indica su fecha real. El ejemplo corresponde al corte original y sustituye tanto la fuente reducida como el inventario.

```sh
python3 "Trollers Town/Tools/Cartografia/pois.py" --extraer /ruta/al/map.json --fecha 2026-12-19
python3 "Trollers Town/Tools/Cartografia/pois.py" --check
```

Revisa los objetos nuevos, eliminados o con otra versión y cualquier cambio en el tramo propuesto antes de actualizar la escena. La regeneración cotidiana reutiliza la fuente reducida y no depende de que OSM entregue la misma versión en el futuro.

## Del punto del mapa al vano de una fachada

Las [26 fichas de locales y equipamientos](../Trollers%20Town/Tools/Cartografia/locales.json) vinculan un uso observado a un frente concreto. Hay trece paños del [centro y Vilanova](../Trollers%20Town/Assets/Trollers/Resources/FrentesIbi.json), doce de la [avenida](IBI-FRENTES-AVENIDA.md) y un edificio con malla propia. Dos fichas enlazan con objetos OSM por su identificador. En las otras veinticuatro el campo `osm` permanece en `null`. Ninguna ficha se asigna a una fachada solo porque quede cerca de ella.

El [atlas](../Trollers%20Town/Tools/Cartografia/Rotulos.svg) contiene 32 recortes. En 0.11.3 se incorporan el escudo y el letrero del Ayuntamiento, la variante nocturna de Los Arge, dos piezas de La Morenilla y doce piezas del eje de Juan Carlos I. Cada registro nuevo enlaza la referencia catastral. En el número 50 se usa la [dirección oficial de Marvimundo](https://www.marvimundo.com/perfumerias/alicante/ibi/juan-carlos-i), pendiente de cotejar el letrero. No se asigna Telepizza mientras el punto del 68 y la [dirección del 32](https://turismoibi.net/restaurante/restaurante-ibi-copy-10/) discrepen.

| Tramo | Frente y vano | Qué representa la ficha | Evidencia y límites |
| --- | --- | --- | --- |
| 1A | E2 · 2 | Casal Fester, placa de piedra y escudos | [Comisión de Fiestas](https://www.guiacomercialibi.com/contacto/) y [referencia del frente](IBI-FRENTES.md). |
| 1B | C1 · edificio | Galería de tres arcos del Archivo Municipal | [Archivo Municipal](https://www.ibi.es/ciudadania/archivo-municipal/). Sin rótulo comercial. |
| 1B | C5 · 1 | Placa inclinada de Los Arge | El [directorio](https://www.todosbiz.es/los-arge-610-79-03-87) indica pub. La vista de junio de 2025 documenta la placa amarilla, sin confirmar el estado actual. |
| 1C | M2 · 0 | «A.O.C.D-IBI» junto a la persiana | Se conserva la inscripción de la [vista de calle](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6272024,-0.5757764&heading=260&pitch=7&fov=65). El tipo sigue en `unknown`. |
| 1C | M6 · 1 | Banderola de RNB | [Directorio de la correduría](https://www.cylex.es/ibi/rnb-corredur%C3%ADa-de-seguros-11904746.html) y vista de junio de 2025. |
| 2-0352-04 | M27 · 1 | Placa vertical entre los vanos 0 y 1 y medallón superior | [Documentación de Major](IBI-MAJOR.md). La foto permite leer MASEROS. El medallón se basa en la enseña de Estrella Galicia visible en noviembre de 2018. La caligrafía es una interpretación. |
| 2-0352-04 | M29 · 0 | Escaparate de Farmacia Olivares, puerta 1 y cruz saliente | [Farmacia Olivares](https://www.farmaciaolivaresibifmas.com/about-us/). La vista de 2018 muestra letras verticales y otro titular. El [traspaso de 2024](https://farmalevante.com/compraventa-farmacia-de-la-calle-mayor-29-alicante/) explica la diferencia. Solo se conserva la inscripción FARMACIA. |
| 2-0352-05 | M35 · 1 | Franja del escaparate de Inmobiliaria Guillem | [Contacto del negocio](https://www.inmobiliariaguillem.com/contact). Se omiten los datos de las fichas del cristal. |
| 2-0352-05 | M42 · 1 | Boca Pizza, cartel a la altura de la primera barandilla | [Inventario municipal](https://ibi.es/wp-content/uploads/2024/07/DECRETO_MEMORIA_PAMRI_IBI_v4_aprobacion_definitiva_03042024.pdf#page=200) y foto catastral histórica. |
| 2-0352-05 | MPR19 · 0 | Toldo de Pastelería Rico | La [dirección comercial](https://www.pasteleriarico.com/) y la foto de esquina permiten corregir aquí la propuesta OSM de cafetería en Mayor 20. Se conserva el dato original en el inventario automático. |
| 2-0352-05 | MPR20 · 0 | Toldo con la inscripción «CAFETERÍA» | La foto catastral del frente contiguo no aporta el nombre del titular. El nodo de Rico se utiliza una sola vez. |
| 2-0605-01 | HOTEL · edificio | Hotel Plata, dos inscripciones horizontales y dos aletas | La [ficha de esquina](IBI-HOTEL.md) relaciona San Roque 1 y el acceso de la Palla. El modelo propio gestiona sus huecos. |

Cada ficha conserva una lista de fuentes y, cuando se conoce, la fecha de la imagen. Los enlaces de Street View pueden mostrar otra fecha al volver a abrirlos. La tabla describe una reconstrucción visual con referencias de distintas épocas. No garantiza que los comercios sigan abiertos ni que las fotos históricas reflejen los últimos cambios.

### Preparar los datos para Unity

1. Edita `locales.json` y registra el frente, el tramo, la actividad, la inscripción observada y sus fuentes. La numeración de `vano` empieza en cero en la lista `entry` de cada frente. El valor −1 indica que la ficha cubre el edificio. El campo `estilo` se refiere al hueco físico. La actividad comercial se registra aparte en `tipo`.
2. Si el punto OSM y el local corresponden al mismo sitio, añade su identificador completo. Explica en `correccion` cualquier discrepancia de nombre, actividad o tramo. El inventario automático y los cambios manuales se mantienen en ficheros separados.
3. Dibuja la pieza en [Rotulos.svg](../Trollers%20Town/Tools/Cartografia/Rotulos.svg) y vuelve a exportar [Rotulos.png](../Trollers%20Town/Assets/Trollers/Resources/Rotulos.png) a 2.048 × 1.024 píxeles. Cada elemento `svg` inmediatamente bajo la raíz declara un identificador, un rectángulo de píxeles enteros y su propio `viewBox`. Las 15 regiones corresponden a 11 piezas principales y cuatro auxiliares. C1 carece de pieza gráfica. El origen está arriba a la izquierda.
4. Si necesitas un modelo o soporte nuevo, añade su comportamiento al renderizador y registra la combinación en [locales.py](../Trollers%20Town/Tools/Cartografia/locales.py). Desde la raíz ejecuta los comandos siguientes antes de construir el juego.

```sh
python3 "Trollers Town/Tools/Cartografia/pois.py" --check
python3 "Trollers Town/Tools/Cartografia/locales.py"
python3 "Trollers Town/Tools/Cartografia/locales.py" --check
```

[LocalesIbi.json](../Trollers%20Town/Assets/Trollers/Resources/LocalesIbi.json) contiene la identificación del modelo, los vanos, el eje de montaje, las medidas de las piezas reutilizables y los rectángulos del atlas. Los enlaces, observaciones y correcciones quedan en la fuente de edición. La prueba comprueba referencias de tramo, relación del frente con el eje, estilo y cabida del vano, clases, correcciones de OSM, soportes, duplicados, límites, solapes, integridad de bloques PNG y coincidencia con el recurso generado. La inspección en el juego sigue siendo necesaria para comprobar que la exportación reproduce el dibujo y que la placa se lee sin solaparse con puertas, balcones o persianas.

### Geometría y piezas reutilizables

[ComerciosIbi.cs](../Trollers%20Town/Assets/Trollers/Runtime/ComerciosIbi.cs) comparte la clase parcial `FacadeRelief` con [FrentesIbi.cs](../Trollers%20Town/Assets/Trollers/Runtime/FrentesIbi.cs) y [HotelPlata.cs](../Trollers%20Town/Assets/Trollers/Runtime/HotelPlata.cs). Las puertas, rejas, productos y toldos se unen a la malla opaca. Las placas y el cristal usan otra malla y un [material compartido](../Trollers%20Town/Assets/Trollers/Resources/ComerciosIbi.shader). La tercera coordenada de textura distingue el vidrio de las superficies impresas y la intensidad de la emisión. Las dos caras de una banderola llevan sus propias coordenadas para evitar letras invertidas.

Para reutilizar un soporte, indica `modelo` igual a `ficha` y registra el frente, el índice del vano, su estilo físico y un recorte de atlas propio. Si el tipo OSM está comprobado, el valor `auto` en `tipo` lo importa al compilar la ficha. En otro caso indica la categoría contrastada. Verifica los siguientes campos antes de exportar.

| Campo | Qué medir |
| --- | --- |
| `soporte` | Elegir un elemento admitido por la categoría en `shop_templates.json`. Elige entre dintel, escaparate, banderola, cruz, balcón y toldo según la foto. |
| `eje` | Fracción horizontal de izquierda a derecha vista desde la calle. El punto 0,5 es el centro. |
| `ancho`, `alto`, `cota` | Dimensiones de la pieza y altura de su centro sobre el umbral, en metros. En el toldo se mide el faldón. |
| `vuelo` | Distancia desde la pared hasta el plano visible, el borde del toldo o el centro de la banderola. |
| `marco` | Color del marco en seis dígitos RGB hexadecimales. |
| `puerta` | Segundo vano si el acceso está separado del escaparate. |

Los 12 modelos singulares conservan su propio tratamiento. El resto de categorías admite las piezas documentadas en las plantillas. Para una composición diferente como una carta exterior de kebab o una caja de luz específica, documenta primero su posición y encaje. El atlas contiene dibujos propios. Los colores, caligrafías y exposiciones interiores son interpretaciones.

El PNG se distribuye ya preparado. Para reproducir la exportación desde la raíz usa un entorno de Python con `resvg-py==0.5.0` y las familias Arial, Arial Narrow, Arial Black, Georgia y Snell Roundhand. Las métricas pueden variar según las fuentes instaladas. Revisa especialmente los dos rótulos verticales del hotel antes de publicar.

```sh
python3 - <<'EXPORTAR'
from pathlib import Path
import resvg_py
p = Path('Trollers Town')
svg = p / 'Tools/Cartografia/Rotulos.svg'
out = p / 'Assets/Trollers/Resources/Rotulos.png'
out.write_bytes(resvg_py.svg_to_bytes(svg_path=str(svg)))
EXPORTAR
python3 -B "Trollers Town/Tools/Cartografia/locales.py"
python3 -B "Trollers Town/Tools/Cartografia/locales.py" --check
```
