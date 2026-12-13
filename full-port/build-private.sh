#!/usr/bin/env bash
# Private game-reference build. All outputs live under a fresh temporary directory.
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd -P)
root=$(cd "$here/.." && pwd -P)
refs=$(cd "${1:?Usage: build-private.sh PRIVATE_GAME_REFS}" && pwd -P)
work=$(mktemp -d "${TMPDIR:-/tmp}/rp2-full-port.XXXXXX")
mkdir "$work/original-refs" "$work/compile-refs"
for f in Assembly-CSharp.dll UnityStubs.dll Waylith.dll 0Harmony.dll com.rlabrecque.steamworks.net.dll; do
  cp "$refs/$f" "$work/original-refs/$f"
  if [[ "$f" != Assembly-CSharp.dll ]]; then cp "$refs/$f" "$work/compile-refs/$f"; fi
done
restore_args=()
if [[ -n "${NUGET_CONFIG:-}" ]]; then restore_args+=(--configfile "$NUGET_CONFIG"); fi
# Use an isolated copy even for the helper projects (obj/bin are not written to the source input).
cp -R "$here/publicizer" "$work/publicizer"
cp -R "$here/audit" "$work/audit"
python3 "$here/prepare.py" "$root/upstream/RP2" "$work/port"
python3 "$here/verify.py" "$root/upstream/RP2" "$work/port"
patch -p1 -d "$work/port" < "$here/patch021.diff"
dotnet restore "$work/publicizer/publicizer.csproj" "${restore_args[@]}"
dotnet run --project "$work/publicizer/publicizer.csproj" --no-restore -- "$work/original-refs/Assembly-CSharp.dll" "$work/compile-refs/Assembly-CSharp.dll"
for p in RealisticPlanets2.csproj MapModeFramework_Shim/MapModeFramework_Shim.csproj; do
  dotnet restore "$work/port/Source/$p" "${restore_args[@]}" -p:GameRefs="$work/compile-refs"
  dotnet build "$work/port/Source/$p" --no-restore -c Release -p:GameRefs="$work/compile-refs" -warnaserror
done
dotnet restore "$work/audit/audit.csproj" "${restore_args[@]}"
dotnet run --project "$work/audit/audit.csproj" --no-restore -- "$work/original-refs" "$work/port/build-output/main/RealisticPlanets2.dll" "$work/port/build-output/shim/MapModeFramework.dll"
echo "Private build output: $work/port/build-output; no runtime acceptance implied."
