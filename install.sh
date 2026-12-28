#!/bin/sh
# Links every skill in ./skills into the global skill folders of Claude Code and Antigravity,
# so both tools see the same files and an edit here reaches both.
#
#   ./install.sh              link all skills
#   ./install.sh --uninstall  remove the links this script made (leaves anything else alone)
set -eu

repo=$(cd "$(dirname "$0")" && pwd)
claude_dir="${CLAUDE_CONFIG_DIR:-$HOME/.claude}/skills"
antigravity_dir="$HOME/.gemini/config/skills"

usage="usage: install.sh [--uninstall]"
if [ $# -gt 1 ]; then
  echo "$usage" >&2
  exit 2
fi

uninstall=false
case "${1:-}" in
  "") ;;
  --uninstall) uninstall=true ;;
  *) echo "unknown option: $1" >&2; echo "$usage" >&2; exit 2 ;;
esac

for target in "$claude_dir" "$antigravity_dir"; do
  for skill in "$repo"/skills/*/; do
    name=$(basename "$skill")
    link="$target/$name"
    if $uninstall; then
      # Only remove links that point back into this repo.
      if [ -L "$link" ] && [ "$(readlink "$link")" = "${skill%/}" ]; then
        rm "$link" && echo "removed $link"
      fi
      continue
    fi
    mkdir -p "$target"
    if [ -L "$link" ] && [ "$(readlink "$link")" = "${skill%/}" ]; then
      echo "ok      $link"
    elif [ -e "$link" ] || [ -L "$link" ]; then
      echo "skipped $link (something else is already there)"
    else
      ln -s "${skill%/}" "$link" && echo "linked  $link"
    fi
  done
done
