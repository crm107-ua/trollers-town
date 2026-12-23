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
