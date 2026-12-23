# Carrer Major · De la Mitja Volta a la Plaça de la Palla

Los cinco tramos del eje 352 prolongan [el tramo 1C](IBI-FRENTES.md) hasta el cruce del Trinquet. Se recorren hacia el sur, con los impares a la izquierda geográfica y los pares a la derecha. Hay 34 paños adicionales, incluidos los retornos de esquina y dos toldos frente a la plaza. No son 34 edificios distintos. El siguiente tramo del [plan](IBI-PLAN.md) es `2-0352-06`.

## Desnivel y empalmes

Los extremos, el perfil completo por tramo y los cruces proceden de [ibi_progress.json](ibi_progress.json). Los porcentajes son medias sobre el [modelo IGN MDT05](https://servicios.idee.es/wcs-inspire/mdt?SERVICE=WCS&VERSION=2.0.1&REQUEST=GetCapabilities), con muestras a 5 m. No permiten medir el bordillo o la pendiente exacta de un enlace de 4 m. La columna de juego estima la variación de altura del terreno jugable entre los dos extremos. No expresa una cota sobre el nivel del mar.

| Tramo | Desde → hasta | Punto final, latitud y longitud | Longitud | Cotas IGN inicial → final | Pendiente IGN | Desnivel del juego |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| `2-0352-01` | Mitja Volta → Pedro Montagur | 38.62690969, -0.57583013 | 4.003 m | 745.95 → 745.81 m | -3.60 % | -0.11 m |
| `2-0352-02` | Pedro Montagur → José Nomdedeu | 38.62655684, -0.57585815 | 39.246 m | 745.81 → 743.70 m | -5.36 % | -0.45 m |
| `2-0352-03` | José Nomdedeu → Quatre Cantons | 38.62652144, -0.57586205 | 3.945 m | 743.70 → 743.29 m | -10.39 % | -0.25 m |
| `2-0352-04` | Quatre Cantons → división frente al 29 | 38.62610305, -0.57595600 | 47.160 m | 743.29 → 740.83 m | -5.23 % | -1.79 m |
| `2-0352-05` | división frente al 29 → Trinquet | 38.62568439, -0.57604786 | 47.160 m | 740.83 → 740.99 m | +0.34 % | -0.96 m |

El punto de salida en la Mitja Volta es 38.62694572, −0.57582841. El perfil del tramo siguiente reutiliza el extremo anterior. En la plataforma compartida de Major no se superpone la acera elevada de la plaza de la Iglesia.

## Cómo leer el inventario

Cada clave enlaza con la foto de fachada del Catastro. La geometría usa las aristas de [Edificios](https://www.catastro.hacienda.gob.es/INSPIRE/Buildings/03/03079-IBI/A.ES.SDGC.BU.03079.zip) simplificadas en la malla de Unity. Se ha cotejado cada referencia con [Direcciones](https://www.catastro.hacienda.gob.es/INSPIRE/Addresses/03/03079-IBI/A.ES.SDGC.AD.03079.zip). En las fotografías con fecha disponible aparece el 21 de marzo de 2016. M35 y MPR20 no traían esa fecha. Las fotos y los panoramas no se incluyen en el repositorio.

Las medidas son del modelo en metros. Se indica el ancho de la arista, la diferencia vertical entre el centro de la base y el alero del juego, el número de niveles dibujados contando el bajo y la cámara, y el color principal sRGB. Las posiciones de puertas, ventanas, balcones y luminarias son interpretaciones visuales, sin levantamiento métrico. La última columna describe la referencia. La tabla no certifica que cada detalle se haya reproducido ni que el establecimiento siga abierto.

### 01 y 02 · Salida de la Mitja Volta y bajada a José Nomdedeu

| Lado | Paño | Ancho | Altura | Niveles | Acabado | Referencia |
| --- | --- | ---: | ---: | ---: | --- | --- |
| Izquierda | [M7](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183911YH1718S) | 10.35 | 12.1 | 3 | `#C9B8A0` | Piedra de esquina, tres accesos, balcones con jardineras y azotea. |
| Izquierda | [M9](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183912YH1718S) | 6.00 | 11.8 | 3 | `#E3D0B3` | Planta baja azul, cierres plegables y barandillas ligeras. |
| Izquierda | [M11](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183913YH1718S) | 7.26 | 14.3 | 4 | `#EBD2AD` | Revestimiento horizontal en el bajo, balcón continuo y dos balcones exentos. |
| Izquierda | [M13](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183914YH1718S) | 4.80 | 13.6 | 4 | `#D5CEC2` | Tono gris cálido, ingreso con reja, vano lateral con persiana y dos ejes. |
| Izquierda | [M15](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183915YH1718S) | 6.93 | 13.2 | 4 | `#EFD9C5` | Dos puertas de madera, zócalo de loseta clara, balcones y vegetación. |
| Izquierda | [M17](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183916YH1718S) | 8.61 | 10.0 | 3 | `#F3DFAC` | Esquina crema y amarilla, balcón corrido, tres ejes con persianas y aplacado bicolor. |
| Derecha | [MPM1](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183201YH1718S) | 6.98 | 21.6 | 6 | `#C47752` | Retorno de Pedro Montagur 1. Ladrillo anaranjado sobre entreplanta clara y dos cierres. |
| Derecha | [M12](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183202YH1718S) | 5.87 | 11.8 | 3 | `#EEECE4` | Fachada blanca de eje único, doble puerta y forja ornamentada. |
| Derecha | [M16](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183204YH1718S) | 4.34 | 13.5 | 4 | `#D47858` | Estuco coral, base de piedra, nicho de azulejo, forja corrida y macetas. |
| Derecha | [M18A](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183205YH1718S) | 4.77 | 9.8 | 3 | `#9AB4C8` | Primer plano del quiebro azul. Puerta de madera y acceso de reja. |
| Derecha | [M18B](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183205YH1718S) | 7.88 | 9.9 | 3 | `#9AB4C8` | Continuación azul con zócalo de piedra y garaje de lamas color teja. |

### 03 y 04 · Quatre Cantons y bajada a la farmacia

| Lado | Paño | Ancho | Altura | Niveles | Acabado | Referencia |
| --- | --- | ---: | ---: | ---: | --- | --- |
| Izquierda | [M17S](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183916YH1718S) | 10.24 | 10.0 | 3 | `#F3DFAC` | Retorno en Cuatro Esquinas, portal estrecho y ventana elevada. |
| Izquierda | [MCE2](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1182415YH1718S) | 10.12 | 10.1 | 3 | `#D4C1A3` | Retorno de Cuatro Esquinas 2, piedra de esquina y reja. Sin portal a Major. |
| Izquierda | [M21](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1182414YH1718S) | 4.20 | 13.2 | 3 | `#EAD1A1` | Un eje de balcón. Ventana baja con persiana y portal enrejado. |
| Izquierda | [M23](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1182413YH1718S) | 13.99 | 10.2 | 3 | `#E8D0BA` | Paño largo dividido, cierres oscuros y balcón. La diferencia de alturas queda por medir. |
| Izquierda | [M25](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1182412YH1718S) | 6.63 | 13.3 | 4 | `#E5CEAB` | Bajo pétreo oscuro con dos accesos. Hornacina central pendiente. |
| Izquierda | [M27](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1182411YH1718S) | 6.02 | 13.2 | 4 | `#EDE5D7` | Bajo azul, zócalo granate, rótulo vertical entre ventana y entrada. Uso actual por confirmar. |
| Izquierda | [M29](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1182410YH1718S) | 6.72 | 10.3 | 4 | `#AF4D49` | Farmacia Olivares. Cruz verde sobre el bajo negro y paramento rojo. |
| Derecha | [M18S](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183205YH1718S) | 5.58 | 10.3 | 3 | `#9AB4C8` | Retorno azul hacia la calle lateral, rejas y balcón. |
| Derecha | [M20N](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183001YH1718S) | 10.53 | 9.7 | 4 | `#DFD5BD` | Lateral del bajo naranja con ventanas enrejadas. Se omite la publicidad antigua. |
| Derecha | [M20](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183001YH1718S) | 9.82 | 9.6 | 4 | `#DFD5BD` | Bajo naranja de esquina, tres ejes y pequeña cámara. Uso del bajo por confirmar. |
| Derecha | [M22](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183002YH1718S) | 3.76 | 12.6 | 4 | `#E7C3A6` | Recercado ocre y doble cierre inferior. Marca del local pendiente de verificar. |
| Derecha | [M24](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183003YH1718S) | 3.76 | 12.5 | 4 | `#B7564F` | Fondo rojo con cercos claros, zócalo de piedra y acceso de hierro. |
| Derecha | [M26](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183004YH1718S) | 8.18 | 15.2 | 4 | `#E5CB8C` | Amarillo, dos ejes de forja, portón de garaje, puerta y ventana. |

### 05 · Última manzana y acceso a la Palla

| Lado | Paño | Ancho | Altura | Niveles | Acabado | Referencia |
| --- | --- | ---: | ---: | ---: | --- | --- |
| Izquierda | [M33](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1182409YH1718S) | 9.36 | 13.3 | 4 | `#E6DDC5` | Frente de tres bandas. El mirador cerrado lateral requiere ajuste de vuelo. |
| Izquierda | [M35](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1182408YH1718S) | 7.30 | 13.1 | 4 | `#EBE5D9` | Acceso residencial y escaparate con anuncios de la inmobiliaria. |
| Izquierda | [M37](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1182407YH1718S) | 12.63 | 13.0 | 4 | `#CB7B66` | Esquina salmón, cuatro ejes superiores con balcón corrido en tres y dos ventanas enrejadas. |
| Derecha | [M36](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183009YH1718S) | 3.84 | 18.6 | 5 | `#B96843` | Caravista con recercado blanco y cuatro plantas en un solo cuerpo con persianas. |
| Derecha | [M38](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183010YH1718S) | 3.97 | 12.6 | 3 | `#F2EFE8` | Blanco con balcones y portón completo de garaje. |
| Derecha | [M40](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183011YH1718S) | 6.90 | 12.5 | 3 | `#CA693E` | Terracota intenso, balcón con forja desplazado a la izquierda, puerta entre persianas. |
| Derecha | [M42](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183012YH1718S) | 4.47 | 11.9 | 3 | `#EAC366` | Amarillo, tablones de madera y rótulo en el balcón corrido. |
| Derecha | [M44](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183013YH1718S) | 3.34 | 9.5 | 3 | `#EEE1CF` | Frente estrecho, bajo salmón, cancela y balcón con persiana. |
| Derecha | [MPR20](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183016YH1718S) | 5.19 | 9.6 | 3 | `#CCBBA3` | La Palla 20. Carpintería verde, toldo claro y eje de balcones. |
| Derecha | [MPR19](https://ovc.catastro.meh.es/OVCServWeb/OVCWcfLibres/OVCFotoFachada.svc/RecuperarFotoFachadaGet?ReferenciaCatastral=1183017YH1718S) | 5.12 | 15.9 | 5 | `#AC6144` | Rico, esquina con Trinquete 2. Caravista y toldo de la pastelería. |

## Rótulos contrastados

- **Major 27.** La fotografía permite leer «MASEROS» en vertical. El [directorio municipal](https://importacion.ibi.es/eniusimg/enius232/files/AHORA%20IBI%20POR%20BLOQUES%20BUENO.pdf#page=4) identifica el Bar Los Maseros. [Ver el entorno en Street View](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.626167,-0.575942&heading=80).
- **Major 29.** Se usa la cruz verde visible en el frente de [Farmacia Olivares](https://www.guiacomercialibi.com/empresas/farmacia-olivares/).
- **Major 35.** La referencia histórica y la [ficha de Inmobiliaria Guillem](https://www.paginasamarillas.es/f/ibi/inmobiliaria-guillem_230984478_000000001.html) concuerdan en dirección y actividad. No se replican los datos de las fichas del escaparate.
- **Major 42.** «BOCA PIZZA» coincide con el [inventario del Ayuntamiento](https://ibi.es/wp-content/uploads/2024/07/DECRETO_MEMORIA_PAMRI_IBI_v4_aprobacion_definitiva_03042024.pdf#page=200). [Ver el entorno en Street View](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625942,-0.575991&heading=260).
- **Plaça de la Palla 19.** [Pastelería Rico](https://www.pasteleriarico.com/) da esta dirección comercial. El paño del toldo se identifica en la parcela de esquina con acceso catastral por Trinquete 2. El toldo «CAFETERÍA» está en el paño vecino. Se conservan las dos referencias separadas.

## Qué queda por resolver

El fichero de direcciones da puntos para Major 14, 28, 30, 32, 34, 46 y 48 sin un frente correspondiente en la capa de edificios empleada. No se ha prolongado la fachada del vecino para disimular esos huecos. La existencia de una dirección no acredita que el solar esté edificado. Hay que levantar cada límite y verificar la situación actual. Entre los números 29 y 33 queda un paño con adscripción de portal incierta. Tampoco se ha asignado negocio al 20 con una inscripción antigua ni se han extrapolado los rótulos incompletos del 22 y del 37.

Revisar el encuentro de los números 17 y 18 con las calles laterales, la forma del saliente del 33, los rebajes, el mobiliario y la continuidad visual en las dos entradas de la plaza. La verificación de malla no comprueba el estado actual de las fachadas. Para continuar, edita [FrentesIbi.json](../Trollers%20Town/Assets/Trollers/Resources/FrentesIbi.json) y ejecuta `python3 -B verificar_frentes.py` desde [Tools/Cartografia](../Trollers%20Town/Tools/Cartografia). El ensayo comprueba las capas opaca y luminosa de cada lote, las alturas de alero y el margen de los huecos sobre la rasante.

## Miradores y plataforma de 2-0352-05 · en revisión

Se cotejaron nueve frentes en panoramas de noviembre de 2018. Izquierda y derecha se leen mirando cada fachada desde la calle. Las cotas superiores y las alineaciones siguen en la ficha catastral. En `FrentesIbi.cs`, `PisosMajor` sustituye la repetición de filas de la ficha para estos nueve alzados. Los ejes de planta baja se conservan.

- [Major 33](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6260019,-0.575963&heading=148&pitch=48&fov=90). Mirador derecho de tres plantas con paños de ladrillo. A la izquierda, balcón corrido, dos balcones independientes y dos vuelos menores.
- [Acera de los pares](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6260019,-0.575963&heading=281&pitch=48&fov=90). El 36 vuela en todo el ancho. El 38 lleva barandilla de terraza y un balcón superior más corto. En el 40 hay tres huecos de cámara. El 42 tiene rejas altas a ras de fachada y el 44 una ventana pequeña.
- [Major 35 y 37](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.625916,-0.5759833&heading=145&pitch=34&fov=90). En el 35 solo vuela el lado izquierdo. En el 37 el balcón inferior abarca los tres ejes derechos. Falta cotejar la vuelta de la esquina.
- [Rico](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6256584,-0.5760444&heading=353&pitch=23&fov=90). Entresuelo retranqueado respecto al vuelo y tres plantas con balcones a la izquierda del cuerpo de ladrillo.

Los vuelos de 61 cm en M33, 76 cm en M36 y 96 cm en MPR19, las proporciones, materiales y carpinterías son estimaciones visuales. Se mantienen los huecos sin huella, la rasante y la colisión. M29 y MPR20 siguen pendientes de esta revisión. Las referencias históricas no acreditan el estado actual.

La plataforma cubre la parte con alineaciones a ambos lados, de Z −70,97 a −35,82 (35,15 m de proyección sur). El borde se interpola entre M29 y M33 y entre M44 y MPR20. La cenefa, el color y las losas de 40 × 30 cm orientadas con el eje 352 son propuestas sin medición. No se han añadido huellas, bordillos ni colisiones. Queda fuera el último acceso al Trinquet.

El ensayo de [frentes](../Trollers%20Town/Tools/Cartografia/verificar_frentes.py) reconstruye las secciones sobre el terreno horneado y muestrea aristas y centros de triángulos. La reserva de los umbrales de Major descuenta el máximo observado en ese intervalo. Falta comparar en Unity las [paradas 11 a 14](IBI-INSPECCION.md) con la misma luz y comprobar el coste de generar la malla en WebGL.

## Incidencias de rasante y secuencia de corrección

La transición de [CotaCasco.cs](../Trollers%20Town/Assets/Trollers/Runtime/CotaCasco.cs) conserva el anclaje del templo y recupera la malla anterior al llegar a José Nomdedeu. En el tramo 02 el suelo jugable pierde aproximadamente 0,45 m frente a 2,11 m según MDT05. En el 05 incluso cambia el signo de la pendiente. El centro de la Palla es el ancla de misión `Sites[0]`. Aplicar sin transición el mismo desplazamiento vertical que en el templo situaría el suelo unos 2,54 m por debajo de esa ancla y unos 1,39 m bajo la rasante actual del cruce del Trinquet.

En un ensayo **sin instalar en el juego** se añadió un segundo rectángulo de influencia, de X = −4 a 22 y de Z = −172 a −107, tomando el mínimo de ambos márgenes con 40 m de transición. Este cambio por sí solo movería ocho ubicaciones de suministros más de un centímetro. En la ubicación 3200 la diferencia llegaría a unos 2,81 m. En el entorno de X = 8,81 y Z = −101,46, el límite inferior de algún segmento de colisión del servidor quedaría unos 2,10 m por encima de esa superficie hipotética. No se ha aplicado el ensayo.

1. Medir el eje y los dos bordes de la plataforma en los cuatro cruces. Suavizar las discrepancias del MDT a ambos lados de los edificios. Conservar los puntos de misión de la Palla y de la iglesia y validar el perfil entre ambos.
2. Actualizar conjuntamente malla visible, colisión y apoyos de edificios y enseres. Revisar bajos y medianeras en los cambios de pendiente. Volver a medir los umbrales con la prueba de frentes.
3. Recalcular las alturas de [Armeros.json](../Trollers%20Town/Assets/Trollers/Resources/Armeros.json) en la misma superficie para servidor y clientes. Con el rectángulo ensayado habría que comprobar los índices de base cero 3190, 3199 a 3201, 3205 a 3207 y 4164. No reordenar el arreglo.
4. Revisar los extremos y límites verticales de [paredes.bin](../server/README.md) y la estimación de altura en [zombies_nav.go](../server/zombies_nav.go). Probar dos clientes, recogida, aparición de enemigos, persecución y oclusión de disparos a ambos lados de cada esquina antes de publicar la nueva rasante.
