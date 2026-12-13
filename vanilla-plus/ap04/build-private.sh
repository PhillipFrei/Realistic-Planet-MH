#!/usr/bin/env bash
# AP04 development build, not a released or installable mod.
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd -P)
refs=$(cd "${1:?Usage: build-private.sh GAME_REFS}" && pwd -P)
work=$(mktemp -d "${TMPDIR:-/tmp}/mh-ap04.XXXXXX")
python3 "$here/prepare.py" "$work/Source"
mkdir -p "$work/tests" "$work/audit"
cp "$here/Tests.cs" "$here/Tests.csproj" "$work/tests/"
cp "$here/Audit.cs" "$here/Audit.csproj" "$work/audit/"
restore_args=()
if [[ -n "${NUGET_CONFIG:-}" ]]; then restore_args+=(--configfile "$NUGET_CONFIG"); fi
dotnet restore "$work/Source/VanillaPlus.csproj" "${restore_args[@]}" -p:GameRefs="$refs"
dotnet build "$work/Source/VanillaPlus.csproj" --no-restore -c Release -warnaserror -p:GameRefs="$refs" -o "$work/output"
dotnet restore "$work/tests/Tests.csproj" "${restore_args[@]}" -p:PortSource="$work/Source"
dotnet run --project "$work/tests/Tests.csproj" --no-restore -c Release -p:PortSource="$work/Source"
dotnet restore "$work/audit/Audit.csproj" "${restore_args[@]}"
dotnet run --project "$work/audit/Audit.csproj" --no-restore -c Release -- "$refs/Assembly-CSharp.dll" "$work/output/RealisticPlanetMH.dll"
echo "AP04 internal build: $work/output/RealisticPlanetMH.dll; not a release."
