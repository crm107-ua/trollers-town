# Avenida Juan Carlos I · Ibi

## Plan de revisión en ambos sentidos

De los 5.161 tramos de [la red local](ibi_progress.json), 145 pertenecen a los 39 ejes de «Avinguda de Juan Carlos I». Suman 4.213,53 m de líneas incluyendo vías de servicio, conexiones y sentidos separados. La distancia recorrida de un extremo a otro es menor. Se mantienen los identificadores del callejero y la dirección de cada línea. El punto inicial y final se expresan en metros X/Z con origen en la Palla, este y sur positivos. El JSON conserva latitud, longitud y muestras cada 5 m. Las cotas del [MDT05](IBI-PLAN.md) y el desnivel describen el terreno de referencia. La rasante física de esta avenida sigue siendo la de la escena. El relieve visual de `AvenidaIbi.cs` consulta `Town.Ground` sobre esa superficie.

**Prioridad 1**. Inspeccionar a pie los cruces, entradas y salidas de isletas y pasos, incluidos los viales laterales. **Prioridad 2**. Contrastar las paradas y fachadas próximas. **Prioridad 3**. Revisar la continuidad de medianas, carriles y aceras en los tramos intermedios. El inventario sigue en revisión. Cada tramo hereda las comprobaciones de su grupo, incluso si carece de puntos registrados.

### Evidencia

- [PMUS municipal, ficha inferior de la página 88](https://ibi.es/wp-content/uploads/2024/07/EDICTO_APROBACION_DEFINITIVA_PMUS_-_SEFYCU_37697162.pdf#page=88) documenta vía bidireccional, cuatro o más carriles, mediana, 10 m de calzada, estacionamiento diagonal, pasos y semáforos. Esta sección de referencia varía con los desdoblamientos. La ficha no localiza cada semáforo. El [boletín municipal, página 9](https://ibi.es/wp-content/uploads/2024/07/masibi4.pdf#page=9) documenta la retirada de semáforos en Cid/Waksman y Doctor Ferran/Xixona. El [PMUS, página 120](https://ibi.es/wp-content/uploads/2024/07/EDICTO_APROBACION_DEFINITIVA_PMUS_-_SEFYCU_37697162.pdf#page=120) y la [foto de Catastro del 61](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1177301YH1717N) permiten identificar un cruce semaforizado en Rafael Alberti y Reis Catòlics. El paso P1 lleva bandas rojas y blancas, dos báculos curvos y dos postes bajos. Las ópticas son estáticas. Queda por contrastar la posición actual de los soportes y los demás cruces.
- [Ortofoto de máxima actualidad de PNOA, IGN/CNIG](https://www.ign.es/wms-inspire/pnoa-ma?SERVICE=WMS&REQUEST=GetCapabilities), revisada el 20-12-2026. Capa `OI.OrthoimageCoverage`, WMS 1.1.1, EPSG:4326. Se han medido visualmente las isletas, los separadores y los pasos P1–P10. La copa de los árboles cubre parte de la pintura. Anchuras y colores son estimaciones visuales. Se conservan las texturas del juego.
- [OpenStreetMap y sus colaboradores](https://www.openstreetmap.org/copyright), ODbL. [POI y metodología](IBI-POIS.md). Los 16 nodos de paso y sus paneles, 4 ceda el paso y 3 señales de autobús a menos de 8 m del eje figuran en `Senales.json`. Se conservan las franjas existentes. Cada candidato se anota una sola vez en el tramo de la avenida más próximo. La distancia y el lado orientan la inspección. No demuestran portal, nombre comercial vigente ni acceso. Un guion indica falta de observaciones en la fuente.
- Los dibujos del pavimento y las isletas se revisan también en pendiente, a nivel del jugador y en ambas direcciones. Contrastar anchos de acera, vados, letreros y sentido de circulación en campo antes de dar un tramo por verificado.

### Geometría y controles

[La capa visual de la avenida](../Trollers%20Town/Assets/Trollers/Runtime/AvenidaIbi.cs) comparte la malla de detalle y su material. Añade 27 separadores entre carriles, ocho isletas en las glorietas y cabeceras, cuatro marcas de ceda el paso, cuatro flechas y diez pasos. Los bordillos alcanzan 10,8 cm, se recortan en los ramales y reciben una muestra del suelo cada 2,8 m como máximo. Las franjas están 12 mm sobre el pavimento y se subdividen al detectar quiebros. Se conservan el asfalto, la línea discontinua, los pasos occidentales y la colisión existentes.

La comprobación en planta cruza las huellas de las 27 medianas, 8 isletas, 10 pasos y 4 marcas de ceda el paso con la geometría de Catastro del juego. En los 49 polígonos, la distancia mínima a fachada supera 3,7 m. Los cuatro postes también quedan a más de 3,7 m de las fachadas. Esta prueba geométrica deja pendiente el contraste visual de la rasante, los biseles y la pintura.

### Pasos transversales adicionales, medidos en la ortofoto

Paso | Centro X/Z | Ancho cubierto entre márgenes (m)
---|---|---:
P1 | -72.5/436 | 19
P2 | 54.5/342 | 20
P3 | 131.5/287 | 19
P4 | 212.2/229 | 19
P5 | 293/170.8 | 19
P6 | 355.8/124 | 10.6
P7 | 423.6/86.6 | 10.4
P8 | 489/37 | 20
P9 | 524/12 | 20
P10 | 681/-98 | 10.6

### Lectura de las tablas

El segundo campo enlaza al eje OSM. En «enlaces» figuran los números de eje local de cada cruce, incluidos los ramales de la propia avenida. Los nombres se conservan cuando están disponibles. Los POI se ordenan en el sentido de la línea. I/D se refieren a la izquierda o derecha al avanzar. Cada número entre paréntesis indica separación perpendicular o al extremo, en metros. Las marcas P1–P10 pueden cruzar varias líneas.



## A · CV-806 y glorieta oeste

Tramo | OSM | X/Z inicio → fin | Long. m | Cotas m | Δ m | % | Enlaces | POI y señales | Prioridad
---|---|---|---:|---|---:|---:|---|---|---:
24-0661-01 | [474938577](https://www.openstreetmap.org/way/474938577) | -697.55/456.28 → -662.55/454.06 | 35.07 | 709.98 → 710.99 | 1.0 | 2.86 | 1047 + 1048 | I information (3.1), · crossing (0.0), crossing #4687900270 | 1
24-0640-02 | [474938555](https://www.openstreetmap.org/way/474938555) | -661.89/445.89 → -697.10/446.42 | 35.35 | 711.04 → 710.01 | -1.03 | -2.91 | 1046 + 1048 | · crossing (0.0), crossing #4687900214, give_way #14210483837 | 1
24-0661-02 | [474938577](https://www.openstreetmap.org/way/474938577) | -662.55/454.06 → -627.57/452.65 | 35.07 | 710.99 → 711.99 | 1.01 | 2.87 | 743 + 1044 | D information (5.3), I information (3.5), · crossing (0.0), crossing #6357801187 | 1
24-0640-01 | [474938555](https://www.openstreetmap.org/way/474938555) | -626.72/442.40 → -661.89/445.89 | 35.35 | 712.0 → 711.04 | -0.96 | -2.73 | 743 + 1043 | · crossing (18.9), · crossing (0.0), crossing #6357801188 | 1

## B · Acceso entre glorietas

Tramo | OSM | X/Z inicio → fin | Long. m | Cotas m | Δ m | % | Enlaces | POI y señales | Prioridad
---|---|---|---:|---|---:|---:|---|---|---:
9-0744-01 | [679010157](https://www.openstreetmap.org/way/679010157) | -610.60/460.72 → -557.96/476.01 | 54.9 | 712.01 → 712.93 | 0.92 | 1.68 | 1044 + 1045 | · crossing (0.0), I information (3.0), D information (3.8), crossing #6357801189 | 1
9-0745-03 | [679010158](https://www.openstreetmap.org/way/679010158) | -551.35/469.23 → -602.65/452.29 | 54.23 | 713.0 → 712.49 | -0.51 | -0.94 | 1043 + 1045 | D crossing (33.3), · crossing (0.0), crossing #6357800983 | 1
9-0744-02 | [679010157](https://www.openstreetmap.org/way/679010157) | -557.96/476.01 → -504.81/489.72 | 54.9 | 712.93 → 713.0 | 0.07 | 0.13 | — | — | 3
9-0745-02 | [679010158](https://www.openstreetmap.org/way/679010158) | -498.82/482.70 → -551.35/469.23 | 54.23 | 713.03 → 713.0 | -0.03 | -0.05 | — | — | 3
9-0744-03 | [679010157](https://www.openstreetmap.org/way/679010157) | -504.81/489.72 → -451.65/503.43 | 54.9 | 713.0 → 712.98 | -0.02 | -0.03 | 1035 + 1036 | · crossing (0.0), I information (4.1), · crossing (18.8), · crossing (24.5), crossing #14210483834 | 1
9-0745-01 | [679010158](https://www.openstreetmap.org/way/679010158) | -446.29/496.16 → -498.82/482.70 | 54.23 | 713.01 → 713.03 | 0.02 | 0.04 | 1033 + 1035 | D information (4.1), · crossing (0.0), crossing #14210483835 | 1

## C · Los Claveles y 25 de Novembre

Tramo | OSM | X/Z inicio → fin | Long. m | Cotas m | Δ m | % | Enlaces | POI y señales | Prioridad
---|---|---|---:|---|---:|---:|---|---|---:
9-0037-01 | [167527625](https://www.openstreetmap.org/way/167527625) | -422.32/510.59 → -403.61/514.90 | 19.2 | 713.0 → 713.64 | 0.64 | 3.32 | 32 + 1034, 526 | D information (3.8), · crossing (0.0) | 1
9-0044-05 | [167529028](https://www.openstreetmap.org/way/167529028) | -401.67/507.79 → -420.78/503.32 | 19.63 | 713.7 → 713.0 | -0.7 | -3.58 | 526, 1033 + 1034 | D crossing (25.7), I information (3.1) | 1
9-0037-02 | [167527625](https://www.openstreetmap.org/way/167527625) | -403.61/514.90 → -367.56/523.41 | 37.04 | 713.64 → 714.17 | 0.53 | 1.43 | 526, 528 | D Ibi - Los Claveles (2.7), crossing #14021159803 | 1
9-0044-04 | [167529028](https://www.openstreetmap.org/way/167529028) | -338.40/522.21 → -401.67/507.79 | 64.89 | 715.0 → 713.7 | -1.3 | -2.0 | 526 | D Avenida Juan Carlos I, 74 (7.7), · crossing (0.0), crossing #14021159802 | 1
9-0037-03 | [167527625](https://www.openstreetmap.org/way/167527625) | -367.56/523.41 → -309.12/537.85 | 60.2 | 714.17 → 715.29 | 1.12 | 1.87 | 528, 527 | — | 1
9-0044-03 | [167529028](https://www.openstreetmap.org/way/167529028) | -275.02/536.09 → -338.40/522.21 | 64.89 | 716.0 → 715.0 | -1.0 | -1.54 | 462 Carrer de José Cremades Mompó | D crossing (8.5), D Vitaldent (6.2) | 1
9-0037-04 | [167527625](https://www.openstreetmap.org/way/167527625) | -309.12/537.85 → -260.36/544.98 | 49.43 | 715.29 → 716.0 | 0.71 | 1.44 | 527 | — | 1
9-0044-02 | [167529028](https://www.openstreetmap.org/way/167529028) | -215.40/529.62 → -275.02/536.09 | 60.88 | 716.0 → 716.0 | -0.0 | -0.01 | 821, 462 Carrer de José Cremades Mompó | D Telepizza (11.2), · crossing (0.0), crossing #4687900302, crossing #8892876112 | 1
9-0037-05 | [167527625](https://www.openstreetmap.org/way/167527625) | -260.36/544.98 → -212.27/536.83 | 49.43 | 716.0 → 716.0 | 0.0 | 0.0 | 821 | · crossing (0.0), D Plaça de Nostra Senyora de Lourdes (25.7), D Església de Santiago Apòstol (22.0), crossing #2537279377 | 1
9-0044-01 | [167529028](https://www.openstreetmap.org/way/167529028) | -189.86/519.82 → -215.40/529.62 | 27.36 | 716.0 → 716.0 | 0.0 | 0.01 | 45 + 1038, 821 | I information (3.7), D information (6.6), · crossing (0.0) | 1
8-0037-06 | [167527625](https://www.openstreetmap.org/way/167527625) | -212.27/536.83 → -186.33/529.01 | 27.14 | 716.0 → 715.83 | -0.17 | -0.62 | 821, 1038 + 1039 | · crossing (0.0), · information (15.1), · crossing (19.4), · crossing (21.6), give_way #1789177496, crossing #8892876113 | 1

## D · Reis Catòlics y la Tartana

Tramo | OSM | X/Z inicio → fin | Long. m | Cotas m | Δ m | % | Enlaces | POI y señales | Prioridad
---|---|---|---:|---|---:|---:|---|---|---:
8-0651-01 | [474938566](https://www.openstreetmap.org/way/474938566) | -139.17/484.27 → -174.25/508.66 | 42.73 | 716.09 → 715.99 | -0.1 | -0.23 | 461 + 571 + 823 + 825, 45 + 1042 | D crossing (21.1), D Plaça del 25 de Novembre (16.3), crossing #3849221558, give_way #14210483829, give_way #14210483830 | 1
8-0571-01 | [381755370](https://www.openstreetmap.org/way/381755370) | -165.77/517.20 → -164.13/514.75 | 2.95 | 715.42 → 715.6 | 0.18 | 5.98 | 1041 + 1042, 46 | · information (16.5) | 1
8-0046-01 | [167529031](https://www.openstreetmap.org/way/167529031) | -164.13/514.75 → -134.29/491.61 | 37.78 | 715.6 → 716.0 | 0.4 | 1.06 | 571, 825 | · crossing (0.0), crossing #8892970725 | 1
8-0571-02 | [381755370](https://www.openstreetmap.org/way/381755370) | -164.13/514.75 → -139.17/484.27 | 39.56 | 715.6 → 716.09 | 0.49 | 1.24 | 46, 461 + 651 + 823 + 825 | — | 1
8-0461-09 | [236373193](https://www.openstreetmap.org/way/236373193) | -125.04/475.05 → -139.17/484.27 | 16.87 | 716.12 → 716.09 | -0.03 | -0.17 | 473, 571 + 651 + 823 + 825 | · crossing (0.0) | 1
8-0046-02 | [167529031](https://www.openstreetmap.org/way/167529031) | -134.29/491.61 → -104.72/470.64 | 36.25 | 716.0 → 717.0 | 1.0 | 2.76 | 825 | D Edificio El Teix (20.3) | 1
8-0566-08 | [381753895](https://www.openstreetmap.org/way/381753895) | -124.56/467.07 → -132.80/473.26 | 10.31 | 716.52 → 716.1 | -0.42 | -4.12 | 822, 473 | · crossing (12.4) | 1
8-0461-08 | [236373193](https://www.openstreetmap.org/way/236373193) | -80.65/442.84 → -125.04/475.05 | 54.84 | 718.01 → 716.12 | -1.89 | -3.45 | 569 + 570, 473 | — | 1
8-0566-07 | [381753895](https://www.openstreetmap.org/way/381753895) | -84.90/437.31 → -124.56/467.07 | 49.58 | 718.05 → 716.52 | -1.53 | -3.1 | 569 + 1090 Carrer dels Reis Catòlics, 822 | — | 1
8-0046-03 | [167529031](https://www.openstreetmap.org/way/167529031) | -104.72/470.64 → -75.14/449.68 | 36.25 | 717.0 → 718.01 | 1.01 | 2.79 | 249 Carrer de Rafael Alberti + 570 | — | 1
8-0566-06 | [381753895](https://www.openstreetmap.org/way/381753895) | -77.11/431.50 → -84.90/437.31 | 9.72 | 718.57 → 718.05 | -0.52 | -5.31 | 826, 569 + 1090 Carrer dels Reis Catòlics | — | 1
8-0569-01 | [381755202](https://www.openstreetmap.org/way/381755202) | -80.65/442.84 → -84.90/437.31 | 6.97 | 718.01 → 718.05 | 0.04 | 0.62 | 461 + 570, 566 + 1090 Carrer dels Reis Catòlics | — | 1
8-0461-07 | [236373193](https://www.openstreetmap.org/way/236373193) | -72.79/437.18 → -80.65/442.84 | 9.69 | 718.48 → 718.01 | -0.47 | -4.81 | 826, 569 + 570 | — | 1
8-0570-01 | [381755203](https://www.openstreetmap.org/way/381755203) | -75.14/449.68 → -80.65/442.84 | 8.78 | 718.01 → 718.01 | -0.0 | -0.0 | 46 + 249 Carrer de Rafael Alberti, 461 + 569 | — | 1
8-0566-05 | [381753895](https://www.openstreetmap.org/way/381753895) | -41.80/405.44 → -77.11/431.50 | 43.89 | 720.38 → 718.57 | -1.81 | -4.13 | 826 | D al gusto (30.0), P1 | 1
8-0046-04 | [167529031](https://www.openstreetmap.org/way/167529031) | -75.14/449.68 → -67.37/443.87 | 9.7 | 718.01 → 718.56 | 0.55 | 5.62 | 249 Carrer de Rafael Alberti + 570, 826 | — | 1
8-0461-06 | [236373193](https://www.openstreetmap.org/way/236373193) | -36.89/411.39 → -72.79/437.18 | 44.21 | 720.42 → 718.48 | -1.94 | -4.39 | 826 | P1 | 1
8-0046-05 | [167529031](https://www.openstreetmap.org/way/167529031) | -67.37/443.87 → -35.02/419.74 | 40.36 | 718.56 → 720.39 | 1.84 | 4.55 | 826 | P1 | 1
8-0566-04 | [381753895](https://www.openstreetmap.org/way/381753895) | -6.46/379.42 → -41.80/405.44 | 43.89 | 722.16 → 720.38 | -1.78 | -4.05 | — | — | 3
8-0461-05 | [236373193](https://www.openstreetmap.org/way/236373193) | -1.09/385.45 → -36.89/411.39 | 44.21 | 722.17 → 720.42 | -1.75 | -3.96 | 568 | — | 3
8-0046-06 | [167529031](https://www.openstreetmap.org/way/167529031) | -35.02/419.74 → -2.68/395.60 | 40.36 | 720.39 → 722.02 | 1.62 | 4.02 | 263 Carrer de Santa Anna + 568 | — | 1
8-0566-03 | [381753895](https://www.openstreetmap.org/way/381753895) | 29.30/353.98 → -6.46/379.42 | 43.89 | 724.34 → 722.16 | -2.18 | -4.98 | 464 Carrer del Salvador | — | 1
8-0046-07 | [167529031](https://www.openstreetmap.org/way/167529031) | -2.68/395.60 → 32.76/370.74 | 43.29 | 722.02 → 724.11 | 2.1 | 4.84 | 263 Carrer de Santa Anna + 568, 252 Carrer de Sant Jaume + 567 | — | 1
8-0568-01 | [381754943](https://www.openstreetmap.org/way/381754943) | -2.68/395.60 → -1.09/385.45 | 10.27 | 722.02 → 722.17 | 0.15 | 1.49 | 46 + 263 Carrer de Santa Anna, 461 | — | 1
8-0461-04 | [236373193](https://www.openstreetmap.org/way/236373193) | 22.83/367.80 → -1.09/385.45 | 29.73 | 723.87 → 722.17 | -1.7 | -5.71 | 567, 568 | — | 3
8-0461-03 | [236373193](https://www.openstreetmap.org/way/236373193) | 34.06/359.52 → 22.83/367.80 | 13.95 | 724.54 → 723.87 | -0.67 | -4.81 | 464 Carrer del Salvador, 567 | — | 1
8-0567-01 | [381754832](https://www.openstreetmap.org/way/381754832) | 22.83/367.80 → 32.76/370.74 | 10.36 | 723.87 → 724.11 | 0.24 | 2.35 | 461, 46 + 252 Carrer de Sant Jaume | — | 1
8-0566-02 | [381753895](https://www.openstreetmap.org/way/381753895) | 50.83/339.72 → 29.30/353.98 | 25.82 | 725.91 → 724.34 | -1.57 | -6.07 | 827, 464 Carrer del Salvador | — | 1
8-0046-08 | [167529031](https://www.openstreetmap.org/way/167529031) | 32.76/370.74 → 59.04/350.66 | 33.08 | 724.11 → 725.99 | 1.88 | 5.68 | 252 Carrer de Sant Jaume + 567, 827 | — | 1
8-0461-02 | [236373193](https://www.openstreetmap.org/way/236373193) | 53.74/343.60 → 34.06/359.52 | 25.31 | 725.94 → 724.54 | -1.4 | -5.53 | 827, 464 Carrer del Salvador | — | 1

## E · Doctor Ferran, Xixona, Waksman y Cid

Tramo | OSM | X/Z inicio → fin | Long. m | Cotas m | Δ m | % | Enlaces | POI y señales | Prioridad
---|---|---|---:|---|---:|---:|---|---|---:
8-0566-01 | [381753895](https://www.openstreetmap.org/way/381753895) | 56.04/336.27 → 50.83/339.72 | 6.25 | 726.06 → 725.91 | -0.15 | -2.42 | 806, 827 | P2 | 1
8-0461-01 | [236373193](https://www.openstreetmap.org/way/236373193) | 57.82/340.38 → 53.74/343.60 | 5.2 | 726.08 → 725.94 | -0.14 | -2.69 | 47 + 806, 827 | P2 | 1
8-0806-02 | [898592746](https://www.openstreetmap.org/way/898592746) | 66.49/327.27 → 56.04/336.27 | 14.69 | 726.96 → 726.06 | -0.9 | -6.12 | 494 Carrer del Doctor Ferran, 566 | D Plaça de la Tartana (21.9) | 1
8-0806-03 | [898592746](https://www.openstreetmap.org/way/898592746) | 56.04/336.27 → 57.82/340.38 | 4.52 | 726.06 → 726.08 | 0.02 | 0.35 | 566, 47 + 461 | — | 3
8-0047-01 | [167529032](https://www.openstreetmap.org/way/167529032) | 57.82/340.38 → 65.43/344.53 | 9.37 | 726.08 → 726.12 | 0.04 | 0.46 | 461 + 806, 46 | — | 3
8-0046-09 | [167529031](https://www.openstreetmap.org/way/167529031) | 59.04/350.66 → 65.43/344.53 | 8.86 | 725.99 → 726.12 | 0.13 | 1.47 | 827, 47 | P2 | 1
8-0047-02 | [167529032](https://www.openstreetmap.org/way/167529032) | 65.43/344.53 → 66.51/344.30 | 1.1 | 726.12 → 726.2 | 0.08 | 7.49 | 46, 243 Carrer de Xixona | — | 1
8-0806-01 | [898592746](https://www.openstreetmap.org/way/898592746) | 110.94/295.21 → 66.49/327.27 | 55.48 | 729.98 → 726.96 | -3.02 | -5.44 | 805, 494 Carrer del Doctor Ferran | D Polivalente (33.3) | 1
8-0047-03 | [167529032](https://www.openstreetmap.org/way/167529032) | 66.51/344.30 → 92.59/320.73 | 35.33 | 726.2 → 728.51 | 2.3 | 6.51 | 243 Carrer de Xixona | — | 1
8-0047-04 | [167529032](https://www.openstreetmap.org/way/167529032) | 92.59/320.73 → 123.04/303.32 | 35.33 | 728.51 → 730.15 | 1.64 | 4.64 | 250 Carrer del Cid | — | 1
8-0805-02 | [898592745](https://www.openstreetmap.org/way/898592745) | 115.57/290.60 → 110.94/295.21 | 6.53 | 730.04 → 729.98 | -0.06 | -0.93 | 370 Carrer de Waksman, 806 | — | 1
8-0805-01 | [898592745](https://www.openstreetmap.org/way/898592745) | 121.09/288.81 → 115.57/290.60 | 5.96 | 730.36 → 730.04 | -0.31 | -5.28 | 562 + 1053, 370 Carrer de Waksman | — | 1
8-0562-03 | [381160706](https://www.openstreetmap.org/way/381160706) | 128.04/282.42 → 121.09/288.81 | 9.46 | 730.97 → 730.36 | -0.61 | -6.46 | 828, 805 + 1053 | — | 1
8-1053-01 | [1442913371](https://www.openstreetmap.org/way/1442913371) | 127.17/291.13 → 121.09/288.81 | 6.51 | 730.79 → 730.36 | -0.43 | -6.68 | 547 + 804, 562 + 805 | — | 3
8-0047-05 | [167529032](https://www.openstreetmap.org/way/167529032) | 123.04/303.32 → 129.03/296.90 | 9.18 | 730.15 → 730.76 | 0.61 | 6.65 | 250 Carrer del Cid, 804 + 1011 | — | 1
8-0804-01 | [898592744](https://www.openstreetmap.org/way/898592744) | 129.03/296.90 → 127.17/291.13 | 6.11 | 730.76 → 730.79 | 0.04 | 0.58 | 47 + 1011, 547 + 1053 | — | 3

## F · Doctor Fleming y Santa Rita

Tramo | OSM | X/Z inicio → fin | Long. m | Cotas m | Δ m | % | Enlaces | POI y señales | Prioridad
---|---|---|---:|---|---:|---:|---|---|---:
8-0547-16 | [381156360](https://www.openstreetmap.org/way/381156360) | 131.80/287.96 → 127.17/291.13 | 5.61 | 731.0 → 730.79 | -0.21 | -3.78 | 828, 804 + 1053 | — | 1
8-0562-02 | [381160706](https://www.openstreetmap.org/way/381160706) | 161.96/257.38 → 128.04/282.42 | 42.16 | 733.14 → 730.97 | -2.17 | -5.16 | 563, 828 | P3 | 1
8-1011-01 | [1431975946](https://www.openstreetmap.org/way/1431975946) | 129.03/296.90 → 135.76/293.81 | 7.41 | 730.76 → 731.0 | 0.24 | 3.28 | 47 + 804, 828 | — | 1
8-0547-15 | [381156360](https://www.openstreetmap.org/way/381156360) | 172.31/258.50 → 131.80/287.96 | 50.09 | 733.56 → 731.0 | -2.56 | -5.11 | 563, 828 | P3 | 1
8-1011-02 | [1431975946](https://www.openstreetmap.org/way/1431975946) | 135.76/293.81 → 181.14/261.16 | 55.91 | 731.0 → 733.97 | 2.97 | 5.31 | 828, 255 | P3 | 1
8-0562-01 | [381160706](https://www.openstreetmap.org/way/381160706) | 170.34/251.19 → 161.96/257.38 | 10.42 | 733.81 → 733.14 | -0.66 | -6.36 | 555 + 561 Carrer del Doctor Fleming, 563 | — | 1
8-0563-01 | [381160799](https://www.openstreetmap.org/way/381160799) | 172.31/258.50 → 161.96/257.38 | 10.41 | 733.56 → 733.14 | -0.42 | -4.03 | 547, 562 | — | 3
8-0555-04 | [381159603](https://www.openstreetmap.org/way/381159603) | 209.03/223.11 → 170.34/251.19 | 47.81 | 736.33 → 733.81 | -2.52 | -5.28 | 829, 561 Carrer del Doctor Fleming + 562 | D Avenida Juan Carlos I, 46 (5.8), bus_stop #9114080298, P4 | 1
8-0547-14 | [381156360](https://www.openstreetmap.org/way/381156360) | 213.20/228.66 → 172.31/258.50 | 50.62 | 736.54 → 733.56 | -2.97 | -5.87 | 829, 563 | P4 | 1
8-1011-03 | [1431975946](https://www.openstreetmap.org/way/1431975946) | 181.14/261.16 → 184.41/258.90 | 3.98 | 733.97 → 734.03 | 0.06 | 1.57 | 255, 201 | D Ibi, Av. Joan Carles I 37 (7.4), bus_stop #13162088875 | 1
8-0201-01 | [167656646](https://www.openstreetmap.org/way/167656646) | 184.41/258.90 → 200.04/248.10 | 19.0 | 734.03 → 735.07 | 1.04 | 5.49 | 1011, 256 | D Avenida Juan Carlos I, 39 (7.7), bus_stop #6283676505 | 1
7-0201-02 | [167656646](https://www.openstreetmap.org/way/167656646) | 200.04/248.10 → 217.83/234.83 | 22.19 | 735.07 → 736.55 | 1.48 | 6.65 | 256, 829 | P4 | 1
7-0555-03 | [381159603](https://www.openstreetmap.org/way/381159603) | 215.67/218.11 → 209.03/223.11 | 8.31 | 736.86 → 736.33 | -0.54 | -6.44 | 373 Carrer de Ramón y Cajal, 829 | — | 1
7-0547-13 | [381156360](https://www.openstreetmap.org/way/381156360) | 221.44/222.42 → 213.20/228.66 | 10.34 | 736.99 → 736.54 | -0.45 | -4.38 | 373 Carrer de Ramón y Cajal, 829 | — | 1
7-0555-02 | [381159603](https://www.openstreetmap.org/way/381159603) | 245.13/197.00 → 215.67/218.11 | 36.24 | 738.86 → 736.86 | -1.99 | -5.49 | 373 Carrer de Ramón y Cajal | — | 1
7-0201-03 | [167656646](https://www.openstreetmap.org/way/167656646) | 217.83/234.83 → 223.28/230.77 | 6.8 | 736.55 → 736.96 | 0.41 | 6.0 | 829, 210 Carrer de Joan Fuster | — | 1
7-0547-12 | [381156360](https://www.openstreetmap.org/way/381156360) | 253.23/200.08 → 221.44/222.42 | 38.85 | 739.0 → 736.99 | -2.01 | -5.18 | 373 Carrer de Ramón y Cajal | — | 1
7-0201-04 | [167656646](https://www.openstreetmap.org/way/167656646) | 223.28/230.77 → 249.56/211.70 | 32.47 | 736.96 → 738.6 | 1.64 | 5.06 | 210 Carrer de Joan Fuster, 221 | — | 1
6-0555-01 | [381159603](https://www.openstreetmap.org/way/381159603) | 274.55/175.83 → 245.13/197.00 | 36.24 | 740.87 → 738.86 | -2.02 | -5.56 | 545 Carrer de Santa Rita + 559 | — | 1
6-0201-05 | [167656646](https://www.openstreetmap.org/way/167656646) | 249.56/211.70 → 288.45/183.43 | 48.08 | 738.6 → 740.99 | 2.39 | 4.98 | 221, 216 Carrer de Ramon Berenguer + 556 | — | 1
6-0547-11 | [381156360](https://www.openstreetmap.org/way/381156360) | 284.88/177.56 → 253.23/200.08 | 38.85 | 741.0 → 739.0 | -2.0 | -5.14 | 365 Carrer de Santa Rita + 556 | — | 1
6-0559-11 | [381160066](https://www.openstreetmap.org/way/381160066) | 284.88/168.70 → 274.55/175.83 | 12.55 | 741.0 → 740.87 | -0.13 | -1.05 | 365 Carrer de Santa Rita, 545 Carrer de Santa Rita + 555 | — | 1
6-0547-10 | [381156360](https://www.openstreetmap.org/way/381156360) | 293.92/171.45 → 284.88/177.56 | 10.91 | 741.01 → 741.0 | -0.01 | -0.06 | 830, 365 Carrer de Santa Rita + 556 | P5 | 1
6-0556-01 | [381159982](https://www.openstreetmap.org/way/381159982) | 288.45/183.43 → 284.88/177.56 | 6.87 | 740.99 → 741.0 | 0.01 | 0.11 | 201 + 216 Carrer de Ramon Berenguer, 365 Carrer de Santa Rita + 547 | — | 1
6-0559-10 | [381160066](https://www.openstreetmap.org/way/381160066) | 289.72/165.34 → 284.88/168.70 | 5.89 | 741.04 → 741.0 | -0.04 | -0.71 | 830, 365 Carrer de Santa Rita | P5 | 1
6-0201-06 | [167656646](https://www.openstreetmap.org/way/167656646) | 288.45/183.43 → 297.81/177.12 | 11.29 | 740.99 → 741.14 | 0.15 | 1.35 | 216 Carrer de Ramon Berenguer + 556, 830 | P5 | 1

## G · Plaça de Bous y Gran Capità

Tramo | OSM | X/Z inicio → fin | Long. m | Cotas m | Δ m | % | Enlaces | POI y señales | Prioridad
---|---|---|---:|---|---:|---:|---|---|---:
6-0559-09 | [381160066](https://www.openstreetmap.org/way/381160066) | 318.69/145.31 → 289.72/165.34 | 35.23 | 742.3 → 741.04 | -1.25 | -3.56 | 830 | D green (24.5) | 1
6-0547-09 | [381156360](https://www.openstreetmap.org/way/381156360) | 322.79/151.50 → 293.92/171.45 | 35.09 | 742.14 → 741.01 | -1.13 | -3.23 | 830 | — | 1
6-0201-07 | [167656646](https://www.openstreetmap.org/way/167656646) | 297.81/177.12 → 330.49/155.05 | 39.43 | 741.14 → 742.54 | 1.39 | 3.54 | 830, 544 Passatge Casa Eleuteria | — | 1
6-0559-08 | [381160066](https://www.openstreetmap.org/way/381160066) | 347.67/125.27 → 318.69/145.31 | 35.23 | 743.38 → 742.3 | -1.08 | -3.06 | 366 Carrer Plaça de Bous | — | 1
6-0547-08 | [381156360](https://www.openstreetmap.org/way/381156360) | 351.66/131.56 → 322.79/151.50 | 35.09 | 743.32 → 742.14 | -1.18 | -3.36 | 366 Carrer Plaça de Bous + 557 | — | 1
6-0201-08 | [167656646](https://www.openstreetmap.org/way/167656646) | 330.49/155.05 → 355.43/137.49 | 30.5 | 742.54 → 743.36 | 0.82 | 2.68 | 544 Passatge Casa Eleuteria, 223 Carrer de Felip II + 557 | — | 1
6-0559-07 | [381160066](https://www.openstreetmap.org/way/381160066) | 354.49/120.91 → 347.67/125.27 | 8.1 | 743.9 → 743.38 | -0.52 | -6.47 | 831, 366 Carrer Plaça de Bous | P6 | 1
6-0547-07 | [381156360](https://www.openstreetmap.org/way/381156360) | 358.53/127.23 → 351.66/131.56 | 8.12 | 743.9 → 743.32 | -0.59 | -7.22 | 831, 366 Carrer Plaça de Bous + 557 | P6 | 1
6-0557-01 | [381159983](https://www.openstreetmap.org/way/381159983) | 351.66/131.56 → 355.43/137.49 | 7.03 | 743.32 → 743.36 | 0.04 | 0.53 | 366 Carrer Plaça de Bous + 547, 201 + 223 Carrer de Felip II | — | 1
6-0559-06 | [381160066](https://www.openstreetmap.org/way/381160066) | 386.02/99.09 → 354.49/120.91 | 38.35 | 744.99 → 743.9 | -1.09 | -2.85 | 831 | — | 1
6-0201-09 | [167656646](https://www.openstreetmap.org/way/167656646) | 355.43/137.49 → 362.21/133.01 | 8.13 | 743.36 → 743.87 | 0.51 | 6.32 | 223 Carrer de Felip II + 557, 831 | — | 1
6-0547-06 | [381156360](https://www.openstreetmap.org/way/381156360) | 386.63/107.94 → 358.53/127.23 | 34.08 | 744.85 → 743.9 | -0.95 | -2.77 | 831 | — | 1
6-0201-10 | [167656646](https://www.openstreetmap.org/way/167656646) | 362.21/133.01 → 390.70/114.20 | 34.14 | 743.87 → 744.87 | 1.0 | 2.92 | 831 | — | 1
6-0559-05 | [381160066](https://www.openstreetmap.org/way/381160066) | 417.41/77.06 → 386.02/99.09 | 38.35 | 745.84 → 744.99 | -0.85 | -2.22 | 832 | D Edificio la mecánica (21.9) | 1
6-0547-05 | [381156360](https://www.openstreetmap.org/way/381156360) | 414.73/88.65 → 386.63/107.94 | 34.08 | 745.98 → 744.85 | -1.13 | -3.31 | 558 | — | 3
6-0201-11 | [167656646](https://www.openstreetmap.org/way/167656646) | 390.70/114.20 → 419.19/95.39 | 34.14 | 744.87 → 745.98 | 1.11 | 3.25 | 209 Carrer del Gran Capità + 558 | — | 1
6-0547-04 | [381156360](https://www.openstreetmap.org/way/381156360) | 421.66/83.66 → 414.73/88.65 | 8.54 | 746.0 → 745.98 | -0.02 | -0.25 | 832, 558 | P7 | 1
6-0558-01 | [381160002](https://www.openstreetmap.org/way/381160002) | 414.73/88.65 → 419.19/95.39 | 8.08 | 745.98 → 745.98 | -0.0 | -0.01 | 547, 201 + 209 Carrer del Gran Capità | — | 1
6-0559-04 | [381160066](https://www.openstreetmap.org/way/381160066) | 426.40/70.76 → 417.41/77.06 | 10.98 | 746.04 → 745.84 | -0.19 | -1.75 | 535 Carrer de Lluís Vives, 832 | D Matoses Centro Médico (8.9) | 1
6-0201-12 | [167656646](https://www.openstreetmap.org/way/167656646) | 419.19/95.39 → 425.98/90.34 | 8.46 | 745.98 → 746.0 | 0.02 | 0.27 | 209 Carrer del Gran Capità + 558, 832 | — | 1
6-0547-03 | [381156360](https://www.openstreetmap.org/way/381156360) | 455.18/60.63 → 421.66/83.66 | 40.67 | 747.0 → 746.0 | -1.0 | -2.47 | 832 | — | 1
6-0201-13 | [167656646](https://www.openstreetmap.org/way/167656646) | 425.98/90.34 → 459.50/67.23 | 40.72 | 746.0 → 747.0 | 1.0 | 2.45 | 832 | P7 | 1
6-0559-03 | [381160066](https://www.openstreetmap.org/way/381160066) | 455.57/51.25 → 426.40/70.76 | 35.09 | 747.33 → 746.04 | -1.29 | -3.68 | 535 Carrer de Lluís Vives | — | 1
6-0547-02 | [381156360](https://www.openstreetmap.org/way/381156360) | 488.93/37.93 → 455.18/60.63 | 40.67 | 748.22 → 747.0 | -1.22 | -3.01 | 833 | — | 1
6-0559-02 | [381160066](https://www.openstreetmap.org/way/381160066) | 484.68/31.66 → 455.57/51.25 | 35.09 | 748.61 → 747.33 | -1.28 | -3.65 | 833 | — | 1
6-0201-14 | [167656646](https://www.openstreetmap.org/way/167656646) | 459.50/67.23 → 492.92/43.96 | 40.72 | 747.0 → 747.92 | 0.93 | 2.27 | 833 | — | 1
6-0559-01 | [381160066](https://www.openstreetmap.org/way/381160066) | 500.24/23.43 → 484.68/31.66 | 17.6 | 749.01 → 748.61 | -0.4 | -2.26 | 1023 + 1024, 833 | P8 | 1
6-0547-01 | [381156360](https://www.openstreetmap.org/way/381156360) | 501.75/29.17 → 488.93/37.93 | 15.53 | 749.0 → 748.22 | -0.78 | -5.0 | 756 + 1024, 833 | P8 | 1
6-0201-15 | [167656646](https://www.openstreetmap.org/way/167656646) | 492.92/43.96 → 509.57/31.66 | 20.81 | 747.92 → 748.97 | 1.05 | 5.05 | 833, 756 + 1018 | P8 | 1

## H · Sant Joan Bosco, instituto y Repsol

Tramo | OSM | X/Z inicio → fin | Long. m | Cotas m | Δ m | % | Enlaces | POI y señales | Prioridad
---|---|---|---:|---|---:|---:|---|---|---:
6-0546-04 | [381156013](https://www.openstreetmap.org/way/381156013) | 521.31/6.53 → 506.34/17.24 | 18.41 | 749.93 → 749.12 | -0.81 | -4.42 | 834, 1021 + 1022 | P9 | 1
6-0565-05 | [381161350](https://www.openstreetmap.org/way/381161350) | 525.48/12.04 → 515.07/18.97 | 12.51 | 749.87 → 749.04 | -0.83 | -6.61 | 834, 1020 + 1021 | P9 | 1
6-0757-01 | [679016145](https://www.openstreetmap.org/way/679016145) | 517.79/24.17 → 528.59/16.74 | 13.11 | 749.02 → 749.7 | 0.67 | 5.15 | 1019 + 1020, 834 | P9 | 1
6-0546-03 | [381156013](https://www.openstreetmap.org/way/381156013) | 573.70/-29.56 → 521.31/6.53 | 63.62 | 752.8 → 749.93 | -2.87 | -4.51 | 834 | D sports (24.8) | 1
6-0565-04 | [381161350](https://www.openstreetmap.org/way/381161350) | 560.50/-11.11 → 525.48/12.04 | 41.98 | 751.77 → 749.87 | -1.91 | -4.54 | 560, 834 | — | 1
6-0757-02 | [679016145](https://www.openstreetmap.org/way/679016145) | 528.59/16.74 → 565.19/-6.24 | 43.22 | 749.7 → 751.87 | 2.17 | 5.02 | 834, 232 Carrer de Sant Joan Bosco + 560 | — | 1
6-0560-01 | [381160067](https://www.openstreetmap.org/way/381160067) | 560.50/-11.11 → 565.19/-6.24 | 6.76 | 751.77 → 751.87 | 0.09 | 1.38 | 565, 232 Carrer de Sant Joan Bosco + 757 | — | 1
6-0565-03 | [381161350](https://www.openstreetmap.org/way/381161350) | 598.30/-37.75 → 560.50/-11.11 | 46.24 | 753.93 → 751.77 | -2.16 | -4.67 | 560 | — | 3
6-0757-03 | [679016145](https://www.openstreetmap.org/way/679016145) | 565.19/-6.24 → 615.39/-38.95 | 59.93 | 751.87 → 754.86 | 2.99 | 4.99 | 232 Carrer de Sant Joan Bosco + 560 | D INEM (21.6) | 1
6-0546-02 | [381156013](https://www.openstreetmap.org/way/381156013) | 626.18/-65.54 → 573.70/-29.56 | 63.62 | 755.88 → 752.8 | -3.07 | -4.83 | — | — | 3
17-0565-02 | [381161350](https://www.openstreetmap.org/way/381161350) | 636.09/-64.40 → 598.30/-37.75 | 46.24 | 756.01 → 753.93 | -2.08 | -4.5 | — | — | 3
17-0757-04 | [679016145](https://www.openstreetmap.org/way/679016145) | 615.39/-38.95 → 664.64/-73.11 | 59.93 | 754.86 → 757.21 | 2.35 | 3.93 | 214 Carrer de la Verge Maria Auxiliadora | D sports (28.1) | 1
17-0546-01 | [381156013](https://www.openstreetmap.org/way/381156013) | 680.43/-98.02 → 626.18/-65.54 | 63.62 | 758.75 → 755.88 | -2.87 | -4.51 | 750 + 835 + 903 | — | 1
17-0565-01 | [381161350](https://www.openstreetmap.org/way/381161350) | 673.89/-91.04 → 636.09/-64.40 | 46.24 | 758.08 → 756.01 | -2.06 | -4.46 | 903 + 904 | — | 3
17-0757-05 | [679016145](https://www.openstreetmap.org/way/679016145) | 664.64/-73.11 → 687.36/-88.91 | 27.67 | 757.21 → 758.69 | 1.48 | 5.34 | 214 Carrer de la Verge Maria Auxiliadora, 835 | — | 1
17-0903-01 | [1164406936](https://www.openstreetmap.org/way/1164406936) | 680.43/-98.02 → 673.89/-91.04 | 9.56 | 758.75 → 758.08 | -0.67 | -6.99 | 546 + 750 + 835, 565 + 904 | — | 1
17-0904-01 | [1164406937](https://www.openstreetmap.org/way/1164406937) | 673.89/-91.04 → 684.21/-92.67 | 10.45 | 758.08 → 758.66 | 0.58 | 5.56 | 565 + 903, 835 | — | 1
17-0750-02 | [679014850](https://www.openstreetmap.org/way/679014850) | 700.65/-110.31 → 680.43/-98.02 | 23.7 | 759.86 → 758.75 | -1.11 | -4.69 | 564 + 902, 546 + 835 + 903 | P10 | 1
17-0904-02 | [1164406937](https://www.openstreetmap.org/way/1164406937) | 684.21/-92.67 → 695.88/-95.88 | 12.1 | 758.66 → 759.03 | 0.37 | 3.09 | 835, 218 Carrer de Fra Luis de León + 554 + 757 + 902 | — | 1
17-0757-06 | [679016145](https://www.openstreetmap.org/way/679016145) | 687.36/-88.91 → 695.88/-95.88 | 11.01 | 758.69 → 759.03 | 0.34 | 3.13 | 835, 218 Carrer de Fra Luis de León + 554 + 902 + 904 | — | 1
17-0554-01 | [381159601](https://www.openstreetmap.org/way/381159601) | 695.88/-95.88 → 733.76/-123.04 | 46.63 | 759.03 → 761.02 | 1.99 | 4.27 | 218 Carrer de Fra Luis de León + 757 + 902 + 904, 1012 + 1015 | — | 1
17-0902-01 | [1159120375](https://www.openstreetmap.org/way/1159120375) | 700.65/-110.31 → 695.88/-95.88 | 16.68 | 759.86 → 759.03 | -0.83 | -4.95 | 564 + 750, 218 Carrer de Fra Luis de León + 554 + 757 + 904 | — | 1
17-0750-01 | [679014850](https://www.openstreetmap.org/way/679014850) | 726.23/-126.30 → 700.65/-110.31 | 30.2 | 761.1 → 759.86 | -1.24 | -4.1 | 1014 + 1015, 564 + 902 | D Repsol (10.6) | 1
