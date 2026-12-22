#!/bin/bash
# SVG → PNG (2x çözünürlük). Kullanım: ./cevir.sh dosya.svg  (Google Chrome gerekir)
set -e
for f in "$@"; do
  w=$(grep -o 'width="[0-9]*"' "$f" | head -1 | tr -dc 0-9)
  h=$(grep -o 'height="[0-9]*"' "$f" | head -1 | tr -dc 0-9)
  tmp=$(mktemp -d)
  "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome" --headless=new --disable-gpu --no-first-run \
    --user-data-dir="$tmp" --hide-scrollbars --force-device-scale-factor=2 --window-size=$w,$h \
    --screenshot="$PWD/png/${f%.svg}.png" "file://$PWD/$f" >/dev/null 2>&1
  rm -rf "$tmp"; echo "png/${f%.svg}.png"
done
