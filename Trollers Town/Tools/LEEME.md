# Generadores del proyecto

Los recursos ya están preparados. Para jugar, editar las escenas o compilar otra vez basta con el proyecto de Unity. Estas herramientas opcionales permiten modificar las entradas y reconstruir la geometría. Escriben en `Tools/Generado`. Trabaja en una copia del proyecto si vas a sustituir los recursos.

## Ibi por tramos

Consulta el [plan de inspección](../../docs/IBI-PLAN.md) y el [inventario de alzados](../../docs/IBI-FRENTES.md) antes de modificar el entorno. En Cartografia, `altimetria.py` consulta las cotas locales del MDT05 y permite generar una copia para comparar. `tramos.py` conserva la evidencia de cada inspección al actualizar el plan. `verificar_frentes.py` comprueba la selección de fachadas en el modelo de Git LFS.

## Personajes

### Dos modelos y seis clips de Quaternius

Los dos FBX de [Universal Base Characters](https://quaternius.com/packs/universalbasecharacters.html) y el ZIP Standard de [Universal Animation Library](https://store.godotengine.org/asset/quaternius/universal-animation-library/) son de Quaternius, CC0. El conversor comprueba por SHA-256 los tres originales. La revisión local utilizó los FBX [masculino](https://raw.githubusercontent.com/zongjunlv/FPS/main/Assets/ThirdParty/Quaternius/UniversalBaseCharacters/Models/Superhero_Male_FullBody.fbx) y [femenino](https://raw.githubusercontent.com/zongjunlv/FPS/main/Assets/ThirdParty/Quaternius/UniversalBaseCharacters/Models/Superhero_Female_FullBody.fbx) y el [archivo de animaciones](https://store.godotengine.org/asset/quaternius/universal-animation-library/download/44/).

Desde la raíz, guarda esas entradas en `Builds` con los nombres del ejemplo. Usa un entorno virtual independiente del ajuste facial.

```powershell
py -3 -m pip install numpy==2.5.5 scipy==1.18.1 ufbx==0.0.13
py -3 "Trollers Town/Tools/Personajes/cuerpo.py" Builds/ual.zip Builds/Equipo.bytes Builds/QMale.fbx Builds/QFemale.fbx
```

Las distancias de `STEPS` en `cuerpo.py` deben coincidir con `Figure.CycleLength` en metros por ciclo. Cada fila de la curva especifica fase, inclinación del pie y la puntera, altura libre y avance del tobillo. Las distancias de la fila se expresan en milímetros. Un avance `None` indica apoyo. El conversor calcula el avance según el vértice de contacto y resuelve las dos piernas a medio ciclo de distancia. Mantén las diez secciones del calzado al final de la malla o actualiza también las marcas de `CastCheck.Support` y la aproximación de `Figure.Sole`.

El formato UAL3 contiene dos registros consecutivos de malla, jerarquía, pesos y animación. Cada registro tiene 24 matrices de reposo codificadas como posiciones y padres, con 22 rotaciones por clave. Los dos últimos pivotes son los nudillos de las manos. El conversor conserva la topología corporal de los FBX y ajusta la silueta y los pivotes en la pose T. Añade calzado, relaja los dedos, incorpora las rotaciones relativas del GLB y ajusta el apoyo midiendo la suela ya deformada. Comprueba una separación mínima de 5 mm entre vértices dominados por las manos y por el tronco o las piernas en las claves de reposo y las tres marchas. Las transiciones, el contacto entre triángulos y el agarre de objetos requieren inspección en Unity. Mantén sincronizados el orden de huesos, clips y campos con `FigureRig.cs`. Para integrar, sustituye solo `Assets/Trollers/Resources/Anatomia.bytes` conservando su meta. Pasa A19 y compara ambas siluetas en el probador antes de generar la web.

### Ezequiel Díaz · Transportes

Desde la raíz, ejecuta `py -3 -B "Trollers Town/Tools/Personajes/ezequiel.py"` con NumPy y `Anatomia.bytes`. Comprobar el puente de las gafas en Detalle, las patillas en Perfil y la cremallera en Carrera y Carga.

### David Bernabeu · Economía

Desde la raíz, ejecuta `py -3 -B "Trollers Town/Tools/Personajes/david.py"` con NumPy y `Anatomia.bytes`. Revisar el bigote en Frente y la línea del pelo en Perfil.

### Iván Gabriel Micluti · Juventud e Infancia

Desde la raíz, ejecuta `py -3 -B "Trollers Town/Tools/Personajes/ivan.py"` con NumPy y `Anatomia.bytes`. Comprobar la silueta del tupé en Perfil y la separación entre barba y capucha en Carga.

### Juan Lozano · Inclusión y Migraciones

Desde la raíz, ejecuta `py -3 -B "Trollers Town/Tools/Personajes/juan.py"` con NumPy y `Anatomia.bytes` disponibles. La textura incluye el reflejo de las lentes opacas. Revisar la separación del ala del sombrero y la montura en Perfil y los tirantes en Carrera.

### María García · Derechos Sociales y Agenda 2030

Desde la raíz, ejecuta `py -3 -B "Trollers Town/Tools/Personajes/maria.py"` con NumPy y `Anatomia.bytes` disponibles. El generador salta los seis clips de la primera base UAL3 y conserva el esqueleto de la segunda. El juego usa los clips femeninos y `scripts/check.py` compara los huesos de María con esa base. Revisa las rayas, la caída del pelo y el apoyo de las zapatillas en Carrera.

### Alejandro Gisbert · Agricultura

Desde la raíz, ejecuta `py -3 -B "Trollers Town/Tools/Personajes/gisbert.py"` con NumPy y `Anatomia.bytes` disponibles. La máscara sustituye los ojos de la base. Revisa las puntas del gorro en Frente y las gafas en Perfil. Comprueba los pompones del pecho en Carrera y Carga.

### Alex Moltó · Igualdad

Desde la raíz, ejecuta `py -3 -B "Trollers Town/Tools/Personajes/alex.py"` con NumPy y `Anatomia.bytes` disponibles. Los rizos se apoyan en la cabeza y el pecho con dos pesos por vértice. Revisa la caída del pelo en Perfil, Espalda y Carrera y el pendiente en Detalle.

### Carlos Micó · Industria y Turismo

Desde la raíz, ejecuta `py -3 -B "Trollers Town/Tools/Personajes/mico.py"` con NumPy y `Anatomia.bytes` disponibles. Carlos y Rubén comparten la capucha de `vestuario.py`. Comprueba en vista frontal que se lee SCORPIUM y revisa cómo sigue el estampado al pecho durante la carrera.

### Stivo Martínez · Hacienda

Desde la raíz, ejecuta `py -3 -B "Trollers Town/Tools/Personajes/stivo.py"` con NumPy y `Anatomia.bytes` disponibles. El generador da relieve al pelo con anillos continuos y añade siete mechones sobre la frente. El iris, la barba y el bigote siguen en el mismo atlas de la sudadera. Comprueba en Frente y Detalle los párpados, el flequillo y las comisuras, en Perfil la transición de la barba al cuello y en Carrera el ribete de la sudadera.

### Martín Olivares · Educación y Deportes

Desde la raíz, ejecuta `py -3 -B "Trollers Town/Tools/Personajes/martin.py"` con NumPy y `Anatomia.bytes` disponibles. Martín va sin gafas. La proyección del bigote comparte el borde del labio antes de deformar la sonrisa. Revisa las comisuras en Frente, la transición entre nuca y hombros en Perfil y la separación entre barbilla y pecho en Carrera.

### Manuel Rocamora · Sanidad

Desde la raíz, ejecuta `py -3 -B "Trollers Town/Tools/Personajes/manuel.py"` con NumPy y `Anatomia.bytes` disponibles. Manuel y Oltra comparten el patrón de camiseta `t_shirt()` de `vestuario.py`. La gorra de Manuel se genera junto a la cabeza en la misma malla. Comprueba los laterales de la visera de perfil y el cuello de frente al correr.

### Rubén Agulló · Presidencia y Justicia

Desde la raíz, ejecuta `py -3 -B "Trollers Town/Tools/Personajes/ruben.py"` con NumPy y Anatomia.bytes. En el probador revisa las gafas sobre el flequillo y la capucha al correr. Comparte con Oltra la base del pelo corto, las cejas y los párpados.

### Jose Alberto Oltra · Transición Ecológica y Secretaría General

Desde la raíz, ejecuta `py -3 -B "Trollers Town/Tools/Personajes/oltra.py"` con NumPy y Anatomia.bytes. En el probador revisa la mascarilla sobre el puente nasal y la barbilla. Comparte con Carlos el dobladillo de la manga corta.

### Carlos Robles · Guerra y Memoria Histórica

Desde la raíz, ejecuta `py -3 -B "Trollers Town/Tools/Personajes/robles.py"` con NumPy y Anatomia.bytes. La barba usa una semilla fija. El generador no necesita las fotos. En el probador revisa la sonrisa de frente, la transición entre barba y patillas de perfil y las cejas sobre la montura. Conserva el patrón de cuello abierto compartido con Roberto.

### Pepe Pastor · Exteriores

Desde la raíz, ejecuta `py -3 -B "Trollers Town/Tools/Personajes/pepe.py"` con NumPy y Anatomia.bytes. En el probador revisa el flequillo de perfil, la línea del cuello y el ajuste de las solapas al correr. Comparte el patrón de americana con El Limón y los pesos de la nuca con Roberto.

### Ramón García · Cultura

Desde la raíz, ejecuta `py -3 -B "Trollers Town/Tools/Personajes/ramon.py"` con NumPy y Anatomia.bytes. En el probador revisa la unión del gorro y las gafas de perfil y el ajuste de la bufanda y la cremallera al correr.

### Roberto Bernabeu · Defensa

Desde la raíz, ejecuta `py -3 -B "Trollers Town/Tools/Personajes/roberto.py"` con NumPy y Anatomia.bytes disponibles. `vestuario.py` contiene los patrones, la proyección sobre el pecho y el escritor LIM1 comunes a Roberto, El Limón, Ramón, Pepe, Robles, Oltra, Rubén, Manuel, Martín, Stivo, Micó, Alex, Alejandro, María, Juan, Iván, David y Ezequiel. Si modificas ese módulo, regenera los dieciocho y compara los recursos. Revisa cejas, patillas, barba, borla y abertura de la camisa en la vista de perfil y durante la carrera. Las fotografías quedan fuera de los recursos del jugador.

### El Limón · traje de Formación

Desde la raíz, después de generar `Anatomia.bytes`, ejecuta `py -3 "Trollers Town/Tools/Personajes/limon.py"` con NumPy instalado. El script genera `Assets/Trollers/Resources/Limon.bytes` a partir de la primera malla UAL3. Mantiene sus pesos de hasta dos huesos y las suelas al final, descarta las islas cubiertas por las gafas y proyecta las solapas y la corbata sobre los triángulos del pecho. LIM1 guarda geometría y una paleta indexada de 256 × 256. Si cambia la topología de la base, revisa el corte de las islas y los puntos de contacto antes de regenerar. Comprueba en A19 la piel y su doble y en el probador el perfil, las solapas y la pose de carga.

### Archivo de rostros del prototipo

El banco se conserva en `Assets/Trollers/Editor/Rostros.asset`. Las figuras jugables ya no usan el banco ni requieren reconstruirlo.


Las 18 carpetas originales de `PERSONAJES` y su índice JSON van junto a la carpeta del proyecto. En `Tools/Personajes`, usa Python 3.9 con mediapipe 0.10.21, numpy 1.26.4 y opencv-contrib-python 4.11.0.86. Ejecuta `python detect.py` para calcular las correspondencias locales y `python fit.py` para crear `Editor/Caras.bytes`. Revisa los encuadres de grupo si cambias las referencias. La máscara del arlequín utiliza coordenadas manuales. La malla de referencia `canonical.obj` proviene de google-ai-edge/mediapipe, modules/face_geometry/data/canonical_face_model.obj. Véanse la licencia Apache 2.0 adjunta y los créditos.

Una vez comprobado el resultado, copia `Caras.bytes` en `Assets/Trollers/Editor`. En Unity, con la reproducción detenida, usa **Trollers → Personajes → Preparar rostros**. El proceso reemplaza los materiales y mallas de `Rostros.asset`.

## Cartografía de Ibi

En `Tools/Cartografia` se usaron Python 3.14, shapely, networkx, pyproj, scipy, numpy, Pillow y mapbox-earcut. Los datos originales se obtienen de las fuentes indicadas en `CREDITOS.txt`. Las descargas pueden cambiar con el tiempo.

- `base.json` es el extracto de [OpenStreetMap](https://api.openstreetmap.org/api/0.6/map.json?bbox=-0.619,38.598,-0.551,38.643) de la zona urbana.
- `buildings/ibi.zip` es el conjunto INSPIRE BU de la Dirección General del Catastro para el municipio 03079. Desde `buildings`, ejecuta `python convert.py` para generar los contornos.
- `dem.tif` es la tesela [Copernicus GLO-30 N38 W001](https://copernicus-dem-30m.s3.amazonaws.com/Copernicus_DSM_COG_10_N38_00_W001_00_DEM/Copernicus_DSM_COG_10_N38_00_W001_00_DEM.tif).

Desde `Cartografia`, ejecuta `python generate.py`. Revisa `report.json`, los anclajes y los nombres de las rutas. En la copia del proyecto sustituye `Assets/Trollers/Runtime/AtlasRoads.cs` y `Assets/Trollers/Editor/IbiCartografia.bytes` por los archivos generados. Para reconstruir el prefab, usa nombres de salida nuevos para Model y Meshes en `Workshop.cs`. Con una escena guardada y la reproducción detenida, ejecuta `TT.Workshop.Install()` en el editor. Esta operación regenera las escenas Viernes y CascoAntiguo y actualiza la lista de compilación. Vuelve a verificar accesos, recogidas, servicios y recorrido en Play.

## Plantas adicionales y horizonte

Tras convertir los edificios y preparar la cartografía, ejecuta desde la carpeta del proyecto `python3 Tools/Volumenes.py Assets/Trollers Tools/Cartografia/buildings`. El script intersecta las partes que tienen más plantas con las cubiertas del mapa y produce `Resources/Alturas.bytes`. Usa Shapely 2.1, NumPy y mapbox-earcut. El archivo conserva índices de dibujo y alturas sin referencias de parcela.

`Resources/RelieveIbi.bytes` contiene una cuadrícula de 289 × 289 con cinco bytes por muestra. [Sierra.cs](../Assets/Trollers/Runtime/Sierra.cs) define la distancia y escala. `Resources/Bancales.bytes` guarda la distribución de la vegetación descrita en la [guía visual](../../docs/DIRECCION-ARTISTICA.md). Para el fondo del mirador, ejecuta `python3 Tools/Cartografia/silueta.py` desde la carpeta del proyecto. Lee `IbiCartografia.bytes` y escribe `Tools/Generado/Resources/Silueta.bytes` con las cubiertas y el perímetro de cada bloque. Los cuatro recursos se incluyen en el repositorio y no requieren una descarga al arrancar.

Desde `Tools/Cartografia` ejecuta `python3 relieve.py` para la sierra y `python3 bancales.py` para la vegetación. Si quieres usar la cartografía recién generada, añade `--mapa ../Generado/Editor/IbiCartografia.bytes` al segundo comando. Ambos escriben por defecto en `Tools/Generado/Resources`. Consulta las entradas y las versiones de las dependencias en cada script. Estas dos herramientas se reconstruyeron a partir de las órdenes originales. Compara los resultados con los recursos de la entrega antes de sustituirlos.

## Señalización y cotas

Desde la carpeta del proyecto usa `python3 Tools/Cartografia/signs.py Tools/Cartografia/base.json Tools/Generado/Senales.json` con el extracto OSM y la carpeta de salida ya creada. Compara tipos, posiciones y orientación antes de sustituir `Assets/Trollers/Resources/Senales.json`. Conserva su atribución y su metadato. El recurso distribuido contiene 172 referencias. Se instalan 168 tras el filtrado. La prueba **Comprobar todas las rasantes de Ibi** se puede ejecutar sobre el prefab sin regenerarlo. Consulta [fachadas](../../docs/FACHADAS.md).
