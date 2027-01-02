#!/usr/bin/env bash
set -euo pipefail
export LC_ALL=C

inventory() {
    local revision=$1 file attribute name
    {
        git grep -zE '^[[:space:]]*\[(Test\]|Arguments\()' "$revision" -- 'tests/*.UnitTests/**/*.cs' || [[ $? == 1 ]]
    } | while IFS= read -r -d '' file && read -r attribute; do
        name=${file##*/}
        printf '%s\t%s\n' "${name%.cs}" "$attribute"
    done | sort
}

directory=$(mktemp -d)
trap 'rm -rf "$directory"' EXIT
base=$(git merge-base "$1" "$2")
inventory "$base" > "$directory/base"
inventory "$2" > "$directory/head"

comm -23 "$directory/base" "$directory/head" > "$directory/removed"
while IFS=$'\t' read -r name attribute; do
    if [[ $attribute == '[Test]' ]]; then
        printf '%s\n' "$name"
    elif grep -Fqx "$name"$'\t''[Test]' "$directory/head"; then
        printf '%s %s\n' "$name" "$attribute"
    fi
done < "$directory/removed"
