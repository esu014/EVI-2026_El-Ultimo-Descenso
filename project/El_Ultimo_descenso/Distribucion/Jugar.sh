#!/bin/sh
set -eu
cd "$(dirname "$0")"
# El perfil estable se conserva entre versiones. La importación es opcional.
base=${XDG_CONFIG_HOME:-$HOME/.config}
export XDG_CONFIG_HOME="$base/ElUltimoDescenso"
mkdir -p "$XDG_CONFIG_HOME"
if [ "${1:-}" = "--importar-019" ]; then
    shift
    rel=unity3d/DefaultCompany/El_Ultimo_descenso
    src="$base/EVI-pruebas/0.19.0/$rel/progress-v1.json"
    dest="$XDG_CONFIG_HOME/$rel"
    if [ ! -s "$src" ]; then
        echo "No se encontró una partida de la v0.19.0." >&2
        exit 1
    fi
    mkdir -p "$dest"
    if [ -e "$dest/progress-v1.json" ] || [ -e "$dest/progress-v1.json.bak" ]; then
        echo "Ya hay progreso en el perfil estable. No se ha modificado." >&2
        exit 1
    fi
    cp -n "$src" "$dest/progress-v1.json"
fi
if [ "${1:-}" = "--ventana" ]; then
    shift
    exec ./ElUltimoDescenso.x86_64 -screen-fullscreen 0 -screen-width 1280 -screen-height 720 "$@"
fi
# Override the windowed resolution saved by Unity on the previous run.
size=$(xrandr --current 2>/dev/null | awk '
    $2 == "connected" {
        for (i=3; i<=NF; i++) if ($i ~ /^[0-9]+x[0-9]+[+-]/) {
            split($i, geometry, /[+-]/)
            if ($3 == "primary") { primary=geometry[1]; exit }
            if (!first) first=geometry[1]
        }
    }
    END { print primary ? primary : first }')
size=${size:-1920x1080}
exec ./ElUltimoDescenso.x86_64 -screen-fullscreen 1 -window-mode borderless \
    -screen-width "${size%x*}" -screen-height "${size#*x}" "$@"
