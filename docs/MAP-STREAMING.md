# Mapa hexagonal y streaming de Trollers Town

## Objetivo

El mapa sigue siendo una única experiencia de Ibi para escritorio. WebGL y los dispositivos táctiles recorren la misma geometría, rutas, colisiones y puntos de interés con una ventana de sectores activos alrededor del jugador.

La primera iteración divide los lotes generados por `Town` en coordenadas axiales hexagonales. Cada lote recibe `MapSectorTag`. `MapSectorStreamer` aplica la política de visibilidad y colisión solo en WebGL y móvil. El escritorio conserva todos los lotes activos mediante el adaptador de plataforma.

## Arquitectura hexagonal

La regla de streaming vive en el núcleo sin depender de escenas ni de AssetBundles.

- `HexMapCoordinate` es el valor de dominio. Convierte metros locales de Ibi a coordenadas axiales y calcula la distancia hexagonal.
- `MapStreamingPolicy` es el caso de uso. Decide si un sector debe ser visible y si sus colisiones deben permanecer activas.
- `MapSectorTag` es el puerto de datos que acompaña a cada lote generado.
- `MapSectorStreamer` es el adaptador Unity. Descubre los lotes, sigue al jugador y aplica las decisiones a renderizadores y colliders.

La siguiente fase puede sustituir el adaptador por AssetBundles o Addressables. El dominio y la política no cambian.

## Anillos de carga

El valor predeterminado usa tres anillos.

| Anillo | Distancia | Uso |
| --- | ---: | --- |
| Colisión | 1 hex | Geometría que el jugador puede alcanzar inmediatamente |
| Visible | 2 hex | Geometría dibujada alrededor del jugador |
| Precarga | Próxima fase | Bundle que se solicita antes de entrar al anillo visible |

El radio físico inicial es de 96 metros. La conversión axial permite cambiar el tamaño sin modificar rutas ni coordenadas de la ciudad.

## Generación

`Trollers → Mapa → Preparar sectores hexagonales` etiqueta el prefab geográfico existente y añade el streamer al `BakedTown`. `Workshop.Web` ejecuta la misma migración en la copia aislada que compila WebGL. La migración conserva los GUID de los recursos y no regenera la cartografía.

## Evolución a carga real bajo demanda

1. Mantener el mapa visual y de colisión en lotes por coordenada axial.
2. Exportar cada lote visible a un bundle con un manifiesto de sector.
3. Implementar un adaptador `IMapSectorLoader` con caché de dos anillos y cancelación de solicitudes que queden detrás del jugador.
4. Liberar el bundle cuando el sector queda fuera del anillo de precarga.
5. Mantener un paquete base con la plaza, la red de rutas, el jugador y la interfaz.
6. Ejecutar el mismo catálogo de sectores en el build de escritorio con la política de todos los sectores activos para conservar el recorrido completo.

La carga de bundles debe empezar después de crear la conexión de sala y antes de colocar al jugador. El servidor sigue entregando estados en metros locales. El cliente no cambia el protocolo `/v1`.

## Verificación

- `RulesTests` comprueba el centro, el anillo visible y el límite exterior de la política hexagonal.
- `scripts/unity.py rules` comprueba la lógica en Unity.
- `scripts/unity.py web` prepara el prefab etiquetado y genera el WebGL aislado.
- El build móvil debe probarse con Safari iOS usando la escena completa, una partida de sala y una transición entre dos sectores.
