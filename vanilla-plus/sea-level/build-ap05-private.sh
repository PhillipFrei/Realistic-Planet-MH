#!/usr/bin/env bash
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd)
refs=$(cd "${1:?private read-only game reference directory required}" && pwd)
for name in Assembly-CSharp UnityStubs Waylith 0Harmony; do test -f "$refs/$name.dll"; done
work=$(mktemp -d)
echo "Private AP05-023 work directory: $work"
python3 "$here/ap05.py" "$work/main"
python3 "$here/audit.py" "$work/audit"
python3 "$here/ap04.py" --regression "$work/RegressionTests.cs"
mkdir -p "$work/reference" "$work/tests"
for file in Reference.csproj ReferenceMod.cs WorldDiagnostics.cs WorldMetrics.cs; do cp "$here/../ap05/$file" "$work/reference/"; done
for file in Tests.csproj Tests.cs ProfileTests.csproj ProfileTests.cs RegressionV3.csproj ProfileAudit.csproj ProfileAudit.cs SeaTests.csproj SeaTests.cs SeaAudit.csproj SeaAudit.cs; do cp "$here/$file" "$work/tests/"; done
python3 "$here/apply_faction_fix.py" "$work/main" "$work/tests/ProfileTests.cs"
restore() { if [[ -n ${NUGET_CONFIG:-} ]]; then dotnet restore "$1" --configfile "$NUGET_CONFIG" "${@:2}"; else dotnet restore "$@"; fi; }
for project in "$work/main/VanillaPlus.csproj" "$work/reference/Reference.csproj"; do
    restore "$project" -p:GameRefs="$refs"
    dotnet build "$project" -c Release --no-restore -warnaserror -p:GameRefs="$refs" -o "$(dirname "$project")/output"
done
for name in Tests ProfileTests RegressionV3 SeaTests; do
    project="$work/tests/$name.csproj"
    restore "$project" -p:PortSource="$work/main" -p:RegressionSource="$work/RegressionTests.cs"
    dotnet run --project "$project" -c Release --no-restore -p:PortSource="$work/main" -p:RegressionSource="$work/RegressionTests.cs"
done
restore "$work/audit/Audit.csproj"
dotnet run --project "$work/audit/Audit.csproj" -c Release --no-restore -- "$refs/Assembly-CSharp.dll" "$work/main/output/RealisticPlanetMH.dll" "$work/reference/output/MHVanillaReference.dll"
restore "$work/tests/ProfileAudit.csproj"
dotnet run --project "$work/tests/ProfileAudit.csproj" -c Release --no-restore -- "$work/main/output/RealisticPlanetMH.dll"
restore "$work/tests/SeaAudit.csproj"
dotnet run --project "$work/tests/SeaAudit.csproj" -c Release --no-restore -- "$work/main/output/RealisticPlanetMH.dll" "$work/reference/output/MHVanillaReference.dll"
(cd "$here" && PYTHONDONTWRITEBYTECODE=1 python3 -m unittest -v test_sea_compare)
echo "AP05-023 checks passed; internal build only, not for installation. $work"
