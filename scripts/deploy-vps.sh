#!/bin/sh
# Despliegue automático de Trollers Town desde main.
# Cron sugerido: */5 * * * * /home/carlos/.local/share/trollers-town/deploy-vps.sh
set -eu

BASE="${DEPLOY_BASE:-/home/carlos/.local/share/trollers-town}"
LIVE="$BASE/0.9.0"
WEB="/var/www/html/trollers-town"
REPO="https://github.com/crm107-ua/trollers-town"
LOCK="$BASE/deploy.lock"
mkdir -p "$BASE"
mkdir -p "$LIVE" "$WEB"

exec 9>"$LOCK"
flock -n 9 || exit 0

SHA=$(git ls-remote "$REPO.git" refs/heads/main | awk 'NR == 1 {print $1}')
[ -n "$SHA" ] || exit 1
[ "${1:-}" = "--force" ] || [ "$(cat "$LIVE/deployed.commit" 2>/dev/null || true)" != "$SHA" ] || exit 0

echo "$(date -Is) desplegando $SHA"
TMP=$(mktemp -d "$BASE/.deploy.XXXXXX")
trap 'rm -rf "$TMP"' EXIT
RAW="$REPO/raw/$SHA"

curl -fsSL "$RAW/deploy/BUILD_COMMIT" -o "$TMP/BUILD_COMMIT"
BUILD_SHA=$(tr -d "[:space:]" < "$TMP/BUILD_COMMIT")
case "$BUILD_SHA" in
  "$SHA") ;;
  [0-9a-f]*)
    if curl -fsSL "https://api.github.com/repos/crm107-ua/trollers-town/compare/$BUILD_SHA...$SHA" -o "$TMP/compare.json"; then
      python3 - "$TMP/compare.json" <<'PYTHON'
import json, sys
data = json.load(open(sys.argv[1]))
files = [item["filename"] for item in data.get("files", [])]
runtime = ("Trollers Town/", "server/", "ProjectSettings/")
changed_runtime = [name for name in files if name.startswith(runtime)]
if changed_runtime:
    required = {"Builds/Paquetes/Trollers-Town-Web.zip", "deploy/production.sha256"}
    # The Go binary is required when the server itself changed. A client-only
    # Unity release can reuse the byte-identical server already tracked in the
    # repository, while still downloading it from the release tree below.
    if any(name.startswith("server/") for name in changed_runtime):
        required.add("deploy/trollers-server-linux-amd64")
    missing = sorted(required.difference(files))
    if missing:
        print("faltan artefactos para cambios de código: " + ", ".join(missing), file=sys.stderr)
        raise SystemExit(1)
PYTHON
    else
      echo "API de comparación no disponible, usando git diff local" >&2
      GIT_LFS_SKIP_SMUDGE=1 git clone --filter=blob:none --no-checkout --no-single-branch "$REPO.git" "$TMP/repo" >/dev/null
      CHANGED_FILES=$(git -C "$TMP/repo" diff --name-only "$BUILD_SHA" "$SHA")
      CHANGED_RUNTIME=$(printf '%s\n' "$CHANGED_FILES" | grep -E '^(Trollers Town/|server/|ProjectSettings/)' || true)
      if [ -n "$CHANGED_RUNTIME" ]; then
        contains_changed() { printf '%s\n' "$CHANGED_FILES" | grep -Fxq "$1"; }
        contains_changed "Builds/Paquetes/Trollers-Town-Web.zip" || { echo "falta Builds/Paquetes/Trollers-Town-Web.zip para cambios de código" >&2; exit 1; }
        contains_changed "deploy/production.sha256" || { echo "falta deploy/production.sha256 para cambios de código" >&2; exit 1; }
        if printf '%s\n' "$CHANGED_RUNTIME" | grep -q '^server/'; then
          contains_changed "deploy/trollers-server-linux-amd64" || { echo "falta deploy/trollers-server-linux-amd64 para cambios del servidor" >&2; exit 1; }
        fi
      fi
    fi
    ;;
  *) echo "BUILD_COMMIT inválido" >&2; exit 1 ;;
esac
curl -fsSL "$RAW/deploy/production.sha256" -o "$TMP/production.sha256"
EXPECTED_SERVER=$(awk '$2 == "trollers-server-linux-amd64" {print $1}' "$TMP/production.sha256")
EXPECTED_WEB=$(awk '$2 == "Trollers-Town-Web.zip" {print $1}' "$TMP/production.sha256")
curl -fsSL "$RAW/deploy/trollers-server-linux-amd64" -o "$TMP/trollers-server"
curl -fsSL "$RAW/Builds/Paquetes/Trollers-Town-Web.zip" -o "$TMP/web.zip"
printf '%s  %s\n%s  %s\n' "$EXPECTED_SERVER" "$TMP/trollers-server" "$EXPECTED_WEB" "$TMP/web.zip" | sha256sum -c -
LC_ALL=C file "$TMP/trollers-server" | grep -Eq 'ELF 64-bit.*x86-64' || {
  echo "el binario del servidor no es Linux amd64" >&2
  exit 1
}
curl -fsSL "$RAW/Trollers%20Town/Assets/Trollers/Resources/Armeros.json" -o "$TMP/Armeros.json"
curl -fsSL "$RAW/server/paredes.bin" -o "$TMP/paredes.bin"
test -s "$TMP/trollers-server" && test -s "$TMP/web.zip"
chmod 755 "$TMP/trollers-server"
unzip -q "$TMP/web.zip" -d "$TMP/web"
unzip -tq "$TMP/web.zip"

install -m755 "$TMP/trollers-server" "$LIVE/trollers-server"
install -m640 "$TMP/Armeros.json" "$LIVE/Armeros.json"
install -m640 "$TMP/paredes.bin" "$LIVE/paredes.bin"
for file in index.html favicon.svg CREDITOS.txt Apache-2.0.txt Anton-OFL.txt Callejero-Ibi.geojson LEEME.md Senales.json; do
  install -m644 "$TMP/web/$file" "$WEB/$file"
done
for file in Web.data.gz Web.framework.js.gz Web.loader.js Web.wasm.gz; do
  install -m644 "$TMP/web/Build/$file" "$WEB/Build/$file"
done
if [ -d "$TMP/web/Map" ]; then
  install -d -m755 "$WEB/Map"
  find "$WEB/Map" -maxdepth 1 -type f -delete
  find "$TMP/web/Map" -maxdepth 1 -type f -exec install -m644 {} "$WEB/Map/" \;
else
  rm -rf "$WEB/Map"
fi

if pm2 describe trollers-town >/dev/null 2>&1; then
  pm2 restart trollers-town >/dev/null
else
  GOMEMLIMIT=64MiB GOMAXPROCS=1 pm2 start "$LIVE/trollers-server" \
    --name trollers-town --interpreter none --cwd "$LIVE" --max-memory-restart 150M -- \
    -listen 127.0.0.1:4644 -web "$WEB" -sites "$LIVE/Armeros.json" -walls "$LIVE/paredes.bin" >/dev/null
fi
sleep 2
curl -fsS http://127.0.0.1:4644/health | grep -q '"version":"0.11.5"'
printf '%s\n' "$SHA" > "$LIVE/deployed.commit"
echo "$(date -Is) desplegado $SHA"
