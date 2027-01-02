# Trollers Town

Consulta [AGENTS.md](AGENTS.md) y [el relevo](docs/CONTINUIDAD.md) antes de trabajar.

## Estado de mapa y salas

El WebGL estable usa `runtimeWorld`. `Workshop.Web` deja la escena sin el prefab monolítico y `Friday` reconstruye la ciudad desde `Resources/IbiCartografia.bytes`. Escritorio crea el mapa completo. El perfil móvil crea primero un anillo continuo de terreno, carreteras, pendientes y puntos de interés alrededor de la plaza, con una altura de spawn resuelta por `Town.Ground` antes de activar el `CharacterController`.

`MobileMapSectorLoader`, `MapSectorCatalog` y `MapSectorExporter` son herramientas de la segunda fase. El cargador sectorizado está desactivado por defecto y el parámetro `tt_sectors=1` no debe usarse en producción. La prueba real en móvil detectó una transferencia de terreno incompleta después de varios segundos. Reactivarlo exige una solución que conserve el mismo suelo físico durante toda la transición y una prueba de permanencia en Safari iOS y Chrome Android.

La calidad móvil es adaptativa. El mundo, las carreteras, el relieve, las colisiones y las salas son los mismos. El servidor comparte las salas entre escritorio y móvil. La gestión de interés usa celdas de 24 m, estados completos cerca del jugador y marcadores ligeros a distancia. El cliente no crea avatares detallados fuera del radio cercano.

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

## Reglas para cambios futuros

- Conserva `IbiCartografia.bytes` y su `.meta` cuando cambies la cartografía.
- Regenera WebGL y sube la revisión de caché después de cada cambio de runtime.
- No mezcles un `.data`, un binario de servidor y un commit de código de revisiones distintas.
- Antes de publicar, prueba un arranque móvil limpio, Paseo libre, una pendiente, una carretera y dos clientes en la misma sala.
- Comprueba que el personaje conserva el suelo al cargar y al moverse.
- El binario de producción se genera con `GOOS=linux GOARCH=amd64 CGO_ENABLED=0` y debe ser ELF x86-64.
- `alfa-1.0` es el punto de rollback creado antes de esta etapa.
