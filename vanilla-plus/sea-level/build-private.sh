#!/usr/bin/env bash
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd)
refs=$(cd "${1:?private read-only game reference directory required}" && pwd)
for name in Assembly-CSharp UnityStubs Waylith 0Harmony; do test -f "$refs/$name.dll"; done
work=$(mktemp -d)
echo "Private AP03 work directory: $work"
python3 "$here/prepare.py" "$work/main"
python3 "$here/audit.py" "$work/audit"
mkdir -p "$work/reference" "$work/tests" "$work/ap04"
for file in Reference.csproj ReferenceMod.cs WorldDiagnostics.cs WorldMetrics.cs; do cp "$here/../ap05/$file" "$work/reference/"; done
cp "$here/Tests.csproj" "$here/Tests.cs" "$here/Regression.csproj" "$work/tests/"
cp "$here/../ap04/Tests.cs" "$work/ap04/"
restore() { if [[ -n ${NUGET_CONFIG:-} ]]; then dotnet restore "$1" --configfile "$NUGET_CONFIG" "${@:2}"; else dotnet restore "$@"; fi; }
for project in "$work/main/VanillaPlus.csproj" "$work/reference/Reference.csproj"; do
    restore "$project" -p:GameRefs="$refs"
    dotnet build "$project" -c Release --no-restore -warnaserror -p:GameRefs="$refs" -o "$(dirname "$project")/output"
done
for project in "$work/tests/Tests.csproj" "$work/tests/Regression.csproj"; do
    restore "$project" -p:PortSource="$work/main"
    dotnet run --project "$project" -c Release --no-restore -p:PortSource="$work/main"
done
restore "$work/audit/Audit.csproj"
dotnet run --project "$work/audit/Audit.csproj" -c Release --no-restore -- "$refs/Assembly-CSharp.dll" "$work/main/output/RealisticPlanetMH.dll" "$work/reference/output/MHVanillaReference.dll"
echo "AP03 checks passed; internal build only, not for installation. $work"
