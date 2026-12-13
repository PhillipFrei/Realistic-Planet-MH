#!/usr/bin/env bash
# Only use private references for compilation; do not install this AP02 kernel.
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd -P)
refs=$(cd "${1:?Usage: build-private.sh GAME_REFS [previous-RP2-dll]}" && pwd -P)
work=$(mktemp -d "${TMPDIR:-/tmp}/mh-ap02.XXXXXX")
python3 "$here/policy.py"
mkdir -p "$work/Source" "$work/audit"
cp "$here/Source/VanillaPlusMod.cs" "$here/Source/VanillaPlus.csproj" "$work/Source/"
cp "$here/audit/Program.cs" "$here/audit/audit.csproj" "$work/audit/"
restore_args=()
if [[ -n "${NUGET_CONFIG:-}" ]]; then restore_args+=(--configfile "$NUGET_CONFIG"); fi
dotnet restore "$work/Source/VanillaPlus.csproj" "${restore_args[@]}" -p:GameRefs="$refs"
dotnet build "$work/Source/VanillaPlus.csproj" --no-restore -c Release -warnaserror -p:GameRefs="$refs" -o "$work/output"
dotnet restore "$work/audit/audit.csproj" "${restore_args[@]}"
audit_args=("$work/output/RealisticPlanetMH.dll")
if [[ $# -ge 2 ]]; then audit_args+=("$2"); fi
dotnet run --project "$work/audit/audit.csproj" --no-restore -- "${audit_args[@]}"
python3 "$here/policy.py" --stage "$work/output/RealisticPlanetMH.dll" "$work/stage/RealisticPlanetMH"
dotnet run --project "$work/audit/audit.csproj" --no-restore -- "$work/stage/RealisticPlanetMH/1.7/Assemblies/RealisticPlanetMH.dll"
# Negative control: old assembly must never pass the new-runtime audit.
if [[ $# -ge 2 ]]; then
  if dotnet run --project "$work/audit/audit.csproj" --no-restore -- "$2" > "$work/rejection.log" 2>&1; then
    echo 'FAIL: old RP2 assembly passed audit' >&2; exit 1
  fi
  grep -q 'Unexpected assembly identity' "$work/rejection.log"
  echo 'PASS: old RP2 binary rejected.'
fi
echo "Verified AP02 internal stage: $work/stage/RealisticPlanetMH (not a release)"
