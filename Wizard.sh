#!/bin/sh
printf '\033c\033]0;%s\a' Wizard
base_path="$(dirname "$(realpath "$0")")"
"$base_path/Wizard.x86_64" "$@"
