# Trollers Town

Consulta [AGENTS.md](AGENTS.md) y [el relevo](docs/CONTINUIDAD.md) antes de trabajar.

## Regla de entrega obligatoria

Antes de confirmar cualquier cambio que afecte a Unity, `Trollers Town/`, `server/` o `ProjectSettings/`, compila y empaqueta la entrega completa. El VPS no tiene Unity y no puede reparar un WebGL antiguo por sí mismo.

```sh
python3 scripts/unity.py web
python3 scripts/web.py --pack
(cd server && CGO_ENABLED=0 GOOS=linux GOARCH=amd64 go build -mod=readonly -trimpath -ldflags '-s -w' -o ../deploy/trollers-server-linux-amd64 .)
printf '%s\n' "$(git rev-parse HEAD)" > deploy/BUILD_COMMIT
printf '%s  %s\n' "$(sha256sum deploy/trollers-server-linux-amd64 | awk '{print $1}')" trollers-server-linux-amd64 > deploy/production.sha256
printf '%s  %s\n' "$(sha256sum Builds/Paquetes/Trollers-Town-Web.zip | awk '{print $1}')" Trollers-Town-Web.zip >> deploy/production.sha256
python3 scripts/check.py --packages
(cd server && go vet -mod=readonly ./... && go test -mod=readonly ./...)
```

No hagas el commit hasta que todos esos pasos pasen. El commit debe incluir el código, el ZIP WebGL, `deploy/trollers-server-linux-amd64`, `deploy/BUILD_COMMIT` y `deploy/production.sha256`. El cron valida hashes y bloquea una publicación si el código requiere artefactos que no se han regenerado.

## Arquitectura de mapa y salas mobile

El mapa WebGL se sirve por AssetBundles externos. `Workshop.Web` genera una copia aislada con un ancla ligera de `IbiUrbano`, el catálogo `Builds/Web/Map/catalog.json`, `map_shared` y bundles regionales. El radio de sector es 192 metros. El escritorio mantiene el anillo visible y la precarga configurada. Cuando se usan bundles externos, `MapSectorStreamer` desactiva los lotes horneados del prefab para impedir que el mapa antiguo se renderice debajo del sector actual. El arranque WebGL móvil y Safari carga `q0,r0` como única región residente. El plano de emergencia y el prefab horneado permanecen visibles hasta que el sector procesado presenta un MeshCollider de capa 8 bajo el jugador. Al avanzar, la nueva zona se solicita de forma secuencial y la anterior se libera tras confirmar el suelo. WebGL de escritorio mantiene hasta dos sectores del anillo de radio 1, con una sola descarga simultánea, hashes del catálogo, reintentos transitorios y liberación de regiones alejadas. Cada sector se empaqueta en su propio AssetBundle para reducir la memoria retenida. El plano de emergencia desaparece únicamente cuando el raycast confirma el terreno real, y reaparece durante cualquier transición sin suelo. El prefab horneado se conserva visible hasta confirmar el primer AssetBundle y las URLs del catálogo y los bundles llevan la revisión del paquete para descartar cachés antiguos.

El streaming es estrictamente local a cada jugador. En una sala multijugador, cada cliente calcula su propia región a partir de su jugador local y puede tener una cola de bundles distinta. No se envían al servidor eventos de carga, descarga, visibilidad o colisión de sectores. El servidor `/v1` sigue sincronizando posiciones y acciones en metros locales. La simulación y la presencia de jugadores remotos no pueden depender de que el bundle local haya terminado de cargar.

### Reglas para cambios futuros

- Mantén `MapSectorAssetLoader` fuera del protocolo de sala y no conviertas la carga local en una barrera para otros clientes.
- Cambios de cartografía requieren regenerar WebGL, el ZIP, el binario y ambos ficheros de despliegue. Evita mezclar un catálogo con un player o un servidor de otra versión.
- Comprueba en mobile el arranque, la precarga antes de cruzar una frontera, la liberación de regiones anteriores y una sala con jugadores en regiones distintas.
- El navegador integrado puede no implementar WebGL 2. La verificación definitiva debe hacerse en Safari macOS e iOS con el paquete publicado.
- El binario de producción se genera siempre desde `server/` con `GOOS=linux GOARCH=amd64 CGO_ENABLED=0 go build -trimpath -o ../deploy/trollers-server-linux-amd64 .`. Verifica que `file` indique `ELF 64-bit ... x86-64` antes de calcular `deploy/production.sha256`. El despliegue bloquea binarios Mach-O de macOS.
- Safari usa la ruta táctil sin JSPI mediante la eliminación de `WebAssembly.promising` y `WebAssembly.Suspending` en `scripts/web/index.html`. La página etiqueta el navegador con `tt_mobile` o `tt_safari`, limita el DPR, intercepta el `alert` de Emscripten y solo permite una recarga automática al perfil ligero después de un OOM. El perfil WebGL móvil y Safari inicia solo `q0,r0`, mantiene el fallback hasta que un raycast bajo el jugador confirme el MeshCollider de capa 8 y lo reactiva después de cualquier `Warp` o transición sin suelo. El perfil de escritorio precarga hasta dos sectores cercanos, mantiene una sola descarga simultánea, vacía las peticiones obsoletas al cambiar de hexágono y libera las regiones alejadas después de tener la siguiente zona disponible. `IbiFacades` elimina también las mallas y tiles generados de un sector expulsado. El plano de emergencia actúa como suelo mientras la zona real termina de llegar y desaparece al instanciarla.
- Unity 6000.7.1f1 puede fijar el heap inicial en 256 MB aunque se solicite menos. Usa `maximumMemorySize=512`, crecimiento geométrico con tope de 64 MB y valida el arranque en Safari macOS e iOS después de modificar memoria, escenas o bundles.
