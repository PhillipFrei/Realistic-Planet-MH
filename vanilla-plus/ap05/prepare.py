#!/usr/bin/env python3
"""AP05 builds on the verified AP04 preparation, never edits its sources."""
import pathlib, shutil, subprocess, sys, xml.etree.ElementTree as ET
here = pathlib.Path(__file__).resolve().parent
out = pathlib.Path(sys.argv[1]).resolve()
subprocess.run([sys.executable, str(here.parent/'ap04'/'prepare.py'), str(out)], check=True)
for name in ('WorldMetrics.cs','WorldDiagnostics.cs'):
    shutil.copyfile(here/name, out/name)
p = out/'GeometryHooks.cs'
s = p.read_text()
def replace(a,b):
    global s
    assert s.count(a)==1, a
    s=s.replace(a,b)
replace('internal readonly RootGate Gate = new();','internal readonly RootGate Gate = new();\n        internal readonly long Started = System.Diagnostics.Stopwatch.GetTimestamp();')
replace('        if (__state == null) return;\n        var r = __state.Request;', '''        if (__state == null)
        {
            WorldDiagnostics.Capture(__result, -1, "native-unscoped", 0);
            return;
        }
        var r = __state.Request;''')
replace('geometry contract passed (not full world acceptance).\");','geometry contract passed (not full world acceptance).\");\n        WorldDiagnostics.Capture(__result, r.Grid, "vanilla-plus", __state.Started);')
replace('        if (__state != null && ReferenceEquals(active, __state)) active = null;','        if (__state != null && ReferenceEquals(active, __state)) active = null;\n        WorldDiagnostics.Failure(__exception);')
p.write_text(s)
p=out/'VanillaPlus.csproj'; t=ET.parse(p); group=t.getroot().find('ItemGroup')
for name in ('WorldMetrics.cs','WorldDiagnostics.cs'): ET.SubElement(group,'Compile',Include=name)
ET.indent(t); t.write(p,encoding='unicode')
assert {p.name for p in out.glob('*.cs')} == {n.attrib['Include'] for n in group.findall('Compile')}
print('AP05 prepared: 15 explicit sources; existing patch targets unchanged.')
