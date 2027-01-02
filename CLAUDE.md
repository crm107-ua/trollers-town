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

## Mapa completo y bloqueo web mobile

El mapa WebGL usa el `IbiUrbano.prefab` completo dentro de `Build/Web.data.gz`. La geometría, los suelos, las cuestas, las carreteras y las colisiones son las mismas que en escritorio. El juego web móvil está desactivado para cualquier dispositivo móvil. No se deben reintroducir `MapSector*`, catálogos ni AssetBundles para esta línea de producción.

`Workshop.Web` compila las escenas desde una copia aislada y conserva el prefab monolítico. `BakedTown` y `Town.Attach` preparan la ciudad antes de que `Friday` cree la partida. Cada cliente de escritorio mantiene su escena local y recibe las posiciones remotas por `/v1`, sin depender de una cola de sectores.

`scripts/web/index.html` detecta Android, iPhone, iPad, iPod, iPadOS en modo escritorio, `navigator.userAgentData.mobile`, puntero táctil y superficies estrechas. En esos casos muestra el aviso de juego web móvil desactivado y termina antes de insertar `Build/Web.loader.js`. `tt_mobile` y `tt_safari` se mantienen como parámetros de perfil y no bloquean Safari de escritorio. El bloqueo cubre todos los dispositivos móviles. Solo se permite cargar Unity desde macOS, Windows o Linux de escritorio.

### Reglas para cambios futuros

- Conserva el mapa completo en el WebGL y verifica que el ZIP no contiene `Map/`.
- Mantén las protecciones JSPI, DPR, alertas y recuperación de memoria de `scripts/web/index.html`.
- Cambios de cartografía requieren regenerar WebGL, el ZIP, el binario y ambos ficheros de despliegue.
- Comprueba en Safari macOS el arranque, el recorrido de cuestas y carreteras y una sala con jugadores en posiciones distintas.
- El binario de producción se genera desde `server/` con `GOOS=linux GOARCH=amd64 CGO_ENABLED=0 go build -trimpath -o ../deploy/trollers-server-linux-amd64 .`. Verifica `file` antes de calcular `deploy/production.sha256`.
- En iOS, Android y tabletas táctiles comprueba el aviso de bloqueo y que no se descargan los artefactos WebGL.
