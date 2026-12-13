#!/usr/bin/env bash
# AP05 development build; references only read, all outputs in temporary workspace.
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd -P)
refs=$(cd "${1:?Usage: build-private.sh GAME_REFS}" && pwd -P)
work=$(mktemp -d "${TMPDIR:-/tmp}/mh-ap05.XXXXXX")
python3 "$here/prepare.py" "$work/Source"
mkdir -p "$work/tests" "$work/reference" "$work/metrics"
cp "$here/../ap04/Tests.cs" "$here/../ap04/Tests.csproj" "$work/tests/"
cp "$here/Reference.csproj" "$here/ReferenceMod.cs" "$here/WorldDiagnostics.cs" "$here/WorldMetrics.cs" "$work/reference/"
cp "$here/MetricTests.csproj" "$here/MetricTests.cs" "$here/WorldMetrics.cs" "$work/metrics/"
python3 "$here/audit.py" "$work/audit"
restore_args=()
if [[ -n "${NUGET_CONFIG:-}" ]]; then restore_args+=(--configfile "$NUGET_CONFIG"); fi
for spec in Source/VanillaPlus.csproj reference/Reference.csproj; do
  dotnet restore "$work/$spec" "${restore_args[@]}" -p:GameRefs="$refs"
  dotnet build "$work/$spec" --no-restore -c Release -warnaserror -p:GameRefs="$refs" -o "$work/$(dirname "$spec")-output"
done
dotnet restore "$work/tests/Tests.csproj" "${restore_args[@]}" -p:PortSource="$work/Source"
dotnet run --project "$work/tests/Tests.csproj" --no-restore -c Release -p:PortSource="$work/Source"
dotnet restore "$work/metrics/MetricTests.csproj" "${restore_args[@]}"
dotnet run --project "$work/metrics/MetricTests.csproj" --no-restore -c Release
dotnet restore "$work/audit/Audit.csproj" "${restore_args[@]}"
dotnet run --project "$work/audit/Audit.csproj" --no-restore -c Release -- "$refs/Assembly-CSharp.dll" "$work/Source-output/RealisticPlanetMH.dll" "$work/reference-output/MHVanillaReference.dll"
(cd "$here" && PYTHONDONTWRITEBYTECODE=1 python3 -m unittest -v test_compare)
echo "AP05 internal builds: $work/Source-output and $work/reference-output; not installation packages."
