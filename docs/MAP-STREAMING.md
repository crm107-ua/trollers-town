# Mapa hexagonal y streaming de Trollers Town

## Objetivo

El mapa conserva la misma experiencia de Ibi en escritorio y en WebGL. El jugador recibe la red de calles y los datos de juego desde la escena base. La geometría visual y las colisiones se descargan por sectores cuando hacen falta. El archivo `.data` inicial ya no contiene el prefab completo del mapa.

## Arquitectura hexagonal

- `HexMapCoordinate` convierte metros locales de Ibi a coordenadas axiales.
- `MapStreamingPolicy` decide los anillos visible y de colisión.
- `MapSectorTag` acompaña a cada lote horneado durante la exportación.
- `MapSectorAssetLoader` es el adaptador de infraestructura. Lee el catálogo, descarga AssetBundles WebGL con hash de caché, limita las descargas paralelas, instancia los prefabs y libera regiones alejadas.
- `MapSectorStreamer` conserva el puerto de seguimiento utilizado por el juego y mantiene un fallback para un prefab horneado completo en el editor.

El núcleo no conoce URLs, UnityWebRequest ni AssetBundles. Esto permite cambiar el transporte por Addressables sin alterar la política de sectores.

## Distribución de bundles

`Workshop.Web` trabaja en una copia aislada del proyecto para no modificar el workspace del editor. Antes de compilar WebGL ejecuta estas operaciones.

1. Etiqueta los lotes con coordenadas axiales de radio físico de 192 metros.
2. Crea un prefab por sector y agrupa los prefabs en bundles regionales de dos coordenadas axiales. Los materiales y texturas comunes viven en `map_shared`.
3. Genera `Builds/Web/Map/catalog.json` con la región, el prefab y el hash de cada sector.
4. Elimina las mallas del prefab de la escena aislada y deja un ancla ligera con rutas, puntos de interés y colisiones auxiliares.

El catálogo contiene 444 sectores en la cartografía actual. La agrupación evita cientos de descargas pequeñas sin hacer que el anillo inicial descargue toda la ciudad.

## Carga y memoria

En WebGL y móvil el cargador mantiene un anillo visible de un hexágono y un anillo de precarga de dos hexágonos. Descarga como máximo dos bundles a la vez, ordena la cola por distancia y evita solicitar dos veces una misma región. Cuando una región queda fuera del anillo de precarga se destruye su instancia, se descarga el AssetBundle y se ejecuta `Resources.UnloadUnusedAssets` en un punto controlado. Safari nunca necesita reservar el mapa completo para iniciar.

En escritorio el prefab de la escena conserva el recorrido completo. La versión WebGL usa la copia externalizada y el mismo protocolo de sala.

## Verificación

- `python3 scripts/unity.py rules`
- `python3 scripts/unity.py web`
- `python3 scripts/web.py --pack`
- `python3 scripts/check.py --packages`

La prueba final en Safari debe cubrir el arranque, una partida de sala y el cruce de dos regiones. Si un bundle no responde, el cliente conserva los sectores actuales y reintentará la región al volver a entrar en su cola.
