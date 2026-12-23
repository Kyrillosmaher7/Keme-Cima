#!/bin/sh
# Writes /env-config.js from the container environment so ONE image can run in every environment.
set -eu
out=/usr/share/nginx/html/env-config.js
esc() { printf '%s' "$1" | sed 's/\\/\\\\/g; s/"/\\"/g'; }
{
  echo "window.__ENV__ = {"
  for key in VITE_API_HOST VITE_API_PREFIX VITE_API_TIMEOUT_MS VITE_FACEBOOK_APP_ID; do
    # printenv succeeds for set-but-empty variables, which matters: VITE_API_HOST="" means "same origin".
    if printenv "$key" >/dev/null 2>&1; then
      printf '  %s: "%s",\n' "$key" "$(esc "$(printenv "$key")")"
    fi
  done
  echo "};"
} > "$out"
echo "env-config.js written ($(grep -c ':' "$out") values)"
