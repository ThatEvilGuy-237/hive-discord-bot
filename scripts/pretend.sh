#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."

discord=127.0.0.1:8226
dotnet run --project sdk/tests/PretendDiscord -- "http://$discord" &
trap 'kill %1' EXIT
until (exec 3<>"/dev/tcp/${discord/://}") 2>/dev/null; do sleep 0.3; done

./start.sh --DiscordApi "http://$discord/api/v10/" --DiscordLive "ws://$discord/live" --Data data/pretend "$@"
