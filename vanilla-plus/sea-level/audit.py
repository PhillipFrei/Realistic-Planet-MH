#!/usr/bin/env python3
import pathlib, subprocess, sys
HERE = pathlib.Path(__file__).resolve().parent

def extend(dest):
    p = dest / 'Audit.cs'
    s = p.read_text()
    old = 'Calls(install,"HarmonyLib.Harmony","Patch")==3'
    if s.count(old) != 2: raise ValueError('AP05 patch-count audit anchors changed')
    s = s.replace(old, 'Calls(install,"HarmonyLib.Harmony","Patch")==4')
    s = s.replace('"three patch targets"', '"four explicit geometry/elevation patch targets"').replace('"unchanged registration count"', '"one additional local elevation target"')
    old = 'r.DeclaringType.FullName.Contains("WorldGenStep")'
    allowed = '! (r.FullName == "!1& HarmonyLib.AccessTools/FieldRef`2<RimWorld.Planet.WorldGenStep_Terrain,Verse.Noise.ModuleBase>::Invoke(!0)")'
    if s.count(old) != 1: raise ValueError('AP05 terrain audit anchor changed')
    s = s.replace(old, '(' + old + ' && ' + allowed + ')')
    p.write_text(s + (HERE / 'AuditExtra.cs').read_text())

if __name__ == '__main__':
    dest = pathlib.Path(sys.argv[1]).resolve()
    if dest.exists() or dest.is_relative_to(HERE.parents[1]): raise ValueError('Require fresh external audit directory')
    subprocess.run([sys.executable,str(HERE.parent/'ap05/audit.py'),str(dest)],check=True)
    extend(dest)
