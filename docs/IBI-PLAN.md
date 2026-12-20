# Ibi · Plan de inspección por tramos

**Empieza por 1A en el carrer de les Eres, avanza por la plaza hacia Sant Antoni y sigue hasta Major.** En Paseo libre pulsa **J** para ir a la iglesia. El [inventario de tramos](ibi_progress.json) fija el sentido de recorrido. La izquierda y la derecha se determinan mirando hacia el final de cada tramo. Consulta la [ficha de la plaza](IBI-PLAZA.md) para el templo, la fuente y el arbolado. Las [fichas de fachadas](IBI-FRENTES.md) documentan los demás edificios y las referencias disponibles para el sector 1.

En la versión 0.11.3 se han abierto revisiones para 189 de los 5.161 tramos. Consulta el [detalle de Juan Carlos I](IBI-AVENIDA.md), [Vilanova](IBI-VILANOVA.md) y los [accesos a las ermitas](IBI-SENDEROS.md). Los estados recogen el progreso y las mediciones pendientes. Ningún tramo se marca como verificado a escala 1:1.

## Sector 1 · De la iglesia a Major

| Tramo | Eje | Recorrido en el sentido de inspección | Longitud horizontal | Cotas inicial y final | Pendiente media |
| --- | ---: | --- | ---: | ---: | ---: |
| 1A | 511 | Plaça de l'Església, desde les Eres hasta Sant Antoni | 59,310 m | 749,60 → 748,89 m | −1,19 % |
| 1B | 512 | Plaça de les Corts, desde Sant Antoni hasta Major | 43,026 m | 748,89 → 747,05 m | −4,28 % |
| 1C | 352 | Carrer Major, desde les Corts hasta la segunda boca de la Mitja Volta | 31,395 m | 747,05 → 745,95 m | −3,51 % |

Los tres tramos están **en revisión**. Suman 133,73 m y descienden 3,65 m según la malla de terreno. En 1A la cota baja a 749,05 m a 25 m del inicio y vuelve a subir a 749,18 m a los 40 m. Una única rampa entre los extremos perdería ese cambio de pendiente. Las cotas del modelo de terreno orientan el ajuste de la calle. [CotaCasco.cs](../Trollers%20Town/Assets/Trollers/Runtime/CotaCasco.cs) usa los desniveles respecto al punto de misión de la iglesia y una triangulación local. Para cotejar resultados en Unity compara diferencias de altura entre puntos del recorrido. Falta medir a nivel de acera los peldaños, rebajes, portales y pendientes transversales.

| Punto | Longitud, latitud en grados | X este, Z sur en metros | Continuación |
| --- | --- | --- | --- |
| Les Eres | −0,57495036 / 38,62716858 | 88,79 / −190,78 | Comienza 1A |
| Sant Antoni | −0,57556520 / 38,62739640 | 35,25 / −216,07 | Termina 1A y comienza 1B |
| Major | −0,57582266 / 38,62722849 | 12,83 / −197,43 | Termina 1B y comienza 1C |
| La Mitja Volta | −0,57582841 / 38,62694572 | 12,33 / −166,04 | Termina 1C y comienza 2-0352-01 |

Para conservar el itinerario, 1A y 1B toman ejes completos y 1C toma las primeras dos aristas de Major. Los cruces intermedios figuran en sus perfiles. Los ramales se inspeccionan por separado.

| Tramo | Distancia desde su inicio | Ramal que debe empalmar |
| --- | ---: | --- |
| 1A | 0 m | Les Eres, final de `2-0901-05` |
| 1A | 18,038 m | Empedrat, final de `2-0358-05`, y acceso de la plaza `4-0513-01` |
| 1A | 59,310 m | Sant Antoni, final de `4-0318-03` |
| 1B | 23,011 m | Acceso de les Corts `4-1089-01` |
| 1B | 33,734 m | Santa Teresa `4-0324-01` |
| 1C | 2,560 m y 31,395 m | Entrada y salida de la Mitja Volta, `2-0357-01` y `2-0357-02` |

**Continuación por Major.** [Cinco tramos](IBI-MAJOR.md) cubren desde la Mitja Volta hasta el Trinquet. El sexto conserva la plaza preexistente. El séptimo termina junto al [Hotel Plata](IBI-HOTEL.md), cuya entrada lateral enlaza con `2-0605-01`. Para la siguiente inspección, recorre ambos lados del sexto tramo, verifica las parcelas ausentes y contrasta las diferencias de cota antes de mover el terreno. Revisa las [prioridades comerciales](IBI-POIS.md) en el registro. Las propuestas por proximidad siguen pendientes de identificación visual.

## Cómo se organiza el resto del pueblo

El [callejero del repositorio](../Callejero-Ibi.geojson) incluye 1.116 ejes de vía y 25 perímetros peatonales. El plan excluye los contornos de las plazas del kilometraje y conserva los ejes que las atraviesan. Abarca 244,84 km del extracto, incluidos caminos exteriores al área jugable. La cobertura depende del extracto disponible.

- El inventario inicial contiene **5.161 tramos en 181 sectores**. Hay 3.896 perfiles con todas las muestras de terreno, 64 parciales y 1.201 fuera de la malla. Los totales y el avance se recalculan en `resumen`.
- El sector 1 sigue el recorrido descrito arriba. El sector 2 ocupa una celda de 400 × 400 m centrada en La Palla. Desde el sector 3 la numeración recorre anillos cuadrados hacia el exterior, desde el noroeste en sentido horario. Las celdas vacías mantienen reservado su número.
- Los tramos restantes terminan en un cruce con vértice compartido o al final de un eje. Si la distancia supera 65 m, se reparte en intervalos iguales de hasta 65 m. Una intersección dibujada sin vértice común puede corresponder a un puente. Se deja sin conectar hasta disponer de evidencia.
- El punto medio del recorrido determina el sector. El código `2-0352-01` identifica sector 2, eje 352, primer intervalo después de la parte reservada para el sector 1. La numeración se mantiene al reordenar los ejes del fichero. Los nombres ausentes quedan vacíos. Para identificar esos ejes se usa su número.

## Cómo leer y actualizar una ficha

Ejecuta estos comandos desde la raíz del repositorio con Python 3.10 o posterior. El [generador](../Trollers%20Town/Tools/Cartografia/tramos.py) usa la biblioteca estándar y la [malla local](../Trollers%20Town/Tools/Cartografia/altimetria.py). Las tres primeras consultas dejan intacto el inventario.

```sh
python3 "Trollers Town/Tools/Cartografia/tramos.py" --tramo 1A
python3 "Trollers Town/Tools/Cartografia/tramos.py" --sector 2
python3 "Trollers Town/Tools/Cartografia/tramos.py" --check
python3 "Trollers Town/Tools/Cartografia/tramos.py"
```

Cada entrada de `tramos` conserva `inicio` y `fin` en longitud y latitud, con la cota en metros. Las distancias `desde_m` y `hasta_m` se miden desde el inicio del eje original. Cada fila de `perfil` da la distancia desde el inicio del **tramo**, X, Z y la cota ortométrica. El muestreo sigue la polilínea cada 5 m, añade cada vértice y conserva los extremos. Los ejes locales de Unity toman como origen −0,57597° / 38,62545°. La escala local es de 87.080 m por grado de longitud hacia el este y 111.010 m por grado de latitud hacia el sur.

La pendiente media en porcentaje es cien veces el desnivel con signo dividido por la longitud horizontal recorrida. Se calcula antes de redondear las cotas. Cada cruce guarda la distancia y los demás ejes que comparten ese punto. Una muestra sin cobertura tiene cota `null`. Si falta una sola cota, el desnivel y la pendiente de la ficha quedan también en `null`.

1. Elige el siguiente tramo conectado y cambia `estado` de `pendiente` a `en revisión`. Las fichas ocupan una línea cada una para facilitar la revisión de cambios.
2. Anota en `evidencia` las referencias y la fecha de observación. Puedes usar claves `izquierda`, `derecha`, `mobiliario`, `señales`, `rasantes` y `control`. Ordena cada lista por distancia desde el inicio. En cada fachada identifica dirección, plantas, materiales, huecos, acceso y rótulo observado. Mantén identificados los datos sin confirmar. Guarda en el repositorio solo material que puedas publicar.
3. Comprueba en Unity y en el navegador la posición y altura de ambos bordillos, colisiones, pasos de peatones y accesos desde las dos direcciones. Registra el resultado junto con la referencia y el cambio aplicado. Usa `verificado` cuando el tramo y sus enlaces hayan pasado esta inspección. La validación automática del eje solo comprueba la geometría del inventario.
4. Regenera sin opciones y vuelve a ejecutar `--check`. El generador conserva `estado` y `evidencia`. Si desaparece una ficha con trabajo registrado o cambia su perfil, detiene la escritura para que puedas revisar y trasladar las observaciones. Revisa el diff antes de publicar.

La generación comprueba 4.047 empalmes consecutivos y la presencia de los 1.494 nudos compartidos del extracto. Verifica continuidad de posición y cota disponible, longitud máxima, paso del perfil y cobertura desde el inicio hasta el final de cada eje. Una cota ausente en ambos lados del enlace sigue pendiente de levantamiento.

## Datos de origen

Los ejes y los perfiles derivados del callejero se distribuyen con atribución a [© OpenStreetMap contributors](https://www.openstreetmap.org/copyright) bajo [ODbL 1.0](https://opendatacommons.org/licenses/odbl/1-0/). Las cotas proceden del [Sistema Cartográfico Nacional, PNOA-LiDAR MDT05](https://servicios.idee.es/wcs-inspire/mdt?SERVICE=WCS&VERSION=2.0.1&REQUEST=GetCapabilities), [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). La cuadrícula se remuestreó en coordenadas del juego y las cotas se interpolaron en cada punto. La resolución de 5 m puede ocultar cambios locales y producir artefactos cerca de edificios. Los decimales permiten empalmar cálculos, sin atribuir precisión topográfica a las medidas.
