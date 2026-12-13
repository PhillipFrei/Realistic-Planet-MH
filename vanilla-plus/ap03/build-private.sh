#!/usr/bin/env bash
# AP03 internal geometry kernel; not an installation package.
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd -P)
refs=$(cd "${1:?Usage: build-private.sh GAME_REFS}" && pwd -P)
work=$(mktemp -d "${TMPDIR:-/tmp}/mh-ap03.XXXXXX")
python3 "$here/policy.py"
for d in Source tests audit; do
  mkdir -p "$work/$d"
  cp "$here/$d/"*.cs "$here/$d/"*.csproj "$work/$d/"
done
restore_args=()
if [[ -n "${NUGET_CONFIG:-}" ]]; then restore_args+=(--configfile "$NUGET_CONFIG"); fi
dotnet restore "$work/Source/VanillaPlus.csproj" "${restore_args[@]}" -p:GameRefs="$refs"
dotnet build "$work/Source/VanillaPlus.csproj" --no-restore -c Release -warnaserror -p:GameRefs="$refs" -o "$work/output"
for p in tests/Tests.csproj audit/Audit.csproj; do dotnet restore "$work/$p" "${restore_args[@]}"; done
dotnet run --project "$work/tests/Tests.csproj" --no-restore -c Release
dotnet run --project "$work/audit/Audit.csproj" --no-restore -c Release -- "$refs/Assembly-CSharp.dll" "$work/output/RealisticPlanetMH.dll"
echo "AP03 internal build: $work/output/RealisticPlanetMH.dll; not a release."
