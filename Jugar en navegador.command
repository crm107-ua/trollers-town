#!/bin/zsh
set -eu
cd -- "${0:A:h}"
if curl --fail --silent --max-time 2 http://127.0.0.1:8765/ | grep -q '<title>Trollers Town'; then
    open http://127.0.0.1:8765/
    exit
fi
exec python3 scripts/web.py --open
