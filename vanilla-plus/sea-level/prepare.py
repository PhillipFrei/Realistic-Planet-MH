#!/usr/bin/env python3
"""AP02: extend only pinned AP05 prepared sources, in a fresh work directory."""
import hashlib, pathlib, shutil, subprocess, sys, xml.etree.ElementTree as ET
HERE = pathlib.Path(__file__).resolve().parent
ROOT = HERE.parents[1]
BASE = {
    'Geometry.cs': 'fd7646760383a3853795f7acf6d2c9a9cc754b086962da84561992ea07d910cc',
    'GeometryHooks.cs': '54655cd0ae29e393bd9ec6b674ce9e077e4b02fe0786cdd853abf2e198ef50f2',
    'VanillaPlus.csproj': 'e8eaea4a6196db46f2bd8f6cbe06ea0386a7f670036f6d59010eda06358c40df',
}

def extend(dest):
    for name, digest in BASE.items():
        if hashlib.sha256((dest / name).read_bytes()).hexdigest() != digest:
            raise ValueError('AP05 source mismatch: ' + name)
    def edit(name, pairs):
        p = dest / name
        s = p.read_text()
        for old, new in pairs:
            if s.count(old) != 1: raise ValueError('Missing or ambiguous anchor: ' + name + ': ' + old)
            s = s.replace(old, new)
        p.write_text(s)
    edit('Geometry.cs', [
        ('    public string Name { get; }', '    public string Name { get; }\n    public SeaLevel SeaLevel { get; }\n    internal ElevationTransform Elevation { get; }'),
        ('private GeometryRequest(int grid, float coverage, string name)', 'private GeometryRequest(int grid, float coverage, string name, SeaLevel seaLevel)'),
        ('Grid = grid; Coverage = coverage; Name = name; current = this;', 'Elevation = ElevationTransform.Resolve(seaLevel);\n        Grid = grid; Coverage = coverage; Name = name; SeaLevel = seaLevel; current = this;'),
        ('Begin(int grid, float coverage, string name = "") => new(grid, coverage, name);', 'Begin(int grid, float coverage, string name = "", SeaLevel seaLevel = SeaLevel.Normal) => new(grid, coverage, name, seaLevel);'),
    ])
    edit('GeometryHooks.cs', [
        ('internal readonly RootGate Gate = new();', 'internal readonly RootGate Gate = new();\n        internal readonly ElevationScope Elevation = new(request.Elevation);\n        internal WorldGrid? RootGrid;'),
        ('            harmony.Patch(world,', '            var elevation = ElevationNoiseHook.Bind();\n            harmony.Patch(world,'),
        ('            harmony.Patch(direct, prefix: Hook(nameof(GridPrefix)));', '            harmony.Patch(direct, prefix: Hook(nameof(GridPrefix)));\n            harmony.Patch(elevation, postfix: new HarmonyMethod(typeof(ElevationNoiseHook), nameof(ElevationNoiseHook.Postfix)) { priority = Priority.Last });'),
        ('[Realistic Planet MH AP03] Geometry-only hooks registered: 3 targets. No RP2 generator.', '[Realistic Planet MH 0.2.3 AP03] Geometry and local elevation hooks registered: 4 targets. Sea-level policy available; UI still neutral.'),
        ('        if (!string.IsNullOrWhiteSpace(r.Name))', '        __state.Elevation.Verify(surface);\n        if (!string.IsNullOrWhiteSpace(r.Name))'),
        (' && overrideViewCenter.HasValue && overrideViewAngle.HasValue);', ' && overrideViewCenter.HasValue && overrideViewAngle.HasValue);\n        if (__state) active.RootGrid = __instance;'),
        ('    private static void GridPrefix(', '''    internal static void ApplyElevation(WorldGenStep_Terrain terrain, PlanetLayer layer)
    {
        var state = active;
        if (state == null || !state.Elevation.Enabled || !state.Gate.Applied ||
            state.RootGrid == null || !ReferenceEquals(Find.WorldGrid, state.RootGrid)) return;
        state.Elevation.Apply(state.RootGrid.Surface, layer, transform => ElevationNoiseHook.Apply(terrain, transform));
    }
    private static void GridPrefix('''),
    ])
    edit('VanillaPlus.csproj', [
        ('    <Compile Include="GeometryHooks.cs" />', '    <Compile Include="GeometryHooks.cs" />\n    <Compile Include="ElevationScope.cs" />\n    <Compile Include="ElevationNoiseHook.cs" />'),
    ])
    for name in ('ElevationScope.cs', 'ElevationNoiseHook.cs'):
        if (dest / name).exists(): raise ValueError('Unexpected preexisting module: ' + name)
        shutil.copyfile(HERE / name, dest / name)
    declared = [n.attrib["Include"] for n in ET.parse(dest / "VanillaPlus.csproj").getroot().iter("Compile")]
    if len(declared) != 17 or len(set(declared)) != 17 or set(declared) != {p.name for p in dest.glob("*.cs")}:
        raise ValueError("AP02 explicit source allowlist mismatch")

if __name__ == '__main__':
    if len(sys.argv) != 2: raise SystemExit('usage: prepare.py fresh-output-directory')
    dest = pathlib.Path(sys.argv[1]).resolve()
    if dest.exists() or dest.is_relative_to(ROOT.resolve()): raise ValueError('Require fresh external build directory')
    subprocess.run([sys.executable, str(ROOT / 'vanilla-plus/ap05/prepare.py'), str(dest)], check=True)
    extend(dest)
    print('PASS AP03 explicit scoped elevation extension')
