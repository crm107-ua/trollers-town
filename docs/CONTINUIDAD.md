# Estado actual · mobile WebGL runtime

La rama `feat/mobile-web-world-streaming` reconstruye el mapa desde `Resources/IbiCartografia.bytes`. WebGL escritorio construye la ciudad completa y el perfil estrecho usa el terreno y el relieve de toda la cartografía con edificios adaptativos. `Friday` resuelve el spawn sobre `Town.Ground` y aplica un guardián de rasante cada 120 ms para recuperar la cápsula si pierde contacto. El heap inicial es de 128 MB y el máximo de 1536 MB, con una revisión de caché nueva en cada build.

`MobileMapSectorLoader`, `MapSectorCatalog` y `MapSectorExporter` están preparados para la siguiente fase, pero `experimentalSectorStreaming` permanece en `false`. La prueba con sectores dinámicos dejó una superficie incompleta después de varios segundos, por lo que no se publica hasta garantizar la continuidad del suelo.

El servidor usa interés por celdas de 24 m. Cerca se envía el estado completo y lejos un `RemoteMarker`. Escritorio y móvil comparten salas. El tag `alfa-1.0` es el punto de rollback anterior a esta etapa.

Ensayos de esta etapa

- `python3 scripts/check.py --ci` y `--packages` superados.
- `python3 scripts/unity.py rules` superado con 1157 comprobaciones.
- WebGL local compilado sin errores con `0115-22-ground-guard`.
- Navegador local con `tt_mobile=1` entra en Paseo libre, se mueve y conserva el suelo durante el recorrido.
- Navegador local con `tt_mobile=0` carga la portada con la ciudad completa.
- No se ha hecho todavía una prueba física en iPhone o Android.

Las entradas históricas que siguen describen ramas anteriores y no sustituyen este estado actual.

# Relevo de desarrollo · 0.11.3

## Martín y Stivo · WebGL 0115-05-personajes

Integrados sobre 659bda1. WebGL compilado en Windows y servidor Linux regenerado. Pasaron 1.160 comprobaciones de reglas, A19 en Play con 108 poses, go vet, go test y la validación de los cinco paquetes. El ZIP contiene los 444 sectores. Persiste la excepción del editor en SearchDatabase. Pendiente comprobar la versión pública y Safari iOS.

## Hito de mapa hexagonal · rama `feat/hex-map-streaming`

La segunda fase externaliza la geometría del mapa para WebGL. `HexMapCoordinate` y `MapStreamingPolicy` siguen formando el núcleo independiente de Unity. `MapSectorAssetLoader` descarga AssetBundles regionales con catálogo y hash, limita la concurrencia a dos solicitudes, mantiene un anillo visible y otro de precarga y libera las regiones alejadas. El prefab de la copia WebGL queda como ancla ligera, mientras escritorio conserva el prefab completo.

La cartografía actual genera 4.276 lotes repartidos en 444 sectores, agrupados en bundles regionales de dos coordenadas. `Builds/Web/Map` se empaqueta junto al player y el cargador reusa `map_shared` para materiales y texturas. Pasaron `scripts/unity.py rules` y la compilación WebGL con cero errores. La rama no se ha publicado en el VPS. Falta la prueba manual en Safari iOS y el despliegue mediante el flujo habitual.

## Stivo Martínez · revisión del rostro

Plaza 10, índice 9. En la segunda pasada se redondearon las cejas y se ajustaron iris, párpados, mejillas, sonrisa y transición de la barba al cuello. El pelo ondulado y los siete mechones frontales comparten atlas con la sudadera gris de Formación. 7.776 vértices, 15.298 triángulos, 267.001 bytes y un material con atlas de 256 × 256. Las fotos aportadas quedan fuera del proyecto.

Comparativa entre la primera y la segunda pasada en `Builds/StivoDetalle/index.html`, ocho vistas con cámara y luz iguales en Unity 6000.7.1f1, Windows D3D11. Revisar Frente y Detalle para valorar el flequillo todavía algo anguloso. Pasaron `scripts/check.py`, 1.157 comprobaciones de reglas y A19 en Play (108 poses). Persiste la incidencia previa de SearchDatabase del editor. WebGL compiló con cero errores. En Personajes → 10 se verificaron Reposo y Correr sin errores de consola.

## Martín Olivares · revisión del rostro

Índice 8. Martín aparece sin gafas. El bigote sigue el labio superior y la perilla queda más cerca de la boca. Se bajó la cabeza 29 mm, se ajustaron los pesos del cuello y se redistribuyó el volumen de pecho, trapecios y cintura. Conserva vestuario y esqueleto. 7.560 vértices, 14.884 triángulos, 261.445 bytes y un material con atlas de 256 × 256. Las fotos quedan fuera del proyecto.

Comparativa local en `Builds/MartinSinGafas/index.html`, ocho vistas con cámara y luz iguales en Unity 6000.7.1f1, Windows D3D11. Revisar Frente, Perfil y Carrera para valorar la unión de cuello y camiseta, todavía angular de perfil. Pasaron `scripts/check.py`, 1.157 comprobaciones de reglas y A19 en Play (108 poses). Persiste la incidencia previa de SearchDatabase del editor. WebGL compiló con cero errores. En Personajes → 09 se verificaron Reposo y Correr sin errores de consola.

## Carlos Robles · revisión del rostro

Índice 4. Se ajustaron mentón, mandíbula, mejillas, nariz, comisuras, cejas, barba y pelo a partir de varias referencias aportadas por el equipo. Se conservan las gafas de sol y la camisa de rayas de Formación. 7.880 vértices, 14.992 triángulos, 266.525 bytes, un material y atlas de 256 × 256. Las fotos quedan fuera del proyecto.

Comparativa local de ocho vistas en `Builds/Carlos.html` con cámara y luz iguales en Unity 6000.7.1f1, Windows D3D11. Revisar Frente, Detalle y Perfil para valorar el parecido y la línea del pelo. Pasaron `scripts/check.py`, 1.157 comprobaciones de reglas y A19 en Play (18 avatares y sus dobles, 108 poses). Persiste la incidencia previa de SearchDatabase en el editor. WebGL local compiló con cero errores. Verificado en Personajes → 05 → Reposo y Correr sin errores de consola. WebGL y servidor Linux regenerados sobre aa89b48.

## Integración de los 18 personajes sobre 4d6d4b2

WebGL compilado en Windows y servidor Linux regenerado. Pasaron 1157 comprobaciones de reglas, go vet, go test y la validación de los cinco paquetes. En una copia aislada de Viernes, A19 terminó correctamente con 18 avatares, 18 dobles y 108 poses. El registro de Play incluye una excepción en UnityEditor.Search.SearchDatabase. Queda revisar el parecido y la presentación en el navegador.

## Ezequiel Díaz · Transportes

Primera versión del índice 17. El equipo confirmó la figura central con gafas de sol azul violáceo, bigote y barba corta en Formación. Se interpretaron la chaqueta marina, la camiseta clara, el pantalón y las zapatillas. Una malla, un material, 7.908 vértices, 15.442 triángulos y 269.365 bytes. Las lentes usan el mismo atlas de 256 × 256.

Los 18 personajes tienen ya una primera skin. Quedan pendientes las revisiones de parecido, en especial la de Iván. Comparativa de Ezequiel con luz y cámara iguales en `Builds/Ezequiel.html` (Unity 6000.7.1f1, Windows D3D11). Revisar Frente, Perfil, Carrera y Carga.

Pasaron `scripts/check.py` con PYTHONUTF8=1, 1.139 comprobaciones de reglas y A19 en Play (108 poses). El editor mantiene la excepción previa de SearchDatabase. WebGL compiló con cero errores. Verificado en Personajes → 18 → Reposo y Correr sin errores de consola. En primer plano quedan por suavizar la barba y la unión de la cremallera con el cuello. Sin publicar.

## David Bernabeu · Economía

Primera versión del índice 16 según la figura delantera a la derecha confirmada en Formación. Pelo oscuro peinado hacia atrás, bigote fino y mechón bajo el labio. La camisa azul muy oscura de cuello abierto, el pantalón y el calzado son interpretaciones. Una malla, un material, 7.674 vértices, 15.004 triángulos y 263.437 bytes.

Comparativa local de Unity 6000.7.1f1 en Windows D3D11 con la misma luz y cámara en `Builds/David.html`. Revisar Frente, Perfil y Detalle para afinar la sonrisa, el nacimiento del pelo y el parecido.

Pasaron `scripts/check.py` con PYTHONUTF8=1, 1.139 comprobaciones de reglas y A19 en Play (108 poses). Persiste la excepción previa de SearchDatabase en el editor. WebGL local compiló con cero errores. Verificado en Personajes → 17 → Reposo y Correr sin errores de consola. Sin publicar.

## Iván Gabriel Micluti · Juventud e Infancia

Primera versión del índice 15. El primer plano de Formación muestra tupé oscuro y barba completa. La sudadera negra y el resto de la ropa son interpretaciones. Una malla, un material, 7.556 vértices, 14.878 triángulos y 261.029 bytes.

Unity 6000.7.1f1 en Windows D3D11. Comparativa local con la misma cámara e iluminación en `Builds/Ivan.html`. En Detalle y Perfil queda por suavizar la unión del tupé con las sienes y el borde de la barba. Pasaron `scripts/check.py` con PYTHONUTF8=1, 1.139 comprobaciones de reglas y A19 en Play (18 personajes y sus dobles, 108 poses). El editor sigue registrando la excepción de SearchDatabase que también apareció antes del cambio.

WebGL local compiló sin errores. Se verificó Personajes → 16 → Reposo y Correr sin errores de consola. Sin publicar. El equipo considera insuficiente el parecido de Iván. Replantear el rostro en la siguiente revisión individual.

## Juan Lozano · Inclusión y Migraciones

Primera versión del índice 14 según la persona de la derecha confirmada en Formación. Sombrero de montaña, gafas deportivas con reflejos pintados, camiseta azul y tirantes integrados en la textura. El pantalón, las zapatillas y la espalda son interpretaciones. Una malla, un material, 7.602 vértices, 14.944 triángulos y 262.069 bytes.

Unity 6000.7.1f1 en Windows D3D11. Comparativa local con luz y cámara iguales en `Builds/Juan.html`. Revisar Detalle, Carrera y Carga. Los tirantes ya no se separan de la camiseta. Quedan para pulido los bordes de las mangas y las cintas bajo los brazos. Pasaron `scripts/check.py`, 1.139 comprobaciones de reglas y A19 en Play (18 personajes y sus dobles, 108 poses). Persiste la incidencia de SearchDatabase del editor.

WebGL local compiló sin errores. Se verificó Personajes → 15 → Reposo y Correr sin errores de consola. Sin publicar.

## María García · Derechos Sociales y Agenda 2030

Primera versión del índice 13 según la persona del centro confirmada en Formación. Camiseta de rayas sin mangas, media melena oscura y aros. El corte del pantalón caqui y las zapatillas se interpretaron a partir del encuadre parcial. Una malla, un material, 7.747 vértices, 15.270 triángulos y 266.031 bytes. El generador, el cargador y la comprobación de huesos distinguen la segunda base de Anatomia. Las trece skins anteriores se regeneraron con hashes idénticos.

Unity 6000.7.1f1 en Windows D3D11. Comparativa local con luz y cámara iguales en `Builds/Maria.html`. Revisar Frente y Carga para pulir la sonrisa y las pequeñas ondulaciones en las rayas. Pasaron `scripts/check.py`, 1.139 comprobaciones de reglas y A19 en Play (18 personajes y sus dobles, 108 poses). Persiste la incidencia de SearchDatabase del editor. WebGL local compiló sin errores. Se verificó Personajes → 14 → Reposo y Correr sin errores de consola. Sin publicar.

## Alejandro Gisbert · Agricultura

Primera versión del índice 12 según Formación. Máscara blanca, nariz roja, gafas, gorro de dos puntas y traje de arlequín. La espalda, la pernera completa y los zapatos son interpretaciones. Una malla, un material, 7.607 vértices, 14.876 triángulos y 262.579 bytes. Las doce skins anteriores se regeneraron con hashes idénticos tras compartir el código de la montura y adaptar el patrón de manga corta.

Unity 6000.7.1f1 en Windows D3D11. Comparativa local con luz y cámara iguales en `Builds/Gisbert.html`. Revisar Detalle, Cuerpo entero y Carrera. Quedan para pulido la unión del gorro y el dibujo de los rombos sobre la rodilla. Pasaron `scripts/check.py`, 1.139 comprobaciones de reglas y A19 en Play (18 personajes y sus dobles, 108 poses). Persiste la incidencia de SearchDatabase del editor.

WebGL local compiló sin errores. Se verificó Personajes → 13 → Reposo y Correr sin errores de consola. En primer plano los controles superiores se superponen al gorro. Sin publicar.

## Alex Moltó · Igualdad

Primera versión del índice 11 según Formación. Melena rizada castaña con más longitud sobre el hombro derecho, pendiente y camisa negra abierta. La espalda, el pantalón y el calzado son interpretaciones. Se omite la copa para dejar libres las manos. Una malla, un material, 7.932 vértices, 15.460 triángulos y 269.785 bytes. El pelo comparte los huesos de cabeza y pecho, sin simulación adicional.

Unity 6000.7.1f1 en Windows D3D11. Comparativa local con luz y cámara iguales en `Builds/Alex.html`. Revisar Frente, Carga y Carrera. Quedan para pulido el parecido facial y la transición de los mechones a los hombros. Se corrigió el orden de los pesos del pelo. Pasaron `scripts/check.py`, 1.139 comprobaciones de reglas y A19 en Play (18 personajes y sus dobles, 108 poses). Persiste la incidencia de SearchDatabase del editor.

WebGL local compiló sin errores. Se verificó Personajes → 12 → Reposo y Correr sin errores de consola. Sin publicar.

## Carlos Micó · Industria y Turismo

Primera versión del índice 10 según Formación. Flequillo ladeado, barba corta, sudadera negra SCORPIUM y pantalón claro. El calzado es una interpretación. Se omiten las gafas de la mano para dejar libre el agarre. Una malla, un material, 7.677 vértices, 14.922 triángulos y 262.987 bytes. La capucha se comparte con Rubén. Las once skins se regeneraron con hashes idénticos.

Unity 6000.7.1f1 en Windows D3D11. Comparativa local con luz y cámara iguales en `Builds/Mico.html`. Revisar Detalle y Carga para pulir la barba, la unión del flequillo y la abertura de la capucha. Pasaron `scripts/check.py`, 1.139 comprobaciones de reglas y A19 en Play (18 personajes y sus dobles, 108 poses). Persiste la incidencia de SearchDatabase del editor.

WebGL local compiló sin errores. Se verificó Personajes → 11 → Reposo y Correr sin errores de consola. En primer plano los botones tapan parte del estampado. Usar Cuerpo entero para verlo. Sin publicar.

## Stivo Martínez · Hacienda

Primera versión del índice 9 según Formación. Pelo corto, barba oscura y sudadera gris sobre camiseta negra. Los vaqueros y las zapatillas son interpretaciones. Una malla, un material, 7.102 vértices, 14.074 triángulos y 249.849 bytes. Se conserva la locomoción. La prioridad es completar las primeras versiones del reparto antes de volver al parecido facial.

Unity 6000.7.1f1 en Windows D3D11. Comparativa local con luz y cámara iguales en `Builds/Stivo.html`. Revisar Detalle y Perfil para pulir la unión de la barba con el labio y la línea del pelo. Pasaron `scripts/check.py`, 1.139 comprobaciones de reglas y A19 en Play (18 personajes y sus dobles, 108 poses). Persiste la incidencia de SearchDatabase del editor.

WebGL local compiló sin errores. Se verificó Personajes → 10 → Reposo y Correr sin errores de consola. Sin publicar.

## Martín Olivares · Educación y Deportes

Primera versión del índice 8 según Formación. Tupé con laterales cortos, montura de aviador sin cristal, camiseta roja y tirantes integrados en la textura. El pantalón, las zapatillas y la espalda son interpretaciones. Una malla, un material, 7.378 vértices, 14.584 triángulos y 256.773 bytes. Sin cambios de animación.

Unity 6000.7.1f1 en Windows D3D11. Comparativa local con luz y cámara iguales en `Builds/Martin.html`. Revisar Detalle, Perfil y Carrera. Quedan para pulido la transición del tupé a las sienes y los bordes de los tirantes. Pasaron `scripts/check.py`, 1.139 comprobaciones de reglas y A19 en Play (18 personajes y sus dobles, 108 poses). Persiste la incidencia de SearchDatabase del editor.

WebGL local compiló sin errores. El puerto reutilizado 8833 mostró una pantalla negra y FormatException. En 8834 se verificó Personajes → 09 → Reposo y Correr sin errores de consola. Causa del primer fallo sin confirmar. Sin publicar.

## Manuel Rocamora · Sanidad

Primera versión del índice 7 según la persona de primer plano de Formación. Gorra clara con visera curva, barba corta y camiseta gris carbón. Los vaqueros y las zapatillas son una interpretación. Una malla, un material, 7.701 vértices, 15.148 triángulos y 264.655 bytes. Conserva los clips compartidos.

Unity 6000.7.1f1 en Windows D3D11. Comparativa local con luz y cámara iguales en `Builds/Manuel.html`. Revisar Detalle y Carrera. Se corrigió el solapamiento en el borde de la visera. El cuello y la textura de la barba quedan para pulido. Pasaron `scripts/check.py`, 1.139 comprobaciones de reglas y A19 en Play (18 personajes y sus dobles, 108 poses). Persiste la incidencia de SearchDatabase del editor.

Las ocho skins se regeneraron con hashes idénticos. WebGL local compiló sin errores. En Personajes, seleccionar 08 y alternar Reposo y Correr. Se revisaron ambas vistas sin errores de consola. Al mover los brazos se aprecia piel entre el ribete y la manga. Pendiente para pulido. Sin publicar.

## Rubén Agulló · Presidencia y Justicia

El índice 6 usa la sudadera verde grisácea, el flequillo y las gafas sobre la cabeza de Formación. La copa se omite para dejar las manos libres. La vista frontal y la parte inferior son interpretaciones. Se mantienen los clips del juego. Una malla, un material, 7.804 vértices, 15.074 triángulos y 265.677 bytes. La base del peinado se comparte con Oltra. Las seis skins anteriores se regeneran con idénticos hashes.

Unity 6000.7.1f1 en Windows D3D11. Comparativa local con luz y cámara iguales en `Builds/Ruben.html`. Revisar Flequillo, Perfil y Carga. Pasaron 1.139 reglas y A19 en Play (18 personajes y sus dobles, 108 poses). Persiste la incidencia de SearchDatabase del editor. La caída de los mechones y el contorno del cuello quedan para la pasada de pulido.

Pasó `scripts/check.py` en UTF-8. WebGL local compilado sin errores. En Personajes, seleccionar Rubén Agulló y alternar Reposo y Correr. Se revisaron ambas vistas sin errores de consola. En primer plano la capucha aún parece un aro rígido. Sin publicar.

## Jose Alberto Oltra · Transición Ecológica y Secretaría General

El índice 5 lleva el pelo corto, la camiseta blanca con una franja verde y la mascarilla de Formación. Los pliegues y elásticos siguen la cabeza. Las mangas, espalda, pantalón y calzado son interpretaciones. Quedan para otra pasada el contorno del cuello y la caída de los elásticos. Una malla, un material, 7.750 vértices, 15.194 triángulos y 265.617 bytes. El dobladillo de manga corta se comparte con Carlos. Las cinco skins anteriores se regeneran con idénticos hashes.

Unity 6000.7.1f1 en Windows D3D11. Comparativa local con luz y cámara iguales en `Builds/Oltra.html`. Revisar Mascarilla, Perfil y Carrera. Pasaron 1.139 reglas, A19 en Play (18 personajes y sus dobles, 108 poses) y `scripts/check.py` en UTF-8. Persiste la incidencia de SearchDatabase del editor. Sin cambios en las animaciones.

WebGL local compilado sin errores. En Personajes, seleccionar Jose Alberto Oltra y alternar Reposo y Correr. Se revisaron ambas vistas sin errores de consola. Sin publicar.

## Carlos Robles · Guerra y Memoria Histórica

El índice 4 usa la camisa de manga corta de Formación, gafas oscuras, barba corta y pelo con laterales rebajados. Las mangas tienen coordenadas propias para orientar las rayas y un dobladillo que sigue al brazo. La unión de las rayas se aprecia en la sisa. Pantalón, calzado y espalda estimados. 7.647 vértices, 14.576 triángulos, 260.491 bytes y un material. Al extraer el patrón de cuello abierto a `vestuario.py` se comprobó que las cuatro skins previas se regeneran con idénticos hashes.

Unity 6000.7.1f1 en Windows D3D11. Comparativa local con luz y cámara iguales en `Builds/Robles.html`. Revisar Gafas, Carrera y Carga. Pasaron 1.139 reglas, A19 en Play (18 personajes y sus dobles, 108 poses) y `scripts/check.py` en UTF-8. Persiste la incidencia de SearchDatabase del editor. Sin cambios en las animaciones.

WebGL local compilado sin errores. En Personajes, seleccionar Carlos Robles y alternar Reposo y Correr. Se revisaron ambas vistas sin errores de consola. Sin publicar.

## Pepe Pastor · Exteriores

El índice 3 lleva la americana oscura, la camisa rosa, la corbata estampada y los rizos claros de Formación. Perfil, espalda y parte inferior estimados. El pelo se integra en la malla, con seis rizos de geometría en el flequillo y el resto dibujado en el atlas. De cerca la masa superior sigue estilizada. Un material, 7.972 vértices, 15.346 triángulos y 269.661 bytes. Los patrones comunes de americana y nuca se extrajeron a `vestuario.py`. Al regenerar las tres skins anteriores se conservaron sus hashes.

Unity 6000.7.1f1 en Windows D3D11. Comparativa local con la misma luz y cámara en `Builds/Pepe.html`, vistas Frente, Rizos y Carrera. Pasaron 1.139 reglas, A19 en Play (18 personajes y sus dobles, 108 poses) y `scripts/check.py` en UTF-8. Persiste la incidencia de SearchDatabase del editor. Sin cambios en las animaciones.

WebGL local compilado sin errores. En Personajes, seleccionar Pepe Pastor y alternar Reposo y Correr. Se revisaron las dos vistas sin errores de consola. Sin publicar.

## Ramón García · Cultura

El índice 2 usa la ropa de invierno de Formación. El gorro de punto con pompón, la montura hueca, la bufanda y el abrigo acolchado comparten una malla y un material. Pantalón, calzado y espalda estimados. El pompón sigue la cabeza. No se modificaron las animaciones ni las otras skins.

Unity 6000.7.1f1 en Windows D3D11, capturas locales antes y después en `Builds/Ramon.html` con igual luz y cámara. Revisar Frente, Gafas y Carrera. Pasaron 1.139 reglas, A19 en Play (18 personajes y sus dobles, 108 poses) y `scripts/check.py` con Python en UTF-8. Persiste la excepción del índice SearchDatabase del editor. La malla cuantizada tiene 7.827 vértices, 15.396 triángulos y ninguno degenerado.

WebGL local compilado sin errores. En Personajes, seleccionar Ramón García y alternar Reposo y Correr. Se verificaron ambas vistas sin errores de consola. En primer plano la bufanda todavía se ve rígida. Sin publicar.

## Roberto Bernabeu · revisión del cuello y la cara

La nuca sigue al pecho, cuello y cabeza. Se suavizó el perfil de la garganta y se ajustó el corte de la barba. El cuello de camisa es continuo y sus puntas se apoyan en el pecho. Se revisaron cejas, párpados, mandíbula, gorro inclinado y borla con flecos fijos según Formación. 7.628 vértices, 14.802 triángulos, 261.581 bytes y un material. Sin cambios de animación.

Unity 6000.7.1f1 en Windows D3D11, mismo encuadre y luz en Builds/Roberto.html frente a la primera versión de Roberto. Pasaron 1.139 reglas, A19 en Play y scripts/check.py. Persiste la incidencia de indexación de SearchDatabase. WebGL compilado sin errores. Revisados el primer plano y la carrera en Personajes sin errores de consola. En primer plano aún se aprecia el borde de la camisa y la textura de la barba. Sin publicar. Para revisar el perfil, abrir la vista Cuello en la comparativa.

## Roberto Bernabeu · Defensa

La plaza 02 y su doble usan la versión de Formación con gorro verde, borla roja fija, barba corta y camisa gris abierta. Pantalón, calzado, bolsillos y espalda estimados. El archivo LIM1 pesa 269.777 bytes, con 7.934 vértices, 15.454 triángulos y un atlas de 256 × 256. El generador de Limón comparte patrones con Roberto en vestuario.py y sigue produciendo el mismo archivo byte a byte. Cada malla conserva su propia paleta y ambas comparten los clips de la base masculina.

Windows, Unity 6000.7.1f1 con D3D11. Comparar en Builds/Roberto.html las capturas antes y después con la misma luz y cámara. Pasaron scripts/check.py, 1.139 reglas y A19 en Play de Viernes con los 18 personajes y sus dobles. Sin triángulos degenerados en las dos skins. Persiste la incidencia de indexación de SearchDatabase. Revisar la textura de la barba en primer plano y la unión de las puntas de la camisa en la pose de carga.

WebGL local compilado sin errores. Los cuatro archivos de Build suman 143.529 bytes más que en la compilación anterior. Se comprobó en Personajes el cambio de Limón a Roberto, la vuelta a Limón y la carrera de Roberto sin errores de consola. En primer plano la indicación de giro roza la parte superior del gorro. Sin publicar.

## El Limón · primer plano del traje

Se suavizó el contorno del cuello y se rehízo la camisa con banda continua y puntas a ambos lados del nudo. Solapas con doblez y muesca, rombos simplificados. LIM1 ocupa 268.925 bytes, con 7.964 vértices, 15.234 triángulos y un material. Comparar Solapas y Cuello en Builds/Limon.html, con ambos modelos capturados en Windows, Unity 6000.7.1f1 y D3D11 a igual cámara y luz. En el acercamiento lateral aún se distingue la unión de las puntas con la banda.

Pasaron scripts/check.py, 1.139 reglas y A19 en Play. Persiste la incidencia de indexación de SearchDatabase. WebGL compilado sin errores. Se revisó la portada, el primer plano en reposo y la carrera de cuerpo entero en Personajes sin errores de consola. Sin publicar.

## El Limón · cuello y pliegues

Se estrechó la nuca, se bajaron los trapecios y se separó la oreja de la zona azul del atlas. Camisa abierta delante, nudo más alto y pliegues modelados en codos, cintura, rodillas y bajos. LIM1 ocupa 269.345 bytes, con 7.988 vértices y 15.248 triángulos. Los pliegues siguen el esqueleto, sin simulación adicional.

Unity 6000.7.1f1 en Windows, D3D11. Comparar Perfil y Carga en Builds/Limon.html a igual cámara y luz. Pasaron 1.139 reglas, A19 en Play y scripts/check.py. Persiste el aviso de indexación de SearchDatabase. WebGL local compilado y revisado en portada y Personajes → El Limón → Correr sin errores de consola. En primer plano se aprecia el borde poligonal de la camisa. Sin publicar.

## El Limón · corte del traje

Sección más recta en mangas, espalda y pantalón liso. El bajo de la americana acompaña a cada muslo durante la zancada. Solo cambia LIM1, con 7.979 vértices, 15.240 triángulos y 269.171 bytes. Sin simulación de tela. Comparar en Builds/Limon.html a igual luz y cámara en Unity 6000.7.1f1, Windows D3D11. Pasaron 1.139 reglas y A19 en Play. El probador WebGL mostró un cruce en carrera, se ajustaron los pesos y se revisaron primeros planos de la zancada en Lab3D. Conviene revisar extremos de esprint y carga.

## El Limón · primera versión

Primera skin individual, basada en la foto de Formación de Eduardo Payá. Solo cambia el índice 0 y su doble. Americana azul a rayas, camisa blanca, corbata, barba cobriza, gafas y puro. Pantalón y zapatos estimados. La geometría está integrada en una submalla de 7.853 vértices y 15.040 triángulos. El atlas de 256 × 256 y la malla ocupan 266.207 bytes en LIM1. Se reutilizan las pistas de la base masculina. Sin fotos en el recurso, sin humo animado ni cambios de locomoción.

Windows, Unity 6000.7.1f1 con Direct3D 11. En la copia Lab3D pasaron las 1.139 comprobaciones de reglas y A19 en Play de Viernes, incluidos los 18 avatares y sus dobles. Persiste la incidencia de indexación de SearchDatabase al iniciar el editor. Dos generaciones de limon.py dieron el mismo SHA-256. Pasaron go vet y go test con detector de carreras y enlace externo. Comparación local en Builds/Limon.html, con el mismo encuadre ortográfico y luz de arranque en el antes y después. Revisar la línea del cuello y la barba en tres cuartos antes de pasar a otro personaje.

WebGL local compilado sin errores. Los cuatro archivos de Builds/Web/Build suman 147.548 bytes más que en la compilación local anterior. Se comprobó la portada y en Personajes → El Limón el primer plano en reposo y el cuerpo entero al correr y caminar, sin errores de consola. No se jugó una partida web ni se publicó.

## Paso lateral, bordillos y escalones · pasada anterior

Al desplazarse a izquierda o derecha se abre el pie exterior y se recoge el interior. El torso conserva la orientación de la carga. Al andar se anticipa la arista del peldaño y se puede acortar o alargar el paso antes de cargarlo. En bajadas cortas se mantiene la marcha aunque la cápsula pierda el suelo unos instantes. Se conservan colisiones, gravedad, mallas, materiales, huesos y skins. El cálculo añade consultas condicionales al terreno.

Windows, Unity 6000.7.1f1, Play en Viernes. Pasaron 1.139 comprobaciones de reglas y A19 a 30, 60 y 120 Hz con ambas bases, incluidas la inversión lateral con carga y la escalera. Pasaron go vet y go test con detector de carreras y enlace externo. Persiste la incidencia de indexación de SearchDatabase. Tras perder el dispositivo Direct3D 12 en la lectura de capturas se repitieron ambas series con Direct3D 11. El ensayo adicional con CharacterController a 60 Hz cruzó un bordillo de 14 cm y tres peldaños de 15 cm de altura y 54 cm de fondo a 1,5 y 4,1 m/s, con hasta 2,8 mm de penetración de la malla.

Comparación local en Builds/Escalones.html y Builds/Escalones.mp4, misma cámara ortográfica, luz de arranque y suelo por tramo. Simulación a 60 Hz y capturas a 30 imágenes/s. La raíz sigue la altura del terreno. Se mide el desplazamiento horizontal de la sección más baja entre diez en dos muestras consecutivas con la suela a menos de 1 cm del suelo local. La media pasó de 0,653 a 0,005 m/s al cambiar de sentido lateral con carga y frenar, de 0,116 a 0,019 en el tramo lateral tras la curva, de 0,038 a 0,010 en el bordillo y de 0,177 a 0,011 en la escalera. La penetración máxima pasó de 132,0 y 150,4 mm a 2,9 mm en ambos obstáculos. En la escalera aún hubo un 5 % de muestras de marcha con ambas suelas a más de 2 cm de la superficie, con un máximo de 4,3 cm para la más próxima.

Mediana de ocho lotes alternados por versión tras calentar, 6.000 actualizaciones del 01 por lote en el editor sin dibujo, mientras se compilaba WebGL. De 7,67 a 8,78 µs en plano, de 7,79 a 8,80 µs en subida y de 10,77 a 13,46 µs en lateral con carga. Cero asignaciones gestionadas en los bucles. La compilación WebGL terminó sin errores y los ficheros comprimidos crecieron 2.010 bytes. El navegador integrado volvió a indicar que no admite WebGL antes de iniciar Unity. Pendiente repetir en otro navegador con aceleración gráfica y medir FPS móviles. Probar Paseo libre, N para Aceras y A/D sobre bordes diagonales. Sin publicación.

## Frenadas, giros y pendientes · pasada anterior

La figura conserva el punto de contacto del pie mientras carga peso, acompaña la inclinación del terreno y recoloca los pies por separado al frenar. La inversión acorta el paso de recuperación. Se reutilizan los dos rayos a la capa 8. Se conservan malla, materiales, huesos y skins.

En Windows con Unity 6000.7.1f1 pasaron 1.139 comprobaciones de reglas y A19 en Play de Viernes. A19 añade suelo físico plano y rampas de ±12° con ambas bases a 30, 60 y 120 Hz. Persiste la excepción de indexación de SearchDatabase al iniciar el editor. Pasaron go vet y go test con detector de carreras y enlace externo.

Comparación local en Builds/Apoyos.html o Builds/Apoyos.mp4. Misma luz de arranque y cámara ortográfica en ambas versiones, cuadrícula de 50 cm, simulación a 60 Hz y capturas a 30 imágenes/s. En cada pareja de muestras con la suela a menos de 1 cm del plano se mide la velocidad tangencial de la misma sección de la zapatilla, la más baja en promedio entre diez. Sobre ambas bases, la media pasó de 0,309 a 0,009 m/s al frenar, de 0,505 a 0,025 al girar 90° y de 1,178 a 0,017 al invertir. En el paso lateral queda arrastre, de 0,667 a 0,116 m/s. La penetración máxima de la malla en subida bajó de 42,2 a 2,9 mm y en bajada de 36,2 a 2,9 mm. Son tramos de ensayo en el editor.

En el editor se alternaron ocho lotes por versión de 6.000 actualizaciones del 01 tras calentar, con terreno y sin dibujo. Con la compilación web en curso la mediana subió de 5,16 a 7,53 µs en plano y de 6,61 a 7,79 µs en subida, sin asignaciones gestionadas en los bucles. WebGL compiló con cero errores y los ficheros comprimidos crecieron 4.497 bytes. El navegador integrado perdió el contexto gráfico al arrancar y registró errores de shaders y de pila. Tras recargar se probó esprint, giro, retroceso y paso lateral en Paseo libre y Aceras 1/7 sin nuevos errores en el recorrido. Otra pestaña indicó que WebGL no estaba disponible. Sin publicación. Repetir el arranque en navegador de escritorio independiente y medir FPS móviles. Revisar giros en bordillos donde la punta y el talón pisan superficies distintas.

## Apoyo y despegue · pasada anterior

La marcha entra de talón, el trote reduce el tiempo de apoyo y el esprint carga el antepié. Ambas piernas usan el mismo patrón a medio ciclo de distancia. La conversión resuelve los tobillos y rodillas y conserva los 24 huesos, los dos pesos, la geometría y los materiales. El recurso UAL3 creció de 498.942 a 516.414 bytes por las claves intermedias de trote y esprint. En ejecución solo se corrige la altura de pelvis durante las mezclas de marcha, sin nuevos rayos. Se mantienen los ajustes de terreno previos. Sin cambios de skins.

En Windows con Unity 6000.7.1f1 pasaron las 1.139 comprobaciones de reglas y A19 en Play de Viernes. A19 comprueba también tres marcas de cada suela a 30, 60 y 120 Hz. Sigue la excepción de indexación de SearchDatabase del editor. Pasaron go vet y go test con detector de carreras y enlace externo.

Para repetir la comparación visual en este equipo, abrir Builds/PiesTobillos.html y elegir Marcha, Trote o Esprint con el encuadre Suelas a 0,25 ×. Cámara ortográfica lateral, misma luz de arranque, suelo plano de referencia con marcas cada 25 cm y las dos bases en Play. Capturas de malla deformada a 30 imágenes/s. Simulación a 60 Hz. Se sumó la distancia recorrida a la coordenada longitudinal de talón, antepié y punta. En pares de muestras con la suela a menos de 1 cm del suelo se midió el avance absoluto de la misma marca, la más baja en promedio. En los tramos estables el deslizamiento medio pasó de 0,386 a 0,030 m/s al andar, de 1,432 a 0,104 al trotar y de 2,021 a 0,054 en esprint. El hundimiento máximo del esprint pasó de 31,7 a 6,4 mm. En la bajada de esprint a marcha todavía se midieron 0,498 m/s de deslizamiento medio. El ensayo no mide giros ni pendientes.

WebGL local compiló con cero errores. Los archivos comprimidos crecieron 15.080 bytes. En navegador de escritorio se comprobaron las dos bases en el selector y un tramo en tercera persona con W y Mayús + W en Paseo libre, sin errores de consola. En el editor, tras calentar se alternaron diez lotes por versión de 6.000 actualizaciones del 01 en reposo, marcha, trote, esprint y ritmo intermedio. La mediana pasó de 4,24 a 4,13 µs por actualización, con cero bytes gestionados asignados en ambos bucles. La compilación web estaba en curso. No se midieron dibujo, terreno ni FPS móviles. La segunda conversión reprodujo el mismo SHA-256 y pasó la comprobación de estructura. Siguiente ensayo propuesto, repetir la frenada en pendiente y en curva con marcas de suelo. Sin publicación.

## Cuello y manos · pasada anterior

Se reparte el giro de mirada entre cuello y cabeza. La mandíbula se deforma con el cráneo. Al soltar, las manos mantienen el último punto de agarre relativo al jugador mientras vuelven al costado. Los cuatro dedos largos de cada mano comparten un pivote de flexión. Los pulgares siguen en la palma. El formato UAL3 añade 52 bytes entre las dos bases y conserva 22 pistas, dos pesos por vértice, una malla y un material. Las skins se han dejado para otra pasada.

En Windows con Unity 6000.7.1f1 pasaron las 1.139 comprobaciones de reglas y A19 en Play de Viernes. La prueba incluye cambios bruscos de mirada, cierre y apertura de ambas manos y límites de velocidad angular a 30, 60 y 120 Hz. El registro mantiene la excepción previa del índice SearchDatabase del editor. La conversión produjo dos veces el mismo SHA-256 y pasó la comprobación de estructura.

La comparación local de Builds/CuelloManos.html usa cámara, iluminación de arranque y secuencia iguales en ambas versiones. A 60 Hz en 12 segundos por base, al pasar la mirada de 32° a −23°, el pico de giro de la cabeza respecto al personaje pasó de 1.854 a 173 °/s. Al soltar la carga, el máximo de ambas muñecas pasó de 985 a 528 °/s. Son cambios de consigna deliberadamente bruscos. Las capturas del visor se guardaron a 30 imágenes/s y muestran el gesto sin el objeto para poder ver las manos.

En el editor se alternaron ocho lotes de 6.000 actualizaciones por versión tras calentar, con trote, esprint, reposo y mirada oscilante del 01. La mediana de CPU pasó de 2,59 a 3,92 µs por actualización, con cero bytes gestionados asignados en ambos bucles. La compilación WebGL estaba en curso. El ensayo excluye dibujo, terreno y agarre. No mide los FPS del navegador.

WebGL local compiló sin errores. Los archivos comprimidos crecieron 1.876 bytes frente a la pasada anterior. En el selector del navegador se probó pasar de carrera a esprint y carga con el 01, y de caminar a carga y reposo con el 14. La consola no registró errores. Para revisar el movimiento, abrir Builds/CuelloManos.html y repetir Agarre, Soltar o Mirada arriba a 0,25 × con el encuadre correspondiente. Queda probar un pedido real en pendiente y medir FPS en móvil. Sin publicación.

## Siluetas de Quaternius · pasada anterior

Se suavizó el volumen de torso, hombros, brazos y pantorrillas en las dos bases. En reposo bajan los codos y se reduce la flexión de rodillas. Las manos se abren y el braceo en carrera se acerca al costado. La malla y la animación se ajustan durante la conversión. Se mantienen los 22 huesos, los recuentos de geometría, los 498.890 bytes del recurso y el uniforme provisional. Web.data.gz pasó de 56.115.562 a 56.118.623 bytes.

Pasaron la revisión de estructura, las 1.139 comprobaciones de reglas y A19 con sus 108 poses en Play de Viernes en Unity 6000.7.1f1 para Windows. Persiste la excepción del índice SearchDatabase del editor. Se añadió una prueba de caída de brazos y una medida durante la conversión entre vértices de las manos y el cuerpo. No comprueba todas las intersecciones entre triángulos. Compiló WebGL con cero errores. En el navegador se revisaron portada, marcha del 01 y esprint del 14 en el probador sin errores de consola.

Para comparar las dos pasadas en este equipo, abrir Builds/Siluetas.html, seleccionar el 01 y el 14 y alternar Proporciones y Movimiento. La comparación usa la misma cámara ortográfica y luz de arranque en la copia de prueba de Unity. Revisar la línea del cuello y la separación de las manos durante los cambios de marcha antes de vestir al reparto. Las skins individuales, la medición móvil y la publicación quedan pendientes.

## Reparto jugable de Quaternius · primera versión

Se ha sustituido la construcción del prototipo por dos cuerpos de Universal Base Characters y seis clips de Universal Animation Library. Ambos paquetes son de Quaternius, CC0. El [conversor](../Trollers%20Town/Tools/LEEME.md#dos-modelos-y-seis-clips-de-quaternius) prepara la malla, los 22 huesos y las pistas sin depender de las proporciones, fotos o curvas anteriores. Los 18 índices conservan sus habilidades y equipaciones por color. El 14 del menú usa la segunda base. Faltan rasgos individuales, ropa y mochila visible. Los vecinos y los rivales conservan Walker. Ver [personajes](PERSONAJES.md).

El recurso ocupa 498.890 bytes. El banco anterior conserva su GUID en Editor. Entre las compilaciones de esta revisión, Web.data.gz pasó de 64.120.639 a 56.115.562 bytes al retirar el banco y ajustar el reposo. En Windows, un lote de 5.000 actualizaciones de trote tras calentar dio 2,13 µs por actualización y cero bytes gestionados. Se midió en el editor sin dibujar ni sondear el terreno. Queda medir los FPS en móvil.

Pasaron la revisión estructural, 1.139 comprobaciones de reglas y A19 en Play de Viernes con Unity 6000.7.1f1. Se revisaron 108 poses, 18 relevos y sus dobles, ambas bases a 30, 60 y 120 Hz y una plataforma de 10 cm en la capa 8. Persiste la excepción previa del índice SearchDatabase del editor. Se guardaron vistas locales del 01 antes y después con la misma cámara ortográfica y luz de arranque, y una secuencia sincronizada de ambos modelos nuevos a 30 imágenes/s en Builds/Quaternius.html.

WebGL local compiló con cero errores. En el navegador se revisaron la portada, el trote del 01, la marcha y el esprint del 14 y la carrera del 01 en Paseo libre en la plaza de la Palla, sin errores de consola. En primer plano se aprecia el escalonado de la franja del uniforme. En un área de 1.109 × 720 se recorta parte del lateral derecho del menú. El visor y la compilación local quedan fuera de Git. Producción sin actualizar.

Para continuar, comparar el 01 y el 14 en Personajes con vista de perfil. Revisar la pisada en cambios de sentido y pendientes con carga en tercera persona. Los arranques y frenadas mezclan las pistas de locomoción, y la marcha atrás reproduce el ciclo al revés.

## Esprint, maniobras y mallas corporales · revisión anterior

El probador ofrece Reposo, Caminar, Correr, Esprint y Carga. Los 18 avatares usan los ciclos de marcha, carrera y esprint de CMU, con gestos de salida, frenada y giro ajustados al esqueleto común. Friday usa la velocidad horizontal tras las colisiones. Las piernas acortan el paso al invertir la marcha y al detenerse se conserva el último apoyo. Se mantienen los 15 huesos, dos influencias por vértice, una submalla corporal y la lógica de Stride. Walker, caras y servidor siguen sin cambios. Ver [personajes](PERSONAJES.md) para procedencia, método y recuentos.

Sobre el prototipo local de dos ciclos se comparó el personaje 06 en el editor de Windows, con la misma luz de Viernes, cámara ortográfica, encuadre centrado y trayectoria en plano. La secuencia de ocho segundos incluye salidas, dos frenadas, cambios de ritmo y giros a ambos lados. Se renderizó a 30 imágenes/s con animación a 60 Hz. En los 18 cuerpos con mochila, sin cabeza ni pelo, bajaron los vértices un 12,7 % y los triángulos un 15,2 %. Ningún cuerpo aumentó en ambos recuentos.

Unity 6000.7.1f1 superó 1.139 comprobaciones de reglas y A19 en Play de Viernes, con los 18 personajes y sus dobles, 108 poses y maniobras a 30, 60 y 120 Hz, incluida la inversión con carga. Sigue apareciendo la excepción del índice SearchDatabase del editor. La comparación visual cubre el 06 y la prueba automática de maniobras usa también ese personaje.

Se cronometró la secuencia completa con un suelo plano en la capa 8 y las dos sondas activas. Se alternaron las dos versiones, se descartó la primera tanda de cada una y se tomó la mediana de siete tandas de 5.760 actualizaciones, incluido el desplazamiento de la raíz. El prototipo anterior tardó 9,81 µs por actualización y la revisión 8,80 µs. El contador de asignaciones gestionadas del hilo dio cero bytes en ambos bucles. Es una medición local de CPU en el editor, sin dibujar ni medir FPS del navegador.

Pasaron la revisión estructural y la compilación WebGL local con cero errores. En el navegador se ensayó el probador con el 06 y Paseo libre con el 01 en la plaza de la Palla, con avance, esprint, giro, parada y retroceso junto a una fachada. Sin errores de consola durante la prueba. En una ventana vertical de 395 × 901 el encuadre de tercera persona deja parte del cuerpo en el borde izquierdo. La comprobación de cuerpo entero en la calle se hizo en horizontal a 1152 × 648. No se ha actualizado el paquete de producción.

Para repetir la inspección, abrir Personajes, seleccionar el 06 y alternar Correr, Esprint y Reposo, primero de frente y después de perfil con A o D. En Paseo libre, avanzar en tercera persona, mantener Mayús, girar a ambos lados y soltar el avance. Revisar la pisada también en rampa. La naturalidad en terreno irregular y el tiempo de fotograma en móviles siguen pendientes de valoración.

## Prototipo anterior de locomoción con captura

Comparación contra 1c88b00. Figure interpola dos ciclos de CMU para las muñecas, la apertura de los codos, la altura de pelvis y la recuperación del tobillo. La recepción y el apoyo siguen sujetos al suelo y al alcance de las piernas. Se conserva el controlador de velocidad, la malla, los 15 huesos y la población Walker. Ver procedencia y adaptación en PERSONAJES.md.

Unity 6000.7.1f1 en Windows superó 1.139 comprobaciones y A19 sin relajar los límites de rodilla, apoyo ni velocidad vertical a 30, 60 y 120 Hz. El registro mantiene la excepción previa del índice SearchDatabase del editor. Se comparó el personaje 06 en plano con la luz de arranque, de perfil y en giro. En la copia de prueba, tres lotes de 5.000 actualizaciones tras calentar, a 4,1 m/s con avance y sin sondas de terreno, dieron medianas de 8,77 y 8,97 µs por actualización, respectivamente, y cero bytes gestionados asignados en ambos bucles. Es una medición local de CPU del editor sin dibujar la escena.

Pasaron la revisión estructural y la compilación WebGL. Se comprobaron Caminar y Correr en el selector del navegador con el personaje 06 sin errores de consola. Pendiente valorar el resultado en partida, medir el navegador con terreno y revisar las inversiones de dirección con carga. El esprint adapta la misma captura de carrera. No se ha sustituido la animación completa por clips ni se ha cambiado el servidor.

## Integración provisional de personajes sobre a1fdb0d

Se conservan los cambios de provisiones, síntomas y residuos de main. Esta entrega mejora las mallas, la transferencia de peso y la estabilidad de la cabeza. La naturalidad del movimiento sigue pendiente de revisión artística. Para reproducir la comparación, abrir Personajes, alternar Caminar y Correr con el 01 y el 06 y girar a perfil. En Paseo libre quedan por medir los tiempos de fotograma y revisar arranques, frenadas y giros con carga en pendiente.

La copia integrada de Unity 6000.7.1f1 en Windows superó 1.139 comprobaciones y A19 con los 18 personajes y sus dobles, 108 poses y locomoción a 30, 60 y 120 Hz. Se mantiene la excepción previa de SearchDatabase del editor. Las capturas y ensayos de navegador de las pasadas inferiores corresponden a la rama anterior a la integración.

WebGL integrado compiló con cero errores en copia cerrada. Se regeneraron el ZIP y el servidor Linux amd64. Pasaron go vet, go test y go test -race con la biblioteca de sincronización del SDK de Windows. No se ha comprobado el despliegue en el VPS.

## Personajes · columna y cabeza

Se repartió el giro entre cintura y costillas y se añadió flexión del pecho al recibir el apoyo. La cervical filtra el rebote local con un límite de 9 mm y compensa el giro del pecho para estabilizar la mirada. Se conservan las 15 articulaciones, dos influencias por vértice y los recuentos de las 18 mallas.

En Unity 6000.7.1f1 para Windows, índice 5 en plano a 120 Hz, se midió el recorrido vertical de la cabeza durante dos segundos tras uno de estabilización. Frente a la pasada de apoyo, bajó de 25,8 a 21,2 mm a 1,5 m/s, de 22,4 a 17,3 mm a 4,1 m/s y de 23,6 a 18,1 mm a 7,6 m/s. La comparativa se capturó con cabeza, cámara en giro y luz de arranque iguales a ambos lados. Pasaron 949 comprobaciones y A19 a 30, 60 y 120 Hz. Persiste la excepción de SearchDatabase del editor. Pendiente probar giros en cuesta con carga y medir el tiempo de fotograma en equipos de destino.

En los trajes 0 y 3 se adelantó la transición de pesos para que la camisa no atraviese las bandas largas de las solapas y la corbata. Se cotejó el índice 0 con cámara frontal en movimiento. Al reutilizar el puerto 8795 apareció un error de firma de WebAssembly que no se reprodujo al abrir la misma compilación desde un origen local limpio.

## Personajes · apoyo e inercia de hombros

Figure anticipa el desplazamiento de la pelvis hacia el apoyo y deja que el pecho la siga con retardo. En el índice 5 a 1,5 m/s, el desplazamiento lateral máximo desde el centro pasó de 4,0 a 4,5 cm en la pelvis y de 1,3 a 2,6 cm entre los hombros. A 4,1 m/s se midieron 3,0 y 1,6 cm respectivamente. Se comparó con la pasada de silueta en Unity 6000.7.1f1 para Windows, en plano, con la misma cámara en giro, luz de arranque y sin retrato.

Pasaron las 949 comprobaciones y A19 ampliado a 30, 60 y 120 Hz. Sin cambios en los recuentos de las 18 mallas corporales. Persiste la excepción del índice SearchDatabase del editor. Para continuar, comparar Caminar y Correr en Personajes, después girar con carga en una pendiente en Paseo libre y medir tiempos de fotograma en el dispositivo de destino.

La estructura pasó la revisión y WebGL compiló con cero errores. En el navegador local se probó la secuencia Caminar, Correr y Reposo del 01 en Personajes sin errores de consola.

## Personajes · silueta y carrera

Se ensancharon hombros y torso, se dio volumen a antebrazos, muslos y gemelos y se ajustaron mangas, solapas y botones. La mano descansa con los dedos curvados. Al correr se flexiona más el codo y el talón completa el impulso tras despegar. El cambio afecta a Figure. Walker conserva sus proporciones.

En Unity 6000.7.1f1 para Windows, las 18 mallas corporales conservaron sus recuentos individuales de vértices y triángulos respecto a la pasada de pelvis. Pasaron 949 comprobaciones y A19, incluidas las transiciones a 30, 60 y 120 Hz. El registro del editor mantiene la excepción previa de SearchDatabase. Se compararon frente, perfil y espalda de los índices 0, 5, 11 y 13 en reposo y el giro del 5 en movimiento, con la misma luz de arranque y sin retrato. Pendiente comprobar la ropa con carga en pendientes y medir tiempos de fotograma en equipos de destino.

Pasó también la comprobación estructural. WebGL compiló con cero errores. En el menú Personajes del navegador local se comprobó Caminar con el 01 y Correr con el 06 sin errores en consola. No se realizó una partida en navegador en esta pasada.

## Personajes · pelvis y tronco

Figure separa la transferencia de peso de la pelvis y el movimiento del pecho. La cintura reparte el giro entre los dos huesos y la mochila sigue al tronco. La cámara exterior deja de sumar el vaivén vertical del paso. El ajuste de primera persona se conserva. No cambian la topología ni las velocidades de juego.

En una copia de Viernes para Windows, Unity 6000.7.1f1, pasaron 949 comprobaciones y A19 a 30, 60 y 120 Hz con límites de balanceo. Comparación trasera del índice 5 con cámara y luz fijas en plano. A 4,1 m/s el máximo lateral de pelvis pasó de 22 a 29 mm y el del punto medio entre hombros de 9 a 8 mm. La inclinación lateral máxima de pelvis pasó de 1° a 3,2°. El registro de Unity mantiene la excepción previa de SearchDatabase. Siguiente paso en Paseo libre, comprobar el ajuste del tirante y el bajo de la camisa en pendientes y durante giros con carga.

WebGL local compilado sin errores y verificación estructural superada. Se abrió Paseo libre en tercera persona y se revisaron ciclos continuos de marcha y carrera en el probador web. No se verificó un trayecto sostenido por la calle ni el coste por fotograma.

## Personajes · extensión de la rodilla en apoyo

Se corrigió la postura encogida de Figure. El talón llega más cerca del cuerpo, la punta sostiene el final del paso y la pelvis se eleva antes. Caminar en el probador muestra 1,5 m/s. La partida conserva 4,1 m/s sin Shift y 7,6 m/s con Shift. A la velocidad normal del juego la animación es de trote.

En Unity 6000.7.1f1 para Windows, índice 5 en plano a 120 Hz, se midió la flexión media durante dos segundos tras uno de adaptación. Se cuentan ambos lados cuando el tobillo está por debajo de 8,7 cm y a menos de 6 cm longitudinales de su cadera. A 1,5 m/s pasó de 23,8° a 11,1°, a 2,44 m/s de 29,6° a 15,0° y a 4,1 m/s de 49,8° a 32,7°. Son medidas del modelo, no objetivos clínicos. Se capturaron las dos versiones de perfil con la misma luz y cámara. Pasaron 949 comprobaciones y A19 con control de flexión. Queda revisar pendientes y frenadas con carga en tercera persona.

## Personajes · marcha y carrera (pasada anterior)

Figure coordina el balanceo de los brazos con el paso y retrasa el antebrazo. La pelvis sube sobre el apoyo al caminar y amortigua al correr. Se ajustó el recorrido del talón al cambiar de ritmo. Se conservan las mallas, las dos consultas de suelo y la velocidad de juego. Walker sigue con su propio ciclo.

En Windows con Unity 6000.7.1f1 pasaron 949 comprobaciones y A19 con las nuevas transiciones a 30, 60 y 120 Hz. En una comparación lateral del índice 5 sobre plano, a 60 Hz y 2,44 m/s constantes, el máximo de velocidad vertical de pelvis en un segundo bajó de 1,04 a 0,49 m/s. A 5,8 m/s pasó de 1,27 a 1,13 m/s. Son muestras de animación, no medidas de rendimiento. Siguiente paso en Viernes con 2712 y cámara exterior, repetir la frenada en pendiente y la inversión con carga.

WebGL local compilado sin errores. Se verificaron marcha, carrera y reposo del índice 5 en el probador. Pasó la comprobación de estructura. La comparación del cuerpo sin retrato se capturó en Unity con luz de arranque y cámara lateral fija, a 30 imágenes por segundo. El rendimiento en navegador queda por medir.

## Personajes · primera revisión de cuerpos para WebGL

Sobre d27fd03, cada cuerpo de Figure ahorra 3.698 vértices y 6.920 triángulos. Se centraron los pesos en rodillas, codos y muñecas. En copia de Viernes para Windows pasaron las 949 comprobaciones de reglas y A19 con 108 poses. Unity registró una excepción en SearchDatabase también en la copia de referencia. Se comparó el cuerpo del índice 5 sin retrato en marcha, carrera y asiento, con la misma cámara lateral y luz de arranque. Ver [medidas y límites](PERSONAJES.md#malla-corporal-y-flexión).

WebGL local compilado sin errores. Se revisó el probador en navegador con el índice 5 en carrera y el 13 al caminar y girar. Pasó la verificación estructural con PYTHONUTF8=1. Siguiente revisión en Viernes con semilla 2712. Observar el encuentro del hombro con el tirante y repetir con carga y en un banco. Medir tiempos de fotograma en el navegador antes de atribuir una mejora de FPS a la reducción de geometría.

**Punto de entrada** · Abre `Trollers Town` con Unity 6000.7.1f1 y selecciona **Trollers → Abrir el viernes**. Usa la semilla **2712**. En un equipo nuevo consulta [Montaje](MONTAJE.md). Para continuar con un asistente, empieza por [AGENTS.md](../AGENTS.md).

## Controles táctiles · 4G-F y 4G-G

En El viernes, apoya el pulgar en la zona inferior izquierda y arrastra desde ahí. El primer 15 % del recorrido absorbe los movimientos involuntarios. Para correr, da un toque corto y vuelve a tocar cerca de donde empezaste antes de 300 ms. Mantén y arrastra el segundo toque. Al soltarlo termina la carrera. La energía y la carga siguen limitándola. En Paseo y combate se conserva CORRE.

Desliza otro dedo en la zona de cámara. En la pausa de Historia con entrada táctil, Ajustes permite cambiar la sensibilidad de Cámara táctil independientemente del ratón. Comprobar desplazamiento diagonal, cámara simultánea, pulsación de un botón con un tercer dedo y pérdida de foco. Repetir en Android e iOS reales antes de dar por cerrado el ajuste de sensibilidad.

Para 4H queda pendiente unificar el inventario por capacidad, con equipamiento inicial según ministro, mochila adquirible, mano secundaria pasiva y animación corta de equipamiento. Pausar solo en Historia individual.

## Residuos e infracciones · fases 4G-A a 4G-E

En El viernes, mantén C hasta terminar el bocadillo. Mantén clic y suelta para lanzar el papel. Consulta Tab → Efectos → Infracciones. La sospecha requiere testigos y no hay cobros. Los seis prefabs de [papeleras y reciclaje](RESIDUOS.md) están preparados para que el equipo de mapa decida su ubicación.

Verificado en Unity con 1.139 comprobaciones de reglas y en Play con recogida, descarga a distancia, depósito en una papelera de prueba, rotura de cristal y cambio a Paseo. En Chrome local se comprobó el lanzamiento y la anotación sin testigos con saldo intacto. Queda medir el rendimiento en móviles físicos y probar las ubicaciones definitivas cuando estén colocadas.

## Alcohol y resaca · fases 4E y 4F

En El viernes, abre **I → Comprar en la sede → Bebidas con alcohol**. Equipa una bebida desde el bolsillo, mantén Q y consulta **Tab → Efectos** para distinguir la dosis pendiente del alcohol absorbido. La absorción sigue durante la preparación. La resaca puede persistir al quedar sobrio. Mantén X o VOMITAR cuando esté disponible.

Las pruebas de reglas cubren la absorción a 30, 60 y 120 fps, caídas, vómito, desmayo y recuperación. En dispositivos físicos queda comprobar la comodidad de la cámara y el rendimiento táctil. Balanceo y Destellos permiten reducir el efecto visual.

## Provisiones y máquinas · relevo para el mapa

En El viernes, abre **I** o **Tab → Provisiones** para gestionar el bolsillo, comprar en la sede y equipar productos. C y Q consumen por porciones, F guarda y el clic suelta o recoge. El inventario de encargos permanece separado.

El [kit de máquinas](MAQUINAS.md) incluye cuatro módulos y cinco conjuntos sin colocar. Se validaron compras y referencias de los nueve prefabs al reimportarlos en una escena vacía de Unity. El siguiente paso es colocar los conjuntos y conectar la selección de compra a la interacción. En Vodafone hay dos máquinas del encargo que deben seguir operativas. Las posiciones y los accesos definitivos requieren revisión en el mapa.

## Prioridad actual · continuidad desde la Palla

Integración del mapa sobre 4f989e6 en trabajo-3d. WebGL compilado en Windows y servidor Linux amd64 regenerado. Pasaron 949 comprobaciones de Unity, go vet, go test y la validación de los cinco paquetes. Queda recorrer la Palla y Manuel Soler en Play y WebGL para revisar los encuentros con los nuevos interiores.

Se extendió la división del terreno al perímetro ya trabajado, sin ampliar el mapa. Regenerar RedPeatonal.json con Tools/Cartografia/red_peatonal.py cuando cambien los perfiles. Revisar los recorridos y las cuatro fachadas de [Inspección](IBI-INSPECCION.md). Las aberturas laterales y los anchos requieren contraste en calle.

En copia de Unity 6000.7.1f1 para Windows se compararon 23 encuadres diurnos, se pasaron 758 comprobaciones de reglas y se regeneraron juntos 6416 puntos y 70898 segmentos. En 58 lotes no se detectaron contornos de giro no convexos. La subdivisión añadió 107037 triángulos frente a la malla de partida del ensayo. Pendiente medir el rendimiento en Play y WebGL y repetir los recorridos con lluvia.

SueloCasco divide la superficie visible de Conill, Mossèn Guillem, la Palla, Manuel Soler y Constitución en calzada, bordillo y pavimento peatonal. Los encuentros de las vías comparten sección. Las pendientes y la malla de colisión se conservan. Se retiraron los antiguos alcorques de la fila trasladada. Mantener el plano común al ajustar los bordes de calle. Las anchuras y el granito continuo son aproximaciones visuales.

La cabina, el surtidor, el cartel y la mesa de registro se activan en Historia. Los servicios vuelven a sus anclajes originales. En una copia de Viernes se compararon seis vistas del editor y se activó y desactivó el grupo de la plaza con sus dos colisiones. Queda probar E en Historia, volver a Paseo libre y comprobar la ausencia de marcadores y obstáculos. O recorre Mossèn Guillem y 7 recorre Constitución.

La exportación conserva las 6416 posiciones de reparto y contiene 70 898 segmentos. En [el inventario](ibi_suelo.csv) quedan 5 P1, 11 P2 y 261 P3. El nuevo P2 mide 85 cm entre el eje cartográfico y una farola junto al banco. Se conservan los umbrales. Los 14 recorridos geométricos pasan. Falta jugar en escritorio y WebGL, verificar el paso en las esquinas con el personaje y continuar por los retornos de las calles laterales. [Referencias y puntos de control](IBI-INSPECCION.md).

## Pasada anterior · repaso de los 24 avisos de Ibi

En la rama local constitucio los nueve P1 y quince P2 de la primera pasada quedan en cinco P1 y diez P2 con los mismos umbrales. [Detalle y referencias](IBI-INSPECCION.md) y [mediciones del editor](ibi_suelo.csv). Se retiran el último cartel suspendido y columnas de paso, se ajustan plantas bajas, arbolado y aceras y se corrigen las uniones del terreno. La captura de control en Les Eres desde (166, −169) a 104° permite comprobar la continuidad de las aceras.

Unity 6000.7.1f1 en copia cerrada de Windows, 758 pruebas de reglas, 20 271 secciones con suelo y nueve recorridos geométricos con al menos 94 cm al segmento más próximo. Exportados juntos 6416 puntos y 70 846 segmentos. Para continuar, probar a pie el acceso occidental de Santa Llúcia, con 73 mm de desviación máxima en la transición del rellano a los cinco escalones. Faltan Play, WebGL actualizado, rendimiento en dispositivo y la prueba de carreras de Go por falta de cgo. Sin publicación.

En Les Eres se han corregido cinco paños y los cerramientos de las dos terrazas. La fachada PPRV98 queda con un solo acceso. Total de 1850 huecos. Repetir la vista de control desde (217, −158) a 104° y comprobar las esquinas de las terrazas a pie.

## Primera pasada · suelo y paso por toda la zona trabajada

Antes de ampliar el mapa, revisar los [277 tramos](ibi_suelo.csv) según el [protocolo de inspección](IBI-INSPECCION.md). Los firmes ajustados siguen los triángulos del suelo y se han cerrado dos discontinuidades. En la copia de Unity 6000.7.1f1 para Windows, 20 271 secciones con cota, 9 P1 y 15 P2. Empezar por las transiciones de Santa Llúcia y Sant Miquel. Comparar después el eje jugable con el cartográfico en Ravalet y Les Eres antes de tocar alzados.

Pruebas locales de editor por lotes, 758 comprobaciones correctas, exportación repetida idéntica de 6416 puntos y 70 850 segmentos. Pasan la estructura con paquetes existentes, go vet y go test. Falta cgo para la prueba de carreras. Pendientes el recorrido en Play, WebGL actualizado y medir el coste de los recortes en dispositivo. El lote de frentes pasa de 3 692 404 a 3 857 410 vértices. Sin publicación.

## Plaça de la Palla · prioridad 1

Decimocuarta pasada · Sant Josep y Les Eres

Se incorporaron 139 paños, 444 huecos de planta baja, la nave de ladrillo, tapias, faroles, vegetación, pasos y ajustes de aceras. Las tres conexiones trabajadas son Escoleta, Carme y Santiago Rico Molina. Se añadieron 27 tramos en revisión. Las proporciones y posiciones son estimaciones visuales. En Paseo libre pulsa K y usa 9 o Mayús + 9 para recorrer [las 16 vistas](IBI-INSPECCION.md#sant-josep-y-les-eres). Revisar en particular el escalonado de Carme, los portales de Escoleta y el encuentro del pavimento junto a Picasso.

Comparativa de editor en una copia de Unity 6000.7.1f1 en Windows, a 860 × 510, con cámara a 1,90 m, luz diurna fija y sin la capa dinámica de vegetación. Pasaron 758 comprobaciones de reglas, el verificador de frentes, go vet y go test. RoomBake mantuvo las 6416 ubicaciones y exportó 71 046 segmentos. Quedan pendientes Play, WebGL y la prueba de carreras de Go, que requiere cgo.

Decimotercera pasada · Constitución, Ravalet y cruces

Se han ajustado las dos aceras de Constitución y la subida de Ravalet. Se añadieron 80 paños y 176 huecos, incluidas las esquinas de Manuel Soler, Sant Josep y Les Eres. En [Paseo libre](IBI-INSPECCION.md#ravalet-y-les-eres) pulsar K y después 8. Recorrer las once vistas en ambos sentidos y comprobar el paso junto a la librería y las dos terrazas. Los cuatro tramos de Ravalet y los retornos siguen en revisión. Quedan por medir bordillos, vuelos y posiciones de mobiliario, especialmente el tramo de bolardos fotografiado en 2022.

En Windows se compararon vistas fijas del editor Unity 6000.7.1f1 a 860 × 510 con luz diurna. Las cámaras de detalle se separaron de las comparativas. RoomBake omite las cajas desactivadas de las columnas antiguas. La exportación conserva los 6.416 puntos de reparto y produce 70.566 segmentos. Pasaron 758 comprobaciones de reglas, 545 paños y 1.407 huecos, go vet y go test. El detector de carreras requiere CGo y compilador C. Pendientes el paseo en Play, WebGL y la sesión en red. Antes de confirmar hay que regenerar los artefactos de AGENTS.md.

Duodécima pasada · Carrer de la Constitució

Se añadieron 27 paños y 107 huecos de calle y se ajustó el alzado de PPB118 junto al mercado. Los cuatro tramos del eje 371 quedan en revisión. En [Paseo libre](IBI-INSPECCION.md#carrer-de-la-constitució) usar K y 7 para revisar los siete puntos, en especial el cruce ante los cierres verdes y la bajada al mercado.

Comparación de editor en Windows con Unity 6000.7.1f1, misma cámara, luz diurna fija y 860 × 510. Se comprobaron 465 paños, 1.231 huecos y 758 pruebas de reglas. La exportación conserva 6.416 ubicaciones y 70.518 segmentos. Pendientes las medidas de aceras y mobiliario, el recorrido en Play y WebGL y la regeneración de los artefactos antes de confirmar.

Undécima pasada · edificios de Sanchis Banús y calles adyacentes

Se han revisado 28 frentes residenciales y comerciales con 104 huecos de calle, incluidos ocho paños nuevos. AlzadosBanus.cs diferencia las terrazas de piedra, los bloques de ladrillo, las celosías y los miradores. SanchisBanus.cs detalla los accesos del Mercat y el Polivalente. Consultar [referencias de junio de 2025](IBI-INSPECCION.md#alzados-y-bajos-comerciales) y recorrer las ocho vistas con K y 6. Siguen en revisión la profundidad de los vuelos, el mural y las fachadas parcialmente ocultas.

En Windows se compararon capturas de editor antes y después con la misma luz diurna, posición y resolución de 860 × 510. La comprobación final con Letters eliminó las transparencias de texto del montaje de prueba. Unity 6000.7.1f1 pasó 758 comprobaciones. La exportación conserva los 6.416 puntos de reparto y los 70.518 segmentos de la décima pasada. El verificador pasó con 438 paños y 1.124 huecos. WebGL compilado en Windows sin errores y servidor Linux amd64 regenerado. Pasaron las 758 comprobaciones de reglas, go vet, go test y la verificación de los cinco paquetes. Queda recorrer las ocho vistas en Play y WebGL con K y 6.

Décima pasada · Sant Roc, Sanchis Banús y Doctor Waksman

La integración anterior está en main, con los artefactos en def5924. Esta pasada añade 55 paños en torno a la plaza y el mercado, cinco más en Óscar Esplá y Sorozábal y 138 huecos de planta baja en total. En [Paseo libre](IBI-INSPECCION.md#sanchis-banús-sant-roc-y-waksman) pulsar K y después 6 ocho veces. Revisar la escalera acristalada del mercado, la entrada del centro social, la plaza del carro y los pasos del parque Pocotú. En Z13 seguir hacia Óscar Esplá.

Las cámaras de editor se compararon en Windows con Unity 6000.7.1f1, luz diurna fija y 860 × 510. RoomBake.Export conserva los 6.416 puntos de reparto en el mismo orden y genera 70.518 segmentos. Se comprobaron 430 paños y 1.094 huecos, las ocho posiciones de inspección y las 758 pruebas de reglas. Pasaron go vet y go test con módulos de solo lectura. El detector de carreras requiere CGo. Queda por probar el paseo en Play, WebGL y la sesión de red. Antes de confirmar esta pasada hay que ejecutar el bloque de artefactos de AGENTS.md. Siguen en revisión los desniveles, los vanos estimados, el mural y los alzados ocultos.

Novena pasada · Aparcamientos de les Hortes, Palafanga y la Sarga

En [Paseo libre](IBI-INSPECCION.md#centre-de-salut-ibi-i-y-les-hortes) usar K y Mayús + Z para empezar en Sorozábal y retroceder por las cinco nuevas vistas. Hay dos aparcamientos, verja oeste y puerta este, rampas, árboles, juegos en la Sarga y doce paños con 32 huecos en Sorozábal y Banyeres. El replanteo acumula 65 elementos. Siete tramos pasan a revisión. Queda por documentar la zona interior tapada por las copas y medir accesos y portales.

En Windows con Unity 6000.7.1f1 se compararon vistas de editor a 860 × 510, con cámara fija por vista, luz direccional de día y sin Play. Pasaron 758 comprobaciones de reglas y el control estructural de 370 paños, 956 huecos y ocho accesos. RoomBake.Export generó 70.430 segmentos de oclusión con los mismos 6.416 puntos de reparto en el mismo orden. Desplegar cliente y paredes.bin juntos. Siguen pendientes Play, WebGL y la prueba de red. Go no está disponible en este equipo.

Octava pasada · Centre de Salut Ibi I y Parc de les Hortes

En [Paseo libre](IBI-INSPECCION.md#centre-de-salut-ibi-i-y-les-hortes) pulsa K y luego Z para revisar nueve posiciones. El ambulatorio utiliza ocho aristas del edificio y las viviendas próximas añaden nueve paños con 28 huecos. El parque tiene verja, luminarias, pasos, plaza circular, escenario, gradas y pérgola. Se recolocaron 34 elementos horneados con sus volúmenes. El interior y la distribución de los ejemplares siguen en revisión.

Unity 6000.7.1f1 en una copia de Windows superó 758 comprobaciones de reglas y generó las tres mallas de la zona. Se inspeccionaron capturas diurnas de editor, sin Play. RoomBake.Export generó 69.926 segmentos de oclusión y los mismos 6.416 puntos de reparto en el mismo orden. Mantener el cliente y paredes.bin sincronizados al desplegar. El control de estructura pasó con 358 paños y 924 huecos. Las nueve cámaras guardan al menos 1,45 m respecto a paredes.bin. Falta ensayar el recorrido en Play, WebGL y la partida de red. Go no estaba disponible para las pruebas del servidor.

Séptima pasada · Sant Vicent, Teatro Río y ermita

En [Paseo libre](IBI-INSPECCION.md#sant-vicent-y-empedrat), pulsa K y luego X. Las seis paradas pasan por la plaza, la fuente, la portada, el teatro y Castalla. Los 21 paños PPSV incluyen seis caras con geometría propia. El resto añade 36 huecos. Las referencias de junio de 2025 permiten aproximar los alzados. No se modificaron colisiones ni el trazado. La rampa solo tiene representación visual. Pendiente cotejar X1–X6 en Play y WebGL, medir el fondo del teatro y revisar la Foia y la acera opuesta de Castalla.

Sexta pasada · Carrer Empedrat

K y luego T recorren ocho vistas desde la parte baja hasta la iglesia. Se ajustaron 46 paños y 97 huecos, las losetas y dos retornos de acera. Las fotos interiores de noviembre de 2013 no acreditan el uso actual de los bajos. Los cinco tramos siguen en revisión.

La comprobación de estructura superó 341 paños y 896 huecos en el registro conjunto. Assembly-CSharp compiló con el script nuevo incluido, 54 advertencias y cero errores. No se ejecutó el juego. Los puntos de cámara guardan al menos 1,34 m en Empedrat y 2,77 m en Sant Vicent respecto a los segmentos de paredes.bin. Falta validar la visibilidad desde cada posición.

Quinta pasada · Mossèn Guillem y Carrer del Conill

El [recorrido oeste](IBI-INSPECCION.md#recorrido-oeste-desde-la-palla) sale de la Palla hacia Sant Vicent y llega hasta Pedro Montagur. En Paseo libre pulsa **K** y luego **O**. Avanza con O y vuelve con Mayús + O. La revisión incluye ocho paños PPGL y cincuenta PPCN, con 119 huecos de planta baja. Se han cotejado las vistas de junio de 2025 y el interior de Mossèn Guillem de noviembre de 2018. Los aleros y aristas vienen de IbiUrbano. Los vanos, materiales y plantas son interpretaciones visuales. Los cinco tramos del inventario siguen en revisión. Las calles laterales se trabajaron en las esquinas visibles.

El verificador acepta 274 paños y 763 huecos en el registro completo. Se midió la separación de las siete posiciones respecto a los segmentos del servidor (mínimo 1,81 m). La comprobación de mallas se hizo en una copia de Unity sin Play. No se modificaron el trazado ni las colisiones. Pendiente comprobar O1–O7 en Play y WebGL. Revisar la escalera y la rampa junto al Trinquet y delimitar los solares antes de introducir barreras en los pasos abiertos.

Cuarta pasada · Salida sur y Sant Roc

En **Viernes → Paseo libre**, pulsa **K** y retrocede con **Mayús + J**. En la 42 compara el [toldo y el mirador blanco al sur de la plaza](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6252346,-0.5761354&heading=91&pitch=15&fov=90). En la 41 mira hacia el [bloque azul frente al Hotel Plata](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6248595,-0.5762328&heading=330&pitch=31&fov=90). Gira hacia la [casa de piedra y sus persianas verdes](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6248595,-0.5762328&heading=90&pitch=10&fov=90). La 40 apunta al [garaje entre cancelas](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6247685,-0.5762505&heading=99&pitch=2&fov=90).

Se incorporan 15 paños PPSR, 43 huecos y 146,98 m de fachada acumulada, incluidos los retornos del cruce. Las panorámicas de noviembre de 2018 orientan los materiales y los vuelos. Las cotas superiores y los extremos se ajustan a IbiUrbano. Son estimados los ejes, los tres escalones del forjado azul y los fondos de garaje. Sin asignaciones comerciales nuevas ni cambios en la red o en las colisiones. Unity 6000.7.1f1 generó los lotes sin Play en una copia. Al extender el control del dintel a los dos extremos se desplazó un escaparate para librar la cornisa contigua. El verificador revisa 216 paños y 644 huecos con ese ajuste. Pendientes el cotejo visual en Play y WebGL y la continuación de Sant Roc cuesta abajo desde el cruce.

Tercera pasada · Del portal 14 al ensanche de Manuel Soler

Desde **K**, pulsa cuatro veces **Mayús + J** para llegar a la parada 39. En la 39 compara el arco, las dos hojas de nogal y las rejas con [la vista del número 14 en noviembre de 2018](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6254705,-0.5760834&heading=265&pitch=-5&fov=90). En la 38 comprueba el retranqueo y los [balcones curvos](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6255711,-0.5754211&heading=33&pitch=26&fov=90). Gira hacia el sur para ver la [nave de zócalo rojo](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6255711,-0.5754211&heading=196&pitch=10&fov=90). En la 37 revisa la [cancela del lado norte](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6256162,-0.575653&heading=21&pitch=1&fov=90) y las galerías de enfrente.

Manuel Soler se ha cotejado con panorámicas de noviembre de 2013. El conjunto PPMS suma 13 paños y 34 huecos. Se prolongaron los dos lados con ocho paños (65,73 m de fachada acumulada) y se redistribuyeron los bajos de la primera manzana. Los tamaños de portales, la curva de la terraza, el número de pisos dentro del alero y los colores son aproximaciones. No se asignaron negocios a partir de rótulos históricos. Sin cambios de trazado, colisiones ni red. Pasaron scripts/check.py y verificar_frentes.py (201 paños y 601 huecos en todo el registro). Unity 6000.7.1f1 compiló y generó los lotes de fachada en una copia sin gráficos. Pendiente comprobar la vista en Play y WebGL, contrastar el estado reciente del aparcamiento y continuar hacia el cruce al este del paño PPMS7.

Segunda pasada. Se sustituyeron nueve farolas genéricas por tres columnas con difusor y lamas en el lado interior de la fila, dos proyectores hacia Major y un farol mural en Manuel Soler. Se retiraron los obstáculos y luces anteriores. Al sur se añadió el árbol de copa alta con banco circular sin respaldo, arbustos y tarima, visible [desde el lado del hotel en noviembre de 2018](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6253526,-0.5761079&heading=155&pitch=5&fov=95). [La fachada roja y el número 14](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6254705,-0.5760834&heading=250&pitch=27&fov=105) se distinguen por el vuelo de los balcones, los recercados y las macetas. En el [acceso a Major](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6256584,-0.5760444&heading=337&pitch=16&fov=104) se aprecian las cajas de los focos.

[Manuel Soler, noviembre de 2013](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.62565,-0.5757881&heading=85&pitch=14&fov=100). Cinco paños PPMS y 17 vanos estimados sin asignar comercios. Se modelaron el chaflán, las persianas y el vuelo sobre el entresuelo claro al norte y las galerías al sur. La longitud y el alero se cotejaron con IbiUrbano. La cantidad y posición de luminarias y las dimensiones del arbolado son aproximaciones visuales. Pendiente cotejar la continuidad hacia el este y los cambios posteriores a las fotos.

En **Viernes → Paseo libre**, pulsa **K** para reiniciar el recorrido y avanza con **J** hasta las paradas 14 (Rico) y 15 (Hotel Plata). Desde Rico gira hacia el este. El quiosco queda entre la pastelería y el plátano, con la fuente al norte del árbol. Baja hacia el hotel siguiendo los siete bancos y comprueba el paso por el antiguo emplazamiento de la fuente. Repite con **U** al anochecer para revisar la luz.

Se cotejó el conjunto con Street View de noviembre de 2018 [desde Rico](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6256584,-0.5760444&heading=76&pitch=-2&fov=108) y [desde la plaza](https://www.google.com/maps/@?api=1&map_action=pano&viewpoint=38.6254705,-0.5760834&heading=354&pitch=-2&fov=108), con la vista norte de 2013 y con ortofotos PNOA. Se ajustaron tarima, pavimento, mobiliario, arbolado y 13 paños PP con 29 huecos. Las posiciones bajo las copas, los alzados, los vanos y la iluminación son estimaciones.

Exportación sin gráficos en copia de Unity 6000.7.1f1, sin Play ni WebGL. Se comprobaron los siete troncos de la fila, la jardinera, las tres columnas, la retirada de las nueve cajas antiguas y la generación de mallas. El reparto conserva 6416 puntos, 87 centrales y las ocho apariciones iniciales. Se movieron 16 puntos y se regeneraron 69058 segmentos. Los cambios de datos se limitan a la plaza. Pasaron go test ./... y go vet ./... en server. El detector de carreras requiere CGo y compilador C. Pendiente cotejo visual en el editor.

## Vilanova y Juan Carlos I · primera revisión de volúmenes

Se han ajustado 43 paños (443,1 m) en [dos avenidas](IBI-FRENTES-AVENIDA.md). En Windows, Unity 6000.7.1f1, Viernes, paseo 2712 con luz inicial, se compararon 16 encuadres con y sin los nuevos cuerpos. Pasaron 758 comprobaciones y 3.616 m de recorrido. WebGL compiló con cero errores y arrancó en Paseo libre. La pestaña dejó de estar disponible al probar los saltos de cámara. Queda repetir las vistas en navegador. Se repitió la excepción de SearchDatabase del editor al capturar. Para repetir el recorrido usa K y J hasta las paradas 21 a 28 y gira hacia los laterales. Falta cotejar los paños ocultos y las calles transversales. Las medidas de vuelo no están certificadas.

## Carrer Major · tramo 05 en revisión

Se han ajustado [nueve alzados de Major y la Palla](IBI-MAJOR.md) con Street View de noviembre de 2018. Se conservan las huellas, la rasante y las colisiones. Quedan por cotejar M29, MPR20, los laterales y las profundidades. En la copia de Unity 6000.7.1f1 en Windows pasaron 758 comprobaciones y 3.616 m de recorrido automático. Se compararon seis vistas en Play con la luz inicial. El índice de búsqueda del editor emitió `ArgumentOutOfRangeException` antes y después, sin impedir las capturas. Pasó la comprobación estructural. WebGL compiló con cero errores y arrancó el paseo en la Palla. Queda repetir en navegador los seis encuadres del editor.

En Viernes, semilla 2712 y Paseo libre, pulsa K y avanza con J a las paradas 11 a 14. Mira hacia arriba, en especial al tercer nivel del mirador del 33 y al encuentro de Rico con la plaza. Las capturas locales de la copia de pruebas usan los siguientes valores de X, Z, giro e inclinación en grados.

| Vista | X | Z | Giro | Inclinación |
| --- | ---: | ---: | ---: | ---: |
| 33 | −1 | −61 | 72 | −41 |
| 36 y 38 | 0 | −65 | 225 | −50 |
| 40 y 42 | −0,45 | −59 | 299 | −41 |
| 35 y 37 | −3,75 | −53 | 48 | −34 |
| Rico | −5 | −26 | 222 | −42 |
| 44 a 40 | −1 | −50 | 238 | −40 |

## Centro, avenida y ermitas

Las [vistas de control](IBI-INSPECCION.md) incluyen posición y orientación. Comprueba primero la [auditoría](IBI-AUDITORIA-0113.md) y las [20 direcciones pendientes o compartidas](IBI-FRENTES-AVENIDA.md). Una foto catastral de 2016 no acredita el negocio de hoy. Antes de extender el relieve por los ejes largos hay que ajustar los apoyos de edificios, las entradas y la física del servidor. Mantén juntos `Armeros.json` y `paredes.bin` tras ejecutar `TT.RoomBake.Export` en una copia de compilación.

## Ruta hasta La Palla y sonido

En Paseo libre pulsa **J** hasta 36 veces y **K** para reiniciar las vistas. Lee el [plan](IBI-PLAN.md), la [identificación comercial](IBI-POIS.md), los [frentes](IBI-FRENTES.md), el [recorrido](IBI-MAJOR.md) y la [esquina del hotel](IBI-HOTEL.md). Una propuesta de OSM carece de validez para situar una enseña sin contraste de fachada. Revisa primero las dos aceras de `2-0352-06`, el encuentro con Sant Roc y las huellas ausentes de Major. Continúa por las fichas P1 en `ibi_progress.json`. Si amplías el núcleo del IGN, corrige conjuntamente cotas de suelo, suministros, zombis y muros en cliente y servidor. Hay diferencias medidas en IBI-MAJOR. Mantén el silencio maestro y los cuatro canales de audio al recargar.

## Estado que se puede reproducir

| Área | Qué hay | Dónde comprobarlo |
| --- | --- | --- |
| Partida | De 20:00 a 07:00, tres encargos, mejoras, decretos, dos amenazas y cobro único | [Guía de juego](../LEEME.md) y [reglas](../Trollers%20Town/Assets/Trollers/Editor/RulesTests.cs) |
| Personajes | 18 avatares, doble correspondiente, habilidades, vista previa y relevo durante la partida | [Ensayo A19](../Trollers%20Town/Assets/Trollers/Editor/CastCheck.cs) |
| Ibi | 1.141 trazados, 6.171 contornos simplificados y ocho rutas a pie | [Estado del mapa](../ESTADO.md) y [StreetChecks](../Trollers%20Town/Assets/Trollers/Editor/StreetChecks.cs) |
| Salas | Tres salas, cinco jugadores por sala, cinco armas, apodos, invitaciones, cuatro dificultades, botiquines y reanimación | [Servidor](../server/README.md) · [Armas](ARMAS.md) · [Radar](RADAR.md) |
| Entrega | [WebGL](WEB.md), Mac universal, Windows x64, Windows ARM64 y Ubuntu x64 | [Aplicaciones](../Builds/README.md) y [sumas de integridad](../Builds/Paquetes/SHA256SUMS) |

## Cambios que afectan a varios sistemas

- **Salas y marcador**. El límite global es de tres salas y cada sala admite a cinco personas, incluido el anfitrión. Cambiarlo exige revisar servidor, interfaz, radar y pruebas. [feed.go](../server/feed.go) fija las identidades de la baja y [Marcador.cs](../Trollers%20Town/Assets/Trollers/Runtime/Marcador.cs) presenta el resultado.
- **Gráficos**. Al revisar personajes compara [los retratos](PERSONAJES.md) con la misma luz. En [La Palla](DIRECCION-ARTISTICA.md) usa el encuadre fijo. Comprueba los impactos en suelo inclinado y esquinas. Los efectos de balas son locales y la puntuación se decide en el servidor.
- **Audio e iluminación**. Comprueba una partida de Zombis sin tocar la luz. Vuelve al paseo y asegúrate de que conserva la hora elegida.

## Prueba de entrega 0.11.3

- Unity 6000.7.1f1 compiló WebGL, Mac universal, Windows x64, Windows ARM64 y Ubuntu x64 con cero errores. El editor local confirmó la recompilación sin errores ni avisos. Se comprobó el contenido y SHA-256 de los cinco ZIP. Solo se jugó en navegador.
- La [auditoría de seis lugares](IBI-AUDITORIA-0113.md) separa las observaciones de las medidas pendientes. El registro conserva 5.161 tramos, 189 en revisión y ninguno certificado. Incluye los 145 de la avenida. La malla de fachadas lleva 175 frentes y 538 huecos en nueve lotes opacos. El menor margen sobre la acera es de 22,8 mm. El atlas de 32 piezas ocupa 2.048 × 1.024 píxeles.
- El control de física de Unity completó 12 recorridos por tres caminos, en ambos sentidos, a pie y corriendo con frenada en curvas. Los empalmes 1A–1C dieron 8.067 muestras y un máximo de 4,4 mm entre muestras a 5 cm. Al topar con el acceso, el firme visible aún supera la base del controlador hasta 7 mm en Santa Lucía y 11,3 cm en San Miguel.
- La portada pública cargó la 0.11.3. Se revisó la [ruta de inspección](IBI-INSPECCION.md) en WebGL, incluidos el Ayuntamiento nocturno, La Morenilla, el arranque de la avenida y la vista de Santa Lucía desde San Miguel. La revisión web es `0113-01`. El origen respondió 200 en portada, invitación y recursos, y 101 al abrir WebSocket. El servicio de PM2 quedó activo y habilitado.
- En el VPS se probaron ambas modalidades con clientes de protocolo. Pasaron aforo, invitaciones, exclusión de personajes, relevo del anfitrión y cierre. Coincidieron 154 instantáneas de la prueba competitiva, 350 de las oleadas y 179 de la reanimación. Las tres salas quedaron libres. El tiro entre las apariciones 2 y 6 tropieza con el mobiliario. La sonda ahora comprueba la visual y se mueve antes de disparar. Se reprodujeron las dos semillas afectadas en un servidor local. Se mantuvieron las colisiones.
- GitHub Actions comprueba estructura y scripts en tres sistemas y ejecuta las pruebas del servidor en Linux. Las compilaciones de Unity se generaron en el Mac.

## Prueba de entrega 0.11.2

- Unity 6000.7.1f1 compiló WebGL, Mac universal y Windows x64 y ARM64 con cero errores. El editor local quedó actualizado. Los cuatro ZIP pasaron la validación del contenido y sus sumas SHA-256. Solo se jugó en navegador.
- La prueba de malla localizó 57 frentes en tres lotes y 128 huecos. El menor margen sobre la acera es 22,8 mm en E4. Hay 12 fichas de intervención y 15 piezas de atlas. El hotel se comprueba por separado. El inventario conserva 11 tramos en revisión y ninguno certificado.
- Se revisaron las paradas de **J**, la luz de noche, la transparencia de las vitrinas, los toldos y las banderolas. En la segunda pasada se corrigieron RNB, el medallón de Maseros, las letras de farmacia, los dos nuevos encuadres y la recepción. Los textos pequeños requieren acercarse a pie. El mobiliario y los indicadores de juego preexistentes siguen presentes.
- El dominio público cargó la revisión `0112-02` en WebGL. Se abrió la sala 1 de Todos contra todos, se comprobó el anfitrión y se volvió al menú. En el paseo se verificaron Los Arge, Maseros, la farmacia, Rico y el hotel. Sin errores de Unity en la consola. Cloudflare continúa respondiendo con desafío y 403 a la consulta externa sin navegador.
- El origen devolvió 200 en la portada, invitación y recursos, y 101 en WebSocket. PM2 quedó activo y habilitado. Las pruebas contra el servicio del VPS validaron los dos modos, relevo del anfitrión, aforo, invitaciones, recogida, bajas y reaparición. El contraste de dos clientes coincidió en 150 instantáneas y las tres salas quedaron libres.

## Prueba de entrega 0.11.1

- Unity 6000.7.1f1 compiló WebGL, Mac universal, Windows x64 y Windows ARM64 sin errores. Se verificaron los cuatro ZIP y sus sumas SHA-256. La prueba jugable de esta entrega se limitó a WebGL.
- En el dominio público se cargaron los recursos `0111-04`. Se comprobó el altavoz, la tecla **M**, los cuatro silencios y el acceso desde Pausa. Tras guardar Música y Sonidos y avisos en silencio, otra instancia recuperó esos dos silencios con los niveles intactos. Se devolvieron los cuatro canales a su estado inicial. Queda por medir cada salida de audio por separado.
- Las cinco vistas de **J** mostraron la iglesia con el reloj a la derecha, el eje de la plaza, el Casal Fester, la fachada de Los Arge y la entrada de Major. Se avanzó por Major sin errores de consola. En la copia local se contrastó el giro del radar de 106° a 146°. El control de malla da un mínimo de 22,8 mm libres sobre la acera en los 55 huecos ensayados. Los tres tramos siguen en revisión. Las dimensiones de las imágenes y el MDT05 no sustituyen el levantamiento de los umbrales.
- El exportador mantuvo las 6416 posiciones en planta y modificó 22 cotas. El servidor usa 69 010 segmentos. Pasaron `go vet` y `go test -race`. En el VPS se cotejaron 14 archivos, HTTP 200 para la portada y los recursos en el origen y WebSocket 101. Las sondas por túnel comprobaron aforo, cierre, apodos y relevo de anfitrión en ambos modos. La sonda competitiva cotejó 148 estados, incluida una baja, la reaparición y un cambio de reparto. Las salas quedaron vacías.
- El navegador pudo completar automáticamente la comprobación de Cloudflare. La petición pública con curl recibió HTTP 403 con `cf-mitigated: challenge`. Verifica por separado la compatibilidad de clientes nativos al cambiar esa configuración.

## Prueba de entrega 0.11.0

Usa dos navegadores con personajes distintos. Prueba **Intro** para enviar un mensaje con acentos y comprueba la firma y el aislamiento de sala. Al cerrar el primer cliente el segundo debe recibir la insignia **HOST**. Al cerrar el último, el enlace queda caducado. En Zombis normal prueba el salto de cuatro a ocho infectados al incorporarse un segundo jugador antes de la primera oleada. Si ya hay bajas, comprueba los pendientes en [el servidor](../server/README.md).

En Paseo libre usa **J** para revisar el templo y **K** para comprobar la continuidad de las montañas. En el mirador camina hacia el norte hasta ver el borde dorado. Repite al anochecer con **U**. El territorio de juego se edita en `Termino.cs` y `server/termino.go` de forma conjunta.

Para probar en una red local, extrae el ZIP WebGL en `Builds/Web/` y ejecuta `go run .` desde `server/`. Abre [el servidor local](http://127.0.0.1:4644/) en el navegador. El botón **Túnel local** de escritorio usa también ese puerto. En ambos clientes elige **Todos contra todos** o **Zombis** y selecciona el mismo número. Para un ensayo automatizado usa [la sonda competitiva](../server/cmd/probe/main.go), [la cooperativa](../server/cmd/horde/main.go), [la de reanimación](../server/cmd/revive/main.go) y [la de invitaciones](../server/cmd/invite/main.go). La campaña sigue disponible sin red.

En la 0.10 el editor, un segundo jugador y las sondas se conectaron al VPS por un túnel de pruebas. En ambos modos se verificó la rotación del anfitrión y la liberación de la última plaza. El navegador abrió la versión pública, creó una sala y copió su invitación. Fuera del navegador, Cloudflare respondió con un desafío HTTP 403 tanto en la portada como al abrir el WebSocket. En la comprobación inicial, el certificado visto directamente en el origen no cubría el nombre del juego. En cada entrega comprueba HTTP 200 para la portada y `/health`, y HTTP 101 con una primera lista de salas para `/v1`. Distingue la medición del origen de la del dominio público. Una página de desafío no permite jugar desde las aplicaciones nativas.

## Referencia anterior

En 0.8 el punto de prueba más rápido es `python3 scripts/web.py --open`. Entra en Pasear por Ibi, alterna Y y U y comprueba la plaza. El hito incluye [fachadas](FACHADAS.md), [reparto y peatones](PERSONAJES.md), [luz y materiales](DIRECCION-ARTISTICA.md) y combate opcional en Más opciones. La comprobación de rasantes da 0 errores medibles en 18.572 fachadas y separa 128 huecos sin acera. El ensayo de la plaza reprodujo dos encuentros, seis impactos, bloqueo por pared, movimiento de peatones y secado sin adelantar el reloj. Las capturas son de Unity en Play. Falta trabajo por dirección y por personaje para llegar al objetivo fotorrealista.

**Referencia de 0.7**. En un clon descargado por HTTPS desde GitHub, el editor completó las 758 comprobaciones de reglas con un perfil temporal. En una segunda copia se generó Windows ARM64 sin errores y se verificó la arquitectura del ejecutable. La ejecución en Windows sigue pendiente. La validación en Play del hito incluyó 108 poses y 18 cambios con carga. Las simulaciones de recorrido largo desactivaron la IA y dirigieron la cámara automáticamente. La guía de [pruebas](PRUEBAS.md) separa estos ensayos de una partida humana.

## Prueba de entrega 0.8.0

Las cuatro compilaciones terminaron con cero errores. Se probó el arranque en Metal en el M1 Pro y la interacción en el [navegador integrado](WEB.md). Los paquetes de Windows se comprobaron por contenido y arquitectura. En Mac se verificó la firma local antes de empaquetar y después de extraer el ZIP. El editor de pruebas usó una copia aislada para no interrumpir una sesión de desarrollo. [Notas de los registros y pruebas repetibles](PRUEBAS.md).

## Próximas tareas propuestas

Estas prioridades son una propuesta para el equipo. Elige una y registra su alcance antes de implementar.

| Prioridad | Tarea | Evidencia para cerrarla |
| --- | --- | --- |
| 1 | Probar las aplicaciones fuera del Mac de desarrollo | Registrar versión del sistema y arquitectura, abrir los ZIP en Windows x64, Windows ARM64 y Mac Intel, iniciar una partida, cambiar de personaje con carga y regresar al menú. |
| 2 | Jugar una noche completa con IA | Registrar semilla, personaje, hora de cada entrega, amenazas, saldo y cobro. Verificar el recibo tras volver a abrir. |
| 3 | Comparar el casco urbano con referencias autorizadas | Contrastar fachada, posición, desnivel y accesos en la Palla, la iglesia, la Tartana, Reis Catòlics y el Derramador. Repetir StreetChecks y comprobar el portavasos. |
| 4 | Refinar siluetas y movimiento | Comparar perfil y espalda de los 18 avatares con material suficiente. Revisar hombros, agarre, pelo, ropa y apoyos en pendientes a 30 y 60 fps. |
| 5 | Medir WebGL y escritorio en el centro y el parque | Registrar resolución, GPU, tiempo de fotograma y memoria con la misma ruta de día y noche. Comparar tras cada optimización. |

El mapa cubre el entorno urbano seleccionado. Existen aproximaciones en fachadas, interiores, mobiliario, servicios y portales de misión. El coche y el cooperativo siguen como propuestas del diseño histórico.

## Pase interior · Calle Manuel Soler nº1

Se añadió un recorrido interior procedural en el portal de Manuel Soler nº1, anclado al frente PPMS próximo a la parada J de la cancela. El acceso exterior reproduce el marco de piedra, la cancela vertical oscura, el tirador dorado y la persiana del paño contiguo. La cancela se desplaza al abrirse y vuelve a cerrarse después de salir. Cada rellano de las plantas 0 a 4 tiene una losa continua sin huecos entre portal y viviendas, puertas izquierda y derecha con bisagra y apertura interpolada, escalera con descansillo superior y barandilla, y ascensor seleccionable con **E**. La cabina tiene suelo y paredes colisionables, puertas correderas animadas, traslado vertical interpolado y apertura automática al llegar para poder salir. La cuarta derecha abre el salón de referencia con baldosa marrón, techo registrable, plafón, ventanal de tres hojas, persiana, cortinas, radiador, sofás, mesa de centro, mesa redonda, consola, cuadros y otomanas.

Las cotas interiores, distribución oculta y acabados no visibles desde la calle son una interpretación procedural basada en la fotografía aportada. Falta un levantamiento arquitectónico para certificar medidas 1:1. El controlador tiene un punto de recuperación por planta para impedir una caída infinita si una colisión externa se corrompe. En Paseo libre, usa **J** hasta las paradas 36–37, acércate al portal y pulsa **E**. Dentro, **E** abre las puertas y mueve el ascensor a la siguiente planta.

## Plantilla de relevo para la siguiente sesión

```text
Rama y commit
Objetivo y criterio de cierre
Escena, plataforma, semilla, personaje y cámara
Archivos modificados y razón
Pruebas ejecutadas, resultado y evidencia
Riesgo o bloqueo pendiente
Siguiente acción concreta
```

Incluye el relevo en la propuesta de cambio. Reserva esta página para el último estado integrado y las siguientes prioridades.
