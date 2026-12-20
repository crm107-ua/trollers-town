# Inspección en Paseo libre · 0.11.3

**J** avanza. **Mayús + J** retrocede. **K** lleva al mirador norte y reinicia el índice. Para empezar por las ermitas, pulsa **K** y luego **Mayús + J**. Desde luz automática, **U** pasa a atardecer y otra pulsación a noche. Los cambios de hora en el paseo son locales.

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
| 14 | La Palla · Pastelería Rico | -2.57 | -26.83 | -127° | -8° |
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
