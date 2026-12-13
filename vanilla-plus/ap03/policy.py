import pathlib, xml.etree.ElementTree as ET
root = pathlib.Path(__file__).resolve().parent / 'Source'
expected = {'Geometry.cs', 'GeometryHooks.cs', 'VanillaPlusMod.cs', 'VanillaPlus.csproj'}
assert {p.name for p in root.iterdir() if p.name not in {'bin','obj'}} == expected
assert all((root / p).is_file() and not (root / p).is_symlink() for p in expected)
p = ET.parse(root / 'VanillaPlus.csproj').getroot()
assert p.attrib == {'Sdk':'Microsoft.NET.Sdk'}
assert p.findtext('PropertyGroup/EnableDefaultItems') == 'false'
assert p.findtext('PropertyGroup/EnableDefaultCompileItems') == 'false'
assert {x.attrib['Include'] for x in p.findall('.//Compile')} == expected - {'VanillaPlus.csproj'}
assert [x.attrib for x in p.findall('.//Reference')] == [{'Include':'Assembly-CSharp;UnityStubs;Waylith;0Harmony'}]
assert p.findtext('.//Reference/HintPath') == '$(GameRefs)/%(Identity).dll'
assert p.findtext('.//Reference/Private') == 'false'
assert not any(p.findall('.//' + tag) for tag in ('Import','ProjectReference','PackageReference','Exec','EmbeddedResource','Content'))
print('PASS: AP03 explicit sources and private reference allowlist; no RP2 or XML assets.')
