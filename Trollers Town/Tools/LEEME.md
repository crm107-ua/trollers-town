# Generadores del proyecto

Los recursos ya están preparados. Para jugar, editar las escenas o compilar otra vez basta con el proyecto de Unity. Estas herramientas opcionales permiten modificar las entradas y reconstruir la geometría. Escriben en `Tools/Generado`. Trabaja en una copia del proyecto si vas a sustituir los recursos.

## Ibi por tramos

Consulta el [plan de inspección](../../docs/IBI-PLAN.md) y el [inventario de alzados](../../docs/IBI-FRENTES.md) antes de modificar el entorno. En Cartografia, `altimetria.py` consulta las cotas locales del MDT05 y permite generar una copia para comparar. `tramos.py` conserva la evidencia de cada inspección al actualizar el plan. `verificar_frentes.py` comprueba la selección de fachadas en el modelo de Git LFS.

## Personajes

Las 18 carpetas originales de `PERSONAJES` y su índice JSON van junto a la carpeta del proyecto. En `Tools/Personajes`, usa Python 3.9 con mediapipe 0.10.21, numpy 1.26.4 y opencv-contrib-python 4.11.0.86. Ejecuta `python detect.py` para calcular las correspondencias locales y `python fit.py` para crear `Editor/Caras.bytes`. Revisa los encuadres de grupo si cambias las referencias. La máscara del arlequín utiliza coordenadas manuales. La malla de referencia `canonical.obj` proviene de google-ai-edge/mediapipe, modules/face_geometry/data/canonical_face_model.obj. Véanse la licencia Apache 2.0 adjunta y los créditos.

Una vez comprobado el resultado, copia `Caras.bytes` en `Assets/Trollers/Editor`. En Unity, con la reproducción detenida, usa **Trollers → Personajes → Preparar rostros**. El proceso reemplaza los materiales y mallas de `Rostros.asset`. La aplicación solo necesita el recurso preparado.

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
