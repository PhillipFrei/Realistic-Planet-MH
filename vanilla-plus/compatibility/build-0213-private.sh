#!/usr/bin/env bash
# Build/audit the exact overlay against PRIVATE user-owned references. Do not copy game/foreign mod DLLs into GitHub.
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd)
sea="$here/../sea-level"
refs=$(cd "${1:?private read-only game reference directory required}" && pwd)
for name in Assembly-CSharp UnityStubs Waylith 0Harmony; do test -f "$refs/$name.dll"; done
# On macOS /var and /tmp are symlinks. Use a canonical scratch path so
# the existing profile anti-redirection checks run without false positives.
TMPDIR=$(cd "${TMPDIR:-/tmp}" && pwd -P)
export TMPDIR
work=$(mktemp -d)
echo "Private AP11d work directory: $work"
python3 "$sea/ap05.py" "$work/main"
python3 "$sea/audit.py" "$work/audit"
python3 "$sea/ap04.py" --regression "$work/RegressionTests.cs"
mkdir -p "$work/reference" "$work/tests"
for file in Reference.csproj ReferenceMod.cs WorldDiagnostics.cs WorldMetrics.cs; do cp "$sea/../ap05/$file" "$work/reference/"; done
for file in Tests.csproj Tests.cs ProfileTests.csproj ProfileTests.cs RegressionV3.csproj ProfileAudit.csproj ProfileAudit.cs SeaTests.csproj SeaTests.cs SeaAudit.csproj SeaAudit.cs; do cp "$sea/$file" "$work/tests/"; done
cp "$here"/CaveTests.{cs,csproj} "$here"/CaveAudit.{cs,csproj} "$work/tests/"
cp "$here"/TiltTests.{cs,csproj} "$work/tests/"
cp "$here"/DensityTests.{cs,csproj} "$here"/DensityProbe.{cs,csproj} "$work/tests/"
cp "$here"/MountainTests.{cs,csproj} "$work/tests/"
cp "$here"/AP025Tests.{cs,csproj} "$here"/AP029Audit.{cs,csproj} "$work/tests/"
python3 "$sea/apply_faction_fix.py" "$work/main" "$work/tests/ProfileTests.cs"
python3 "$here/prepare_0213.py" "$work/main"
python3 "$here/tests_0212.py" "$work/tests"
restore() { if [[ -n ${NUGET_CONFIG:-} ]]; then dotnet restore "$1" --configfile "$NUGET_CONFIG" "${@:2}"; else dotnet restore "$@"; fi; }
for project in "$work/main/VanillaPlus.csproj" "$work/reference/Reference.csproj"; do
    restore "$project" -p:GameRefs="$refs"
    dotnet build "$project" -c Release --no-restore -warnaserror -p:GameRefs="$refs" -o "$(dirname "$project")/output"
done
for name in Tests ProfileTests RegressionV3 SeaTests AP025Tests MountainTests DensityTests TiltTests CaveTests; do
    project="$work/tests/$name.csproj"
    restore "$project" -p:PortSource="$work/main" -p:RegressionSource="$work/RegressionTests.cs"
    dotnet run --project "$project" -c Release --no-restore -p:PortSource="$work/main" -p:RegressionSource="$work/RegressionTests.cs"
done
restore "$work/audit/Audit.csproj"
dll="$work/main/output/RealisticPlanetMH.dll"
reference="$work/reference/output/MHVanillaReference.dll"
restore "$work/tests/DensityProbe.csproj" -p:GameRefs="$refs" -p:ModPath="$dll"
dotnet run --project "$work/tests/DensityProbe.csproj" -c Release --no-restore -p:GameRefs="$refs" -p:ModPath="$dll"
dotnet run --project "$work/audit/Audit.csproj" -c Release --no-restore -- "$refs/Assembly-CSharp.dll" "$dll" "$reference"
for name in ProfileAudit SeaAudit AP029Audit; do
    project="$work/tests/$name.csproj"
    restore "$project"
    case "$name" in AP029Audit) extra="$refs/Assembly-CSharp.dll";; *) extra="$reference";; esac
    dotnet run --project "$project" -c Release --no-restore -- "$dll" "$extra"
done
(cd "$sea" && PYTHONDONTWRITEBYTECODE=1 python3 -m unittest -v test_sea_compare)
if [[ -n ${2:-} ]]; then
    restore "$work/tests/CaveAudit.csproj"
    dotnet run --project "$work/tests/CaveAudit.csproj" -c Release --no-restore -- "$2" "$refs/Assembly-CSharp.dll" "$dll"
fi
python3 "$here/test_ap11d.py" "$work/main"
python3 "$here/package_0213.py" "$dll" "$work/main" "$work/package"
echo "Private package: $work/package"
