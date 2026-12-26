# Inspección en Paseo libre

## Revisión del perímetro existente

Desde la Palla, comprobar primero la continuidad hacia Major y Quatre Cantons. Seguir Sant Roc, Doctor Ochoa, Sanchis Banús y Mercado. Volver por Constitución y subir por Ravalet hacia Sant Josep, Carme y Les Eres. En Vilanova comprobar que el aparcamiento se retira antes de los pasos. En Les Hortes y Juan Carlos I se mantienen las calzadas existentes. Revisar a ras de suelo las entradas a los parques y los cambios de pendiente.

La revisión de volúmenes entre fachadas personalizadas localizó cuatro frentes genéricos en edificios existentes. Los siguientes enlaces abren la posición de observación de Street View y pueden mostrar una fecha más reciente.

- [Major, noviembre de 2018](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626057,-0.575968&heading=126&pitch=18). M29R entre la farmacia y M33. Marcos salmón, balcones de hierro y local oscuro. Sin atribuir número ni negocio.
- [Acceso desde Conill, junio de 2025](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6259038,-0.5762845&heading=144&pitch=12). PPCN19R. El extremo visible junto a los escalones muestra revoco crema, zócalo rojo y rejas. El resto de Trinquet queda estimado.
- [Empedrat, noviembre de 2013](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62648684,-0.57557542&heading=354&pitch=12). PPEM10R. Se ve la esquina de Quatre Cantons con muro granate, zócalo claro y bajante. Falta confirmar el resto del paño.
- [Alicante, junio de 2025](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.624684,-0.576984&heading=316&pitch=12). PPSV66 con galerías blancas y portón. En el lateral contiguo del Teatro Río, PPSV90, se distinguen placas de piedra, dos filas de huecos cuadrados y ranuras verticales.

Alturas, medidas y tonos son aproximados. La búsqueda entre frentes conocidos no descarta que falten edificios fuera de esas alineaciones.

## Continuidad de aceras desde la Palla

Para repetir las vistas del editor, usar imagen 800 × 450, posición local X y Z y altura desde Town.Ground. Los ángulos se dan en grados de Unity antes del reflejo de la cámara de juego. La comparación comprueba continuidad visual respecto a la versión anterior. Los anchos son estimados.

| Encuadre | X | Z | Altura | Giro Y | Inclinación X |
|---|---:|---:|---:|---:|---:|
| Conill | -37 | -29 | 3,3 | 102 | 20 |
| Mossèn Guillem | -55 | 12 | 3,2 | 110 | 21 |
| Palla y Empedrat | 8 | -23 | 3,1 | 103 | 23 |
| Manuel Soler | 53 | -10 | 3,2 | 78 | 24 |
| Enlace con Ravalet | 76 | -5 | 3,1 | 76 | 19 |
| Doctor Ochoa | 52 | 132 | 3,1 | -88 | 21 |
| Servicios de Historia | -10 | 15 | 3,1 | 151 | 21 |

Para ver Conill sin el balcón en primer plano, usar X −37, Z −32, altura 2,3 y los mismos ángulos. En la plaza comprobar que al desactivar el grupo desaparecen también los dos obstáculos y que el surtidor ornamental permanece.

Comparación en Unity 6000.7.1f1, Windows, luz diurna fija y campo vertical de 67°. Se activaron también el mobiliario de proximidad y los herrajes de Breeze. La vegetación dinámica y la partida no se reproducen por completo. Las distancias de paso se miden desde el eje de prueba hasta el obstáculo más próximo y se limitan a un metro.

| Tramo | Referencia y comprobación |
|---|---|
| La Palla | [Vista hacia Major](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62536,-0.5761&heading=42&pitch=-5) y [vista inversa](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625502,-0.576073&heading=158&pitch=-11), noviembre de 2018. La retícula gris cruza el paso de servicio. El cartel, la cabina y el surtidor se activan en Historia. En Paseo libre quedan ocultos, incluidos los dos obstáculos y los marcadores de servicio. No se afirma que estos servicios existan en la calle. |
| Mossèn Guillem | [Hacia Conill](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6253322,-0.5763515&heading=275&pitch=-9) y [hacia la Palla](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6253322,-0.5763515&heading=98&pitch=-12), noviembre de 2018. Dos filas de bolardos con separación estimada. Sin buzones, macetas de relleno ni los dos postes antiguos. Comparar desde (−31, 14,7) a −82° y (−52, 12,4) a 98°. |
| Constitución | [Bajos frente al paso](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.624369,-0.575366&heading=103&pitch=6), [lado de Onix](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.624369,-0.575366&heading=272&pitch=2) y [chaflán de BBVA](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62392,-0.57547&heading=37&pitch=-6), junio de 2025. Rótulos según la foto, dimensiones y posiciones estimadas. Revisar la antigua carcasa flotante desde (59, 93) a 158° y (52, 120) a 125°. |

En los 14 recorridos de `auditar_suelo.py --pasos` el margen mínimo es de 52,0 cm al oeste y 51,9 cm al este de Constitución. El paso de servicio y Mossèn Guillem alcanzan el tope de un metro. Los recorridos de acera no incluyen rodear cada esquina. El eje de calle de 2-0371-01 queda en P2 al acercarse a 85 cm del poste situado a la altura de Z 153. No se ha desplazado el eje para eliminar ese aviso.

## Segunda pasada · casas, mobiliario y accesos de los 24 tramos

En Les Eres, vistas de junio de 2025 del [lado norte](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626874,-0.573478&heading=32&pitch=16), [lado sur](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626864,-0.573421&heading=190&pitch=12) y [terrazas](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626828,-0.573237&heading=280&pitch=12). PPRV100 y 103 llevan ladrillo y balcones corridos. PPRV98 tiene dos plantas sobre el bajo, un único portal y pérgola. Se estima la continuidad del alzado en el retorno PPRV94. En PPRV101 quedan ventanas sin vuelo. Dos árboles de posición estimada flanquean los cerramientos de listones al norte y barras al sur. El texto del bajo sur no se distingue con seguridad.

El mismo [CSV](ibi_suelo.csv) conserva el eje del callejero y los límites originales. Tras la revisión hay 5 P1, 10 P2 y 262 P3. Los nueve recorridos de control de `auditar_suelo.py --pasos` miden además la distancia desde el centro del pavimento dibujado hasta la oclusión, cada 10 cm como máximo. Carme da 94,9 cm y los otros ocho alcanzan el tope de un metro. Son medidas geométricas. No reproducen el movimiento del jugador ni el tráfico.

| Avisos iniciales | Resultado en Unity y alcance |
|---|---|
| P1 · 5-0330-01 | Santa Llúcia pasa de 195 a 73 mm. Se adapta el rellano de 3,6 m a los cinco peldaños. Revisar a pie los laterales y el encuentro con el talud. |
| P1 · 10-0711-04 y 25-0711-01 | Sant Miquel pasa de 68 a 13 mm en el enlace. El segundo eje roza el muro, pero el camino representado lo rodea con más de un metro de margen. |
| P1 · 1A y 2-0901-05 | Árbol desplazado del eje de la plaza, zaguán doble y arcos en la casa frente al lateral de la iglesia. Ambos pasan a P3. |
| P1 · 2-0346-01 y 02 | En Ravalet se ajustan el garaje, ladrillo, persianas y vuelos. El callejero corta la esquina del 52. El eje jugable queda libre. |
| P1 · 6-0901-02 y 8-0566-02 | Se conservan las terrazas verificadas y se elimina el tablero flotante. En Juan Carlos I se despeja el paso bicolor y se conserva la farola lateral. |
| P2 · 5-0330-02, 03, 04 y 5-0331-01 | El enlace entre mallas deja 44, 27, 19 y 24 mm respectivamente. No se ha nivelado la montaña. |
| P2 · 25-0784-01, 02, 03, 25-0711-02 y 25-0993-01 | Quedan 34, 29, 41, 25 y 23 mm en la ladera. Sin imágenes directas de estos caminos. |
| P2 · 2-0352-02 y 1C | En Major se prolonga la losa entre fachadas y se retira la columna de la esquina. La desviación baja de 39 a 29 mm. La otra alerta está junto al retorno del 2. |
| P2 · 2-0353-04 y 2-0901-04 | Conill pasa de 28 a 18 mm y Les Eres de 26 a 21 mm. Portones, rejas, dos árboles en acera, garajes y balcones corridos. |
| P2 · 6-0349-02 y 6-0346-04 | Adoquín y bandas laterales de Carme, bolardo en el giro de Ravalet y corrección de los márgenes de paso. |

Referencias de Street View de junio de 2025 en [Ravalet](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625783,-0.574603&heading=135), [esquina del 52](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625864,-0.574489&heading=315), [Les Eres](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626972,-0.574064&heading=190), [Conill](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626630,-0.576303&heading=0) y [Major](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626873,-0.575832&heading=2). La vista de [Carme](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626018,-0.572261&heading=0) es de noviembre de 2013 y la de [Ravalet alto](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626558,-0.573616&heading=19) de diciembre de 2022. Son referencias visuales con medidas y adscripción de paños estimadas. Se conserva el volumen catastral donde un solar de la fotografía no se identifica con seguridad.

El último pase ajustó vértices inferiores en 2919 bases de mobiliario de la zona. La cifra incluye pequeños huecos parciales en pendiente. Los contadores acumulados de limpieza son 50 tableros y 53 obstáculos. Se mantienen los soportes verificados y se ajustan sus colisiones y anclas. Las imágenes de las ermitas generadas en Unity se contrastan con el modelo de elevaciones, sin panorama válido de la entrada.

## Primera pasada · área de trabajo, suelo y obstáculos

El [inventario](ibi_suelo.csv) cubre los 277 tramos con estado distinto de pendiente en ibi_progress.json. Suman 9581,825 m de ejes, incluidos ramales que se solapan. El muestreo cada 50 cm como máximo mide en el eje y a un metro a cada lado. La desviación máxima compara el centro de una regla de un metro con la media de sus extremos en ambos sentidos. X y Z localizan la sección. El paso libre mide distancia del eje al segmento de oclusión más próximo, limitada a 100 cm y sin considerar altura. No representa el ancho útil de la calle. Las coordenadas de paso se guardan aparte.

- P1 si falta cota, la desviación alcanza 60 mm o el paso baja de 45 cm. P2 desde 25 mm o por debajo de 90 cm. P3 para seguimiento.
- En la aproximación cartográfica los P1 pasan de 78 a 7. El CSV publicado aquí usa la medición del editor, que incluye los accesos especiales. Resultan 9 P1, 15 P2 y 253 P3. Las 20 271 secciones devuelven suelo. La primera revisión debe distinguir el escalón previsto de una rotura en 5-0330-01 (195 mm) y 10-0711-04 (68 mm). Mantener las pendientes naturales.
- Otros siete P1 por proximidad. Revisar la trayectoria real junto a la iglesia, el camino de Sant Miquel, Ravalet, Les Eres y Juan Carlos I. En [Ravalet](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625747,-0.574592&heading=45) el eje de referencia se acerca a casas donde el pavimento del juego ya está desplazado.
- Street View de junio de 2025 muestra el árbol lateral de [la iglesia](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.627171,-0.574948&heading=285), las dos terrazas en [Les Eres 38](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626873,-0.573478&heading=76) y la farola de la [isleta](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.622387,-0.575407&heading=143). Se conservan con posición estimada. Se retiran el banco del eje ante [Juan Carlos I 79](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.620739,-0.580185&heading=105) y el árbol del [cruce de Rojas](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.621090,-0.577566&heading=240).
- El resto de la limpieza se basa en geometría. Se retiran 47 objetos generados sobre asfalto a menos de 1,65 m de los ejes, se mueve un banco en Sorozábal y se suprime texto genérico en 50 posiciones, con 49 soportes de cartel localizados. Falta cotejo fotográfico individual. Los encuadres de control en Windows usan luz direccional de intensidad 0,68 con giro (53, −137, 0) y ambiente gris 0,28. Comparar Manuel Soler desde (83, −3) a −104° y el este desde (640, −136) a 93°.

### Repetir en una copia cerrada

1. Desde la raíz de la copia, ejecutar `py -3 "Trollers Town/Tools/Cartografia/auditar_suelo.py" --puntos puntos.txt`. Añadir `--generar` solo al recalcular RasantesIbi.bytes. Sin mediciones de Unity el resultado es una aproximación.
2. En Unity 6000.7.1f1 usar `-batchmode -quit -projectPath "Trollers Town" -executeMethod TT.RoomBake.AuditarSuelo`. Este paso también reescribe Armeros.json y server/paredes.bin. Revisar e integrar ambos juntos.
3. Ejecutar `py -3 "Trollers Town/Tools/Cartografia/auditar_suelo.py" --unity reales.txt --csv docs/ibi_suelo.csv`. Mantener los dos TXT temporales fuera del índice. Revisar los P1 en el recorrido antes de retirar obstáculos adicionales.

## Sant Josep y Les Eres

En Paseo libre pulsa K y después 9. Mayús + 9 retrocede. Las imágenes de Street View consultadas son de junio de 2025 salvo las dos excepciones indicadas. Los enlaces abren el panorama disponible para cada punto. Al comparar, usa las esquinas como referencia. Las capturas directas de la cámara del editor presentan los lados intercambiados respecto a Street View.

| Vista | Referencia y detalle |
| --- | --- |
| 1–3 | [San José](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626315,-0.573352&heading=120&pitch=7&fov=105), [Escoleta](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626180,-0.573042&heading=122&pitch=7&fov=105) de enero de 2009 y [Carme](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625837,-0.572307&heading=116&pitch=7&fov=105). Revisar rejas, balcones, faroles y rótulo de la pastelería. |
| 4–5 | [Cerramiento y toldos](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625675,-0.571744&heading=112&pitch=7&fov=105) y [balcones corridos](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625504,-0.571170&heading=111&pitch=7&fov=105). Comprobar el cambio de anchura hasta la avenida. |
| 6–8 | [Bolardos junto a la iglesia](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.627035,-0.574305&heading=285&pitch=7&fov=105), [terraza](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626792,-0.573134&heading=103&pitch=7&fov=105) y [garajes](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626603,-0.572157&heading=91&pitch=7&fov=105). |
| 9–11 | [Jardines y paso](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626576,-0.571457&heading=92&pitch=7&fov=105), [nave de ladrillo](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626621,-0.570423&heading=89&pitch=7&fov=105) y [final de los ventanales](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626648,-0.569355&heading=89&pitch=7&fov=105). |
| 12–13 | [Salida este](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626675,-0.568494&heading=90&pitch=7&fov=105) y [regreso](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626693,-0.567897&heading=273&pitch=7&fov=105). Revisar aparcamiento, toldos, tapias y paso junto a Picasso. |
| 14–16 | [Carme](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626144,-0.572226&heading=350&pitch=7&fov=105) de noviembre de 2013, [Santiago Rico Molina](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626081,-0.571422&heading=0&pitch=7&fov=105) y [Escoleta](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626459,-0.572915&heading=347&pitch=7&fov=105). |

Los 139 paños PPSE se apoyan en aristas existentes. Se estiman medidas, ritmos de ventanas, accesos, posiciones del arbolado y farolas. Los jardines se representan mediante cierres y vegetación. Siguen pendientes los interiores de parcela, las escaleras de Carme, el contraste de los portales individuales y la confirmación del acceso al hotel. Las calles laterales fuera de estas tres conexiones solo tienen ajustes de esquina.

## Ravalet y Les Eres

Pulsa K en Paseo libre y usa 8 para avanzar por las once vistas. Mayús + 8 vuelve a la anterior. Para revisar el inicio de la ruta desde el mercado usa 7. Las referencias de Google Street View se consultaron con imágenes de junio de 2025 salvo donde se indica otra fecha. La fecha que abra cada enlace puede variar.

| Vista | Referencia y comprobación |
| --- | --- |
| 1 y 2 | [Cruce](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625477,-0.575005&heading=44&pitch=7&fov=105) y [Manuel Soler](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625477,-0.575005&heading=260&pitch=7&fov=105). Comparar Ítaca, la transición del suelo peatonal, la barandilla y el paso. La placa de calle tiene también una [vista de noviembre de 2013](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625495,-0.575074&heading=172&pitch=3&fov=105). |
| 3 | [Ravalet 62](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625666,-0.574764&heading=43&pitch=7&fov=105). Mirar el muro bajo, los soportales y las marcas de motos. |
| 4 y 5 | [Portales de la subida](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625882,-0.574477&heading=42&pitch=7&fov=105) y [fachada roja](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626099,-0.574190&heading=45&pitch=7&fov=105). Comprobar toldos, azulejo, zócalos y faroles murales. |
| 6 y 7 | [Paso previo al cruce](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626333,-0.573891&heading=45&pitch=7&fov=105), [rejillas](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626477,-0.573696&heading=302&pitch=7&fov=105) y [Miralles](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626477,-0.573696&heading=90&pitch=7&fov=105). Revisar chaflán, bandas verdes y escaparates. |
| 8 | [Ravalet 10](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626549,-0.573662&heading=24&pitch=7&fov=105) y [salida](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626792,-0.573512&heading=18&pitch=7&fov=105). En diciembre de 2022 se ven bandas claras y bolardos. Se omitió la decoración de temporada. |
| 9 y 10 | [Les Eres hacia la iglesia](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626855,-0.573467&heading=264&pitch=7&fov=105) y [terrazas](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626855,-0.573478&heading=112&pitch=0&fov=105). Comprobar cruces y alineación de las copas. |
| 11 | Volver hacia Constitución y comparar [las farolas de copa](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.624819,-0.575224&heading=194&pitch=0&fov=105) y [la zona de Druni](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625135,-0.575132&heading=11&pitch=0&fov=105). |

La pendiente y los extremos de paño proceden de la malla. El ancho de las aceras, los balcones, las alturas intermedias, los árboles y la ubicación de las luces son estimaciones visuales. Los nombres de comercios corresponden a las imágenes consultadas. En Sant Josep y Les Eres se han tratado los retornos de Ravalet, con tramos pendientes más allá de los cruces.

## Carrer de la Constitució

En Paseo libre pulsa K y después 7. Repite 7 para avanzar o Mayús + 7 para volver. El eje 371 mide 186,91 m. Las vistas de referencia son de junio de 2025 y los enlaces pueden abrir una edición posterior.

| Vista | Qué comparar en Street View |
| --- | --- |
| 1 | [Cabecera](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625360,-0.575051&heading=192&pitch=18&fov=105). Las galerías largas frente al bloque de ventanas claras. |
| 2 | [Número 5](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625144,-0.575120&heading=288&pitch=18&fov=105). Portal, cierre de Plumier y barandillas claras. Enfrente, [di blu y los toldos](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625099,-0.575132&heading=106&pitch=18&fov=105). |
| 3 | [Torre](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.624964,-0.575178&heading=164&pitch=18&fov=105). Chaflán estrecho de piedra y balcones a los lados. |
| 4 | [Bloque de ladrillo](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.624531,-0.575315&heading=329&pitch=18&fov=105). Rótulo rosa y toldos turquesa. Enfrente, [Keca](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.624702,-0.575258&heading=130&pitch=18&fov=105). |
| 5 | [Farmacia Central](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.624405,-0.575350&heading=100&pitch=18&fov=105). Cruz perpendicular al escaparate y baranda horizontal. |
| 6 | [Banco](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.624108,-0.575442&heading=104&pitch=18&fov=105). Banda azul y primera planta con persianas. Revisar también [el paso de peatones](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.624270,-0.575396&heading=288&pitch=18&fov=105) y los balcones curvos. |
| 7 | [Llegada desde el mercado](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.623955,-0.575476&heading=14&pitch=18&fov=105). Comprobar la pendiente y el encuentro con el 24. |

Las posiciones de los huecos, el vuelo de las terrazas y la altura de los dinteles se han estimado sobre la malla. Faltan medidas de los bordillos, los árboles y las luminarias. Los negocios representan la fecha de la foto.

## Sanchis Banús, Sant Roc y Waksman

### Alzados y bajos comerciales

Panoramas de junio de 2025. En Paseo libre la cámara de calle invierte el eje horizontal respecto a la cámara de editor. Usar los números de portal para orientarse. Los enlaces abren la panorámica disponible, que puede cambiar de fecha.

- [Sant Roc](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.624180,-0.576257&heading=76&pitch=14&fov=100) y [final de calle](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.623883,-0.575913&heading=35&pitch=14&fov=100). Comprobar las dos alturas con rejas, las balconeras, el 34 y los escaparates de Payá.
- [Plaza](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.623324,-0.575798&heading=338&pitch=14&fov=100) y [Dos de Maig](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.623324,-0.575798&heading=178&pitch=14&fov=100). Comparar los antepechos de piedra con las barandillas blancas de enfrente. El 3 separa Moda home de Zurich.
- [Doctor Ferran](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.623594,-0.575614&heading=105&pitch=14&fov=100) y [Waksman](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.623774,-0.575430&heading=225&pitch=14&fov=100). Revisar los vuelos sobre el primer piso y las celosías blancas, los ventanucos y las rejillas sobre el pavimento.
- [Mercado](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.623486,-0.575189&heading=101&pitch=14&fov=100) y [bloque del banco](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.623162,-0.574914&heading=70&pitch=14&fov=100). Revisar la entrada granate con macetas, el letrero municipal, las dos bandas verdes del banco y los [balcones de vidrio](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.622964,-0.574753&heading=66&pitch=14&fov=100).

Los rótulos corresponden a la fecha de las imágenes. El mural del centro social está simplificado. Los fondos de terraza y los alzados que tapan árboles o toldos son estimaciones.

En **Paseo libre** pulsa **K** y usa el **6** de la fila superior para avanzar. **Mayús + 6** retrocede. Contrasta los alzados de día. La parada se sitúa en la calle y la panorámica enlazada puede tener otro encuadre.

| Parada | Referencia y comprobación |
|---|---|
| 1 | [Sant Roc](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.624441,-0.576269&heading=118&pitch=7&fov=100) y [Doctor Ochoa](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.624342,-0.576292&heading=246&pitch=7&fov=100). Comprobar el quiebro, las persianas y los balcones. Las fotos de noviembre de 2018 y noviembre de 2013 dejan dudas sobre los locales actuales. |
| 2 | [Final de Sant Roc](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.624018,-0.576154&heading=130&pitch=7&fov=100). Seguir el bloque de ladrillo hacia el [portal 34](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.623829,-0.575855&heading=215&pitch=7&fov=100). |
| 3 | [Plaza](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.623657,-0.575648&heading=258&pitch=7&fov=100). Revisar bandas de piedra, rejas, terrazas, farolas de tres globos y el carro infantil. |
| 4 | [Waksman](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.623612,-0.575304&heading=58&pitch=7&fov=100). Comparar las dos cristaleras inclinadas, el rótulo y el acceso del mercado. Girar hacia el [chaflán de Marañón](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.623820,-0.575511&heading=137&pitch=7&fov=100). |
| 5 | [Pocotú](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.623396,-0.575120&heading=254&pitch=7&fov=100). Entrar por el hueco del murete de ondas y revisar los pinos, el juego y las barandas. |
| 6 | [Centre Social](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.623270,-0.575005&heading=202&pitch=7&fov=100). Comprobar la entrada desde el patio y la posición del rótulo. |
| 7 | [Doctor Ferran](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.623063,-0.575384&heading=80&pitch=7&fov=100). Revisar la marquesina curva y el cerramiento. |
| 8 | [Polivalente desde Waksman](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.623072,-0.574845&heading=238&pitch=7&fov=100). Comprobar los vanos bajos con malla y los marcos blancos. Volver por la [acera de enfrente](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.623270,-0.575005&heading=58&pitch=7&fov=100). |

La [vista aérea](https://www.google.com/maps/@38.62348,-0.57548,19z/data=!3m1!1e3) permite situar los dos recintos de juego. El [Ayuntamiento](https://www.ibi.es/ciudadania/centro-social-polivalente/) identifica el Centre Social Carme Garrigós. Las demás panorámicas consultadas son de junio de 2025. Los enlaces pueden abrir imágenes posteriores. Se conserva la planta horneada, incluidos el frente JC52 y las aristas de las dos entradas del centro. El mercado tiene trece paños propios y el centro social seis. La posición de los vanos, los juegos, las copas, la altura de la cubierta y el dibujo del pavimento son aproximados. Faltan el levantamiento de los desniveles, los detalles del mural y la comprobación de las caras traseras. Los rótulos corresponden a los negocios visibles en las fotos, sin confirmar su actividad posterior.

## Centre de Salut Ibi I y les Hortes

Desde Z13 continuar hacia [Óscar Esplá](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62549,-0.57925&heading=300&pitch=6&fov=100) para contrastar las cuatro persianas y los toldos verdes del bloque salmón. Girar hacia [Sorozábal 11](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62536,-0.57913&heading=140&pitch=7&fov=100) y revisar las rejas del bloque crema frente a las casas bajas. Ambas referencias son de junio de 2025. Los cinco paños PPHD27, 29, 35, 41 y 46 mantienen medidas de huecos estimadas.

En Viernes elige **Paseo libre** con luz diurna. **K** reinicia las paradas, **Z** avanza y **Mayús + Z** vuelve. Usa la primera persona para contrastar las vistas de junio de 2025.

| Vista | Qué revisar |
|---|---|
| Z1 | [Riu de les Caixes](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62568,-0.57725&heading=325&pitch=9). Pórtico de tres huecos, siete peldaños, puerta de vidrio, rampa y bancos. Girar hacia los garajes de enfrente. |
| Z2–Z4 | [Acceso de ambulancias](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6259,-0.57718&heading=270&pitch=9), ventanillas con rejas, acceso posterior y [fachada del parque](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62593,-0.5777&heading=90&pitch=9). |
| Z5 | [Banyeres](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62557,-0.5784&heading=5&pitch=9). Zócalo de ladrillo, barrotes con arco, acera bicolor y paso hacia el pabellón. |
| Z6–Z8 | [Vista aérea](https://www.google.com/maps/@38.6261954,-0.5783252,19z/data=!3m1!1e3). Pérgola, cubierta en estrella, descansos de las gradas y plaza de anillos concéntricos. |
| Z9 | [Camí Vell d’Onil](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62693,-0.57825&heading=154&pitch=9). Probar el acceso entre los pilares y volver hacia la plaza circular. |

| Z10 | [La Palafanga](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62710,-0.57738&heading=180). La parada queda dentro del recinto. Revisar las dos rampas enfrentadas a la mayor y la corona de arbolado. |
| Z11 | [Riu de les Caixes](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62664,-0.57679&heading=270). Atravesar el aparcamiento y la puerta entre cipreses hacia el paseo. |
| Z12 | [Banyeres y la Sarga](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62559,-0.57875&heading=163). Desde la calle, caminar hacia el tobogán, el muelle y los bancos. |
| Z13 | [Acceso occidental](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62554,-0.57916&heading=347). Cruzar la cancela abierta y comprobar las dos isletas del aparcamiento. |
| Z14 | [Pablo Sorozábal](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62592,-0.57958&heading=255). Recorrer hacia Banyeres para revisar persianas, portales y balcones. |

El [centro](https://www.openstreetmap.org/way/167845475) y el [parque](https://www.openstreetmap.org/way/167796150) se identificaron con OpenStreetMap. Los paños PPHS proceden de IbiUrbano. Los vanos, las alturas, los apoyos, las sendas, los pasos y el mobiliario son aproximaciones. El pórtico y el graderío son visuales. La verja, el pabellón y los pilares de la cubierta tienen colisión.

[Turismo de Ibi](https://turismoibi.net/actividad/conoce-los-jardines-urbanos-parque-derramador/) describe el acceso y las plataformas. Las referencias de Street View corresponden a junio de 2025 y a noviembre de 2018 en el acceso occidental. Los enlaces abren la panorámica disponible, que puede cambiar. Se ha distinguido el juego visible en la Sarga, fuera de la verja, de las rampas del parque. Falta confirmar el equipamiento infantil interior oculto por el arbolado. El número de plazas, la ocupación, las especies y las cotas del mobiliario son estimaciones. Los vehículos, juegos y rampas tienen volúmenes de colisión simplificados. Los paños PPHD siguen los aleros de IbiUrbano sin asignar nombres a los locales.

## Sant Vicent y Empedrat

En Viernes elige **Paseo libre**, primera persona y luz diurna. **K** reinicia las secuencias. Pulsa **X** para Sant Vicent o **T** para Empedrat. Repite la tecla para avanzar y usa Mayús con la misma tecla para retroceder.

| Vista | Referencia y comprobación |
|---|---|
| X1–X2 | Desde Mossèn Guillem comprueba el cruce, las dos caras de ladrillo, los [bancos y las fachadas](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62522,-0.57687&heading=130&pitch=9). |
| X3–X4 | Busca la [fuente lateral](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6251,-0.57682&heading=273&pitch=9) y el [arco de madera](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62502,-0.577075&heading=5&pitch=9) con reja a la derecha y pasamanos. |
| X5–X6 | Revisa la [marquesina del teatro](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62514,-0.57691&heading=185&pitch=9) y los [cristales de Castalla](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62485,-0.57732&heading=60&pitch=9). Gira hacia la Foia para ver la hiedra. |
| T1–T3 | [Salida a Manuel Soler](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625795,-0.57577&heading=192), balcones y [esquina con bajo oscuro](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62621,-0.57565&heading=18). |
| T4–T6 | Revisa los cierres, [rosetas y jardineras](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62649,-0.57555&heading=24). |
| T7–T8 | Sigue la pendiente hacia la [salida a la iglesia](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62706,-0.57522&heading=22). Comprueba que no hay bordillos añadidos en E10S y E11S. |

Sant Vicent se cotejó con vistas de junio de 2025 y las fichas municipales del [Teatro Río](https://www.ibi.es/ciudadania/teatro-rio/) y de la [sala de exposiciones de la ermita](https://www.ibi.es/ciudadania/sala-de-exposiciones-ermita-san-vicente/). La entrada del teatro está en PPSV51 y el lateral en PPSV64. La portada de la ermita está en PPSV39, la fuente en PPSV30 y la hiedra en PPSV35. Las alturas sobre la malla, la caja escénica, las cubiertas y el mobiliario son estimaciones visuales. La rampa es decorativa. Faltan la medición del fondo y el parque infantil de la Foia.

El interior de Empedrat se cotejó con vistas de noviembre de 2013. Los códigos PPEM identifican aristas, sin correspondencia postal. Se conservan aleros y huellas. Los huecos, motivos del pavimento y faroles son estimados. No se asignaron negocios actuales a partir de esos panoramas.

## Comparación de aceras y arbolado

Abre Viernes y elige **Paseo libre**. Pulsa **K** y luego **N** para la primera parada. **N** avanza, **Mayús + N** retrocede y **V** cambia la cámara. Si aparece el avatar, pasa a primera persona. Espera a que se cargue el detalle cercano. La ruta de **J** es independiente. Para probar una compilación local recién generada ejecuta `py -3 scripts/web.py --local --open`. El paquete publicado de la versión anterior carece de este recorrido.

| N | Entorno | X, Z en metros | Giro | Qué comparar |
|---|---|---|---|---|
| 1 | Santa Rita | 179, 85 | 51° | Anchura junto a la esquina y copas frente a la plaza |
| 2 | Camí del Cementeri | 906, 246 | 111° | Ensanche entre el bordillo y el seto. Comprobar el hueco del primer árbol |
| 3 | Ourense y Primavera | −389, 1011 | 170° | Curva junto al parque, postes y árboles |
| 4 | Xixona | 171, 480 | 28° | Cuatro árboles al otro lado del paso de peatones |
| 5 | Avinguda de la Província | −537, 641 | 144° | Interrupciones de las aceras, arbolado de la mediana y farolas |
| 6 | Major | 1, −66 | 230° | Plataforma compartida, entrada y miradores del 36 |
| 7 | Joaquín Vilanova | 311, −218 | 157° | Árboles junto a los pasos. Los postes dobles conservan su aproximación previa |

### Fuentes y límites

La [digitalización](../Trollers%20Town/Tools/Cartografia/aceras.py) conserva centros, escalas y píxeles de las imágenes del [PNOA Máxima Actualidad del IGN](https://pnoa.ign.es/web/portal/pnoa-imagen/ortofotos-pnoa-maxima-actualidad). Se usó el [WMS del IGN](https://www.ign.es/wms-inspire/pnoa-ma?SERVICE=WMS&VERSION=1.3.0&REQUEST=GetCapabilities) con OI.OrthoimageCoverage en EPSG 4326 y origen de píxel arriba a la izquierda. OI.MosaicElement fecha los centros de las vistas 2 a 5 en mayo de 2024 y los demás en junio de 2024. Las fotos no se incorporan al juego.

Las doce franjas de las paradas 1 a 5 suman 606,9 m por la media de sus dos bordes. Los huecos bajo sombra, la anchura del bordillo, las losetas y los alcorques son interpretaciones. Se conserva el suelo de colisión, de modo que no se han medido ni modificado escalones físicos. La parada 6 corresponde a la [intervención de Major](IBI-MAJOR.md).

Se anotaron 62 copas y cuatro árboles de [OpenStreetMap](https://www.openstreetmap.org/node/9993746333), nodos 9993746333 a 9993746336, © OpenStreetMap contributors, [ODbL](https://www.openstreetmap.org/copyright). En las inmediaciones de cada posición se retiran los árboles decorativos de hilera y calle a menos de 3 m. Si hay un árbol del modelo base a menos de 2 m se conserva y no se añade otro. Nueve sombras permiten estimar posibles postes en Ourense y la avenida. La posición del pie, el tipo de luminaria y su altura requieren comprobación en tierra.

Los árboles y las farolas del modelo base con colisión siguen presentes. La comparación no acredita el conjunto del municipio. Para trasladar estos obstáculos hacen falta coordenadas verificadas y actualizar las colisiones de cliente y servidor. Una ortofoto antigua o una calle sin nodos de OSM no permite concluir que carezca de farolas o vegetación.

El ensayo `py -3 -B "Trollers Town/Tools/Cartografia/aceras.py"` comprueba la geometría de cada sección y la correspondencia del JSON con las lecturas originales. La opción `--osm archivo.json` regenera el recurso a partir de una extracción de la API de OSM. Para cambiar los nodos de referencia hay que revisar también las coordenadas de control del script.

## Recorrido oeste desde la Palla

En **Paseo libre**, pulsa **O** para avanzar o **Mayús + O** para retroceder. **K** reinicia el índice en el mirador. La secuencia es independiente de J y N. Con luz de día compara las siguientes vistas con Street View.

| O | Zona y referencia | Qué revisar |
|---|---|---|
| 1 | [Mossèn Guillem hacia Sant Vicent](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6253322,-0.5763515&heading=275&pitch=9) | Contraste del rojo con el ladrillo, vuelos bajos, cierres y mirador hacia la plaza |
| 2 | [Entrada desde Sant Vicent](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6253249,-0.5766202&heading=96&pitch=9) | Escaparates de la esquina curva y barandillas de la manzana roja |
| 3 | [Conill desde Sant Vicent](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62547,-0.5765048&heading=24&pitch=7) | Pareja de portones, montantes, ventanales altos y respiraderos |
| 4 | [Curva del Trinquet](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6259038,-0.5762845&heading=24&pitch=7) | Cambio de anchura de las casas, balcones y cierres |
| 5 | [Tramo central](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6262576,-0.5762719&heading=182&pitch=8) | Zócalo gris oscuro y balcones corridos frente a la tapia |
| 6 | [José Nomdedeu](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6265382,-0.5762769&heading=355&pitch=8) | Portal de madera, ménsulas, forja y esquina opuesta |
| 7 | [Hacia Pedro Montagur](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6267256,-0.5762845&heading=3&pitch=7) | Persianas, balcones con macetas, cierre de tijera y remate del tramo |

La vista interior de Mossèn Guillem es de noviembre de 2018. La entrada de Sant Vicent y Conill son de junio de 2025. Los códigos PPGL y PPCN describen aristas del modelo, sin equivalencia postal. Los aleros y las plantas parten de la malla de Ibi. La posición de huecos y las divisiones interiores de cada paño se estiman a partir de las perspectivas disponibles. Las tapias del solar y los desniveles del Trinquet requieren medición aparte. Los negocios y las obras temporales no se deducen de las fotos.

## Recorrido general

**J** avanza. **Mayús + J** retrocede. **K** lleva al mirador norte y reinicia el índice. Desde **K**, pulsa **Mayús + J** una vez para el toldo de la Palla, dos para el bloque azul de Sant Roc o tres para las dos cancelas. La cuarta pulsación lleva al portal 14 de la Palla, la quinta y la sexta a Manuel Soler y la séptima a las ermitas. Desde luz automática, **U** pasa a atardecer y otra pulsación a noche. Los cambios de hora en el paseo son locales.

| Parada | Punto | X este | Z sur | Giro | Inclinación |
|---:|---|---:|---:|---:|---:|
| 1 | 1A · Iglesia de la Transfiguración | 74.88 | -208.24 | 74° | -20° |
| 2 | 1A · Plaça de l’Església | 72.76 | -199.05 | -113° | -7° |
| 3 | 1A · Casal Fester y Sant Antoni | 49.6 | -209.55 | -145° | -14° |
| 4 | 1B · Plaça de les Corts | 19 | -209.6 | 170° | -13° |
| 5 | 1B · Archivo Municipal | 15.85 | -208.97 | 61° | -6° |
| 6 | 1C · Carrer Major | 14.55 | -196.4 | -19° | -6° |
| 7 | 1C · Major 6 | 14.44 | -181.84 | -42° | -8° |
| 8 | Major · Pedro Montagur | 12.18 | -162.04 | -3.56° | -6° |
| 9 | Major · Quatre Cantons | 9.74 | -122.87 | 176.4° | -9° |
| 10 | Major · Maseros y farmacia | 2.84 | -81.5 | 20° | -12° |
| 11 | Major · Farmacia Olivares | 1.05 | -67.31 | 146° | -9° |
| 12 | Major · Inmobiliaria Guillem | -1.88 | -58.56 | 23° | -6° |
| 13 | Major · Boca Pizza | -2.51 | -49.33 | -153° | -18° |
| 14 | La Palla · Pastelería Rico | -4.60 | -25.7 | -127° | -8° |
| 15 | La Palla · Hotel Plata | -15.55 | 16.3 | 23° | -19° |
| 16 | Sant Roc · Hotel Plata | -16.29 | 29.24 | 15° | -18° |
| 17 | Iglesia · Escalinata | 85.82 | -204.03 | 81° | -11° |
| 18 | Les Corts · Los Arge | 19.12 | -210.17 | 170° | -16° |
| 19 | Les Eres · Ayuntamiento | 287.393 | -147.41 | -14.433° | -12° |
| 20 | Les Eres · Ayuntamiento de perfil | 272.56 | -141.934 | 47.266° | -13° |
| 21 | Joaquín Vilanova · Subida | 300.13 | -189.96 | 158° | -6° |
| 22 | Vilanova · La Morenilla | 326.655 | -253.612 | -106° | -6° |
| 23 | Vilanova · Hacia la sierra | 391.34 | -417.37 | 179° | -6° |
| 24 | Juan Carlos I · Inicio | 700 | -105 | -56° | -4° |
| 25 | Juan Carlos I · Este | 585 | -19 | 46° | -7° |
| 26 | Juan Carlos I · Centro | 175 | 257 | 57° | -6° |
| 27 | Juan Carlos I · Rafael Alberti | -88 | 442 | 108° | -5° |
| 28 | Juan Carlos I · Oeste | -245 | 544 | 158° | -5° |
| 29 | San Miguel · Camino | -448.93 | -145.24 | -95° | -14° |
| 30 | San Miguel · Curva | -660.99 | -96.82 | -66.2° | -8° |
| 31 | San Miguel · Explanada | -620 | -155 | -84.12° | -24.59° |
| 32 | San Miguel · Mirador | -627 | -151 | 108° | 3° |
| 33 | Santa Lucía · Subida | 250.1 | -329.94 | -174° | -19° |
| 34 | Santa Lucía · Última rampa | 241.23 | -383.2 | -163° | -20° |
| 35 | Santa Lucía · Atrio | 232 | -404 | -174° | -25° |
| 36 | Santa Lucía · Mirador | 222.7 | -420.12 | -29° | 4° |
| 37 | Manuel Soler · Cancela | 31.03 | -17.28 | 167° | -7° |
| 38 | Manuel Soler · Balcones | 51 | -11.6 | 172° | -17° |
| 39 | La Palla · Portal 14 | -8.7 | -3.3 | -70° | -5° |
| 40 | Sant Roc · Dos cancelas | -24.4 | 76.1 | 87° | -9° |
| 41 | Sant Roc · Bloque azul | -20.1 | 51 | -24° | -18° |
| 42 | La Palla · Toldo y mirador | -8.9 | 24.3 | 83° | -8° |
| 43 | Manuel Soler nº1 · Portal y rellanos | 31 | -16.5 | -167° | -7° |
| 44 | Manuel Soler nº1 · Salón 4º derecha | 31 | -16.5 | -167° | -7° |

## Qué revisar

- **17 y 18**. Camina desde las juntas del pavimento hasta los cinco peldaños. Gira junto al alcorque y comprueba que la nariz de mármol no parpadea. En Los Arge examina desde abajo las guías de las persianas y los nueve arcos. Compara la placa amarilla de día y bajo el foco de noche.
- **19 a 23**. En la sede de les Eres 48 contrasta rótulo, escudo, luces y ventanas con [las fotografías](IBI-AYUNTAMIENTO.md). Rodea la esquina del número 15 de [Vilanova](IBI-VILANOVA.md). Compara ambas caras de La Morenilla. La foto catastral documenta un estado anterior.
- **24 a 28**. Recorre [la avenida](IBI-AVENIDA.md) en ambos sentidos, revisa los cambios de mediana, los pasos junto a Rafael Alberti y los escaparates a distinta cota. Los semáforos que aparecen en la reconstrucción son estáticos.
- **29 a 36**. Camina por los [accesos](IBI-SENDEROS.md). En la curva del 1760, mantén el eje del camino. Revisa la diferencia entre terreno y peldaños junto a cada puerta. En los miradores gira hacia el casco urbano y hacia el otro cerro. Los edificios y las pendientes pueden tapar una ermita. La geometría respeta esa oclusión.

## Detalle y rendimiento

El suelo cercano conserva los límites de cámara de la escena. El perfil de ambos cerros y las dos siluetas comparten una malla en la capa 9, fuera del límite de 285 m de los edificios de WebGL. El plano lejano está a 4.700 m. Fuera del primer kilómetro los hitos conservan la proyección radial de la sierra. Los pies de las dos laderas se prolongan hasta solaparse con el modelo de fondo. La malla de detalle se añade mediante un tramado entre 275 y 207 m, sin sustituir el volumen principal. Los sectores de fachada se activan al acercarse a 320 m de sus límites. El vidrio y las 32 piezas del atlas comparten material y malla. El atlas mantiene 2.048 × 1.024 píxeles, reduciendo el área de las piezas anteriores para dar cabida a las nuevas.

En WebGL usa el [contador opcional](WEB.md). El número de dibujos global también incluye sombras, interfaz y otras capas. Conserva la hora, el encuadre y el tamaño de pantalla en las comparaciones. Las [limitaciones de la reconstrucción](IBI-AUDITORIA-0113.md) se mantienen aunque la comprobación técnica sea satisfactoria.

### Muestra de entrega 0.11.3

Promedios de llamadas de dibujo por fotograma en ventanas de cuatro segundos del mismo navegador. Se comparó la compilación local anterior con el contador habilitado y la revisión pública con `?perfil=1`. Son muestras puntuales bajo carga variable. No miden la tasa sostenida de fotogramas ni garantizan el rendimiento en otro equipo.

| Encuadre | 0.11.2 | 0.11.3 |
| --- | ---: | ---: |
| Menú en movimiento | 377–395 | 341 |
| J1, iglesia | 321–329 | 336 |
| J4, Les Corts | 317 | 325 |
| J32, mirador de San Miguel | Sin muestra | 253 |

La iglesia y Les Corts requieren entre 7 y 15 llamadas medias adicionales según la muestra. Durante el paso a la iglesia se registró un pico de 670. Revisar la superposición de capas durante el salto entre paradas antes de aumentar la densidad de geometría. En J32 aún se distingue la transición de tono entre el pie de Santa Lucía y la ciudad distante. Los edificios y el terreno pueden ocultar las ermitas cuando cortan la visual.
