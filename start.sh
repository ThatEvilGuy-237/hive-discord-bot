#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"

built=panel/dist/index.html
if [ ! -f "$built" ] || [ -n "$(find panel/src panel/public panel/index.html panel/package.json -newer "$built" -print -quit)" ]; then
  (cd panel && npm ci --ignore-scripts && npm run build)
fi

exec dotnet run --project bot --configuration Release -- "$@"
