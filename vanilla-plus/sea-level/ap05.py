#!/usr/bin/env python3
"""AP05 read-only diagnostics overlay; main only, reference remains schema 1."""
import hashlib, pathlib, shutil, subprocess, sys, xml.etree.ElementTree as ET
HERE=pathlib.Path(__file__).resolve().parent
BASE={
    'WorldDiagnostics.cs':'51c928af217e39606a7fa8413370ac847ee46256a00855985ccd491d4db645d2',
    'GeometryHooks.cs':'aaaf29a8871fc3a8cd43ea7ba524b03a02e6ae185e578f981bda6575b7b99644',
    'VanillaPlus.csproj':'8d1b9a5d9cd8441fe26b1458ab5ef3555179f32962ddb61c470907a5db178abc',
}
def extend(dest):
    for name,digest in BASE.items():
        if hashlib.sha256((dest/name).read_bytes()).hexdigest()!=digest: raise ValueError('AP04 source mismatch: '+name)
    def edit(name,pairs):
        p=dest/name; s=p.read_text()
        for a,b in pairs:
            if s.count(a)!=1: raise ValueError('Missing or ambiguous anchor: '+name+': '+a)
            s=s.replace(a,b)
        p.write_text(s)
    edit('WorldDiagnostics.cs',[
        ('string mode, long started)', 'string mode, long started, GeometryRequest? request = null, ElevationScope? scope = null)'),
        ('using var metrics = new WorldMetrics();','using var metrics = new WorldMetrics();\n            var waterMetrics = new WaterMetrics();'),
        ('                metrics.Add(i, tile.tile.tileId, tile.PrimaryBiome?.defName ?? "<missing>", tile.hilliness.ToString(), tile.WaterCovered,','                string biome = tile.PrimaryBiome?.defName ?? "<missing>";\n                bool water = tile.WaterCovered;\n                waterMetrics.Add(biome, water, tile.elevation);\n                metrics.Add(i, tile.tile.tileId, biome, tile.hilliness.ToString(), water,'),
        ('schema = 1, mode,','schema = 2, mode,'),
        ('metrics = metrics.Report(),','metrics = metrics.Report(), sea = SeaDiagnostics.Report(request, scope), water = waterMetrics.Report(),'),
    ])
    edit('GeometryHooks.cs', [
        ('WorldDiagnostics.Capture(__result, r.Grid, "vanilla-plus", __state.Started);','WorldDiagnostics.Capture(__result, r.Grid, "vanilla-plus", __state.Started, r, __state.Elevation);'),
        ('0.2.3 AP04] Geometry and local elevation hooks registered: 4 targets. Sea-level UI enabled.', '0.2.3 AP05] Geometry and local elevation hooks registered: 4 targets. Sea-level diagnostics enabled.'),
    ])
    edit('VanillaPlus.csproj',[('<Compile Include="WorldDiagnostics.cs" />','<Compile Include="WorldDiagnostics.cs" />\n    <Compile Include="SeaDiagnostics.cs" />')])
    shutil.copyfile(HERE/'SeaDiagnostics.cs',dest/'SeaDiagnostics.cs')
    declared=[n.attrib['Include'] for n in ET.parse(dest/'VanillaPlus.csproj').getroot().iter('Compile')]
    if len(declared)!=18 or len(set(declared))!=18 or set(declared)!={p.name for p in dest.glob('*.cs')}: raise ValueError('AP05 allowlist mismatch')
    print('PASS AP05 sea-level diagnostics overlay: 18 explicit sources')
if __name__=='__main__':
    dest=pathlib.Path(sys.argv[1]).resolve()
    subprocess.run([sys.executable,str(HERE/'ap04.py'),str(dest)],check=True)
    extend(dest)
