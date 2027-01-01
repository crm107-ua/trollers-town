# Mapa completo de Trollers Town

## Estado de producción

El navegador usa el `IbiUrbano.prefab` completo dentro de `Build/Web.data.gz`. El mismo archivo contiene las fachadas, las texturas, las carreteras, los desniveles, las cuestas y los colliders que se usan en escritorio. Esta configuración evita huecos durante el arranque y mantiene el recorrido completo en mobile.

`Workshop.Web` trabaja en `Builds/WebEditor` y genera las dos escenas WebGL con el prefab geográfico. El paquete Web contiene `index.html`, `Build/Web.loader.js`, `Build/Web.framework.js.gz`, `Build/Web.data.gz`, `Build/Web.wasm.gz` y las licencias. No debe contener `Map/catalog.json`, `map_shared` ni bundles regionales.

## Multijugador

Cada cliente carga su propia escena completa. El servidor continúa sincronizando posiciones y acciones por `/v1`. La geometría local no se envía al servidor y la presencia de jugadores remotos no depende de la carga de otro cliente.

## Memoria y Safari

La plantilla Web conserva la eliminación de `WebAssembly.promising` y `WebAssembly.Suspending`, el perfil `tt_mobile` / `tt_safari`, el DPR reducido, la interceptación de alertas y la recuperación controlada después de un OOM. Estas medidas protegen el arranque sin fragmentar el mapa.

## Verificación

- `python3 scripts/unity.py web`
- `python3 scripts/web.py --pack`
- `python3 scripts/check.py --packages`
- `go vet -mod=readonly ./...` y `go test -mod=readonly ./...` desde `server/`
- HTTP 200 para los cuatro recursos WebGL principales y handshake WebSocket `101` para `/v1`
- Prueba manual en Safari macOS e iOS con un recorrido por suelos, cuestas y carreteras
