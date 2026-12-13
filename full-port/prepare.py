#!/usr/bin/env python3
"""Prepare a separate test source tree; no edits to upstream or game references."""
import argparse, shutil, pathlib, xml.etree.ElementTree as ET
p=argparse.ArgumentParser(); p.add_argument('upstream',type=pathlib.Path); p.add_argument('out',type=pathlib.Path); a=p.parse_args()
if a.out.resolve().is_relative_to(a.upstream.resolve()): raise SystemExit('Output must be outside upstream')
if a.out.exists(): raise SystemExit('Output must not exist')
if not (a.upstream/'Source/RealisticPlanets2.csproj').is_file(): raise SystemExit('Missing RP2 upstream')
shutil.copytree(a.upstream,a.out,ignore=shutil.ignore_patterns('.git','bin','obj','*.dll'))
for f in (a.out/'Source').rglob('*.cs'):
    s=f.read_bytes(); t=s.replace(b'Koth.RealisticPlanets2',b'mh.realisticplanetmh').replace(b'rimworld.mod.koth.realisticplanets2',b'mh.realisticplanetmh.rp2').replace(b'RealisticPlanets_',b'RealisticPlanetMH_RP2_').replace(b'RealisticPlanets2_Presets',b'RealisticPlanetMH_RP2_WorldbuilderPresets')
    if t!=s: f.write_bytes(t)
# Preserve the original registration order and per-class catch behavior; add diagnostics.
f=a.out/'Source/Core/Controller.cs'; s=f.read_text(); s=s.replace('            // Apply all Harmony patches','            int patched = 0, skipped = 0, failed = 0;\n            // Apply all Harmony patches').replace('                        _harmony.CreateClassProcessor(type).Patch();','                        var methods = _harmony.CreateClassProcessor(type).Patch();\n                        if (methods == null || methods.Count == 0) skipped++;\n                        else { patched++; Log.Message("[Realistic Planet MH 0.2.0] Registered " + type.FullName + " (" + methods.Count + " targets)"); }').replace('                    RPLog.E($"Realistic Planets: Failed to patch {type.Name}: {e.Message}");','                    failed++;\n                    Log.Error("[Realistic Planet MH 0.2.0] Failed to register " + type.FullName + ": " + e);').replace('            if (DebugEnabled)\n                RPLog.D("[Core] Controller initialized, patches applied");','            Log.Message($"[Realistic Planet MH 0.2.0] Harmony classes: patched={patched}, skipped={skipped}, failed={failed}. Experimental full RP2 port; runtime acceptance pending.");\n            if (DebugEnabled)\n                RPLog.D("[Core] Controller initialized, patches applied");'); f.write_text(s)
# .NET 10 access checks: scope relaxation only to Assembly-CSharp, matching the original publicizer intent.
(a.out/'Source/AccessChecks.cs').write_text('''// MH adaptation for CoreCLR. Compile-time publicized reference is never shipped.
[assembly: System.Runtime.CompilerServices.IgnoresAccessChecksTo("Assembly-CSharp")]
namespace System.Runtime.CompilerServices
{
    [System.AttributeUsage(System.AttributeTargets.Assembly, AllowMultiple = true)]
    internal sealed class IgnoresAccessChecksToAttribute : System.Attribute
    {
        public IgnoresAccessChecksToAttribute(string assemblyName) { AssemblyName = assemblyName; }
        public string AssemblyName { get; }
    }
}
''')
main='''<Project Sdk="Microsoft.NET.Sdk">
 <PropertyGroup><TargetFramework>net10.0</TargetFramework><AssemblyName>RealisticPlanets2</AssemblyName><RootNamespace>Planets</RootNamespace><LangVersion>latest</LangVersion><GenerateAssemblyInfo>false</GenerateAssemblyInfo><GenerateDependencyFile>false</GenerateDependencyFile><Deterministic>true</Deterministic><DebugType>none</DebugType><Nullable>disable</Nullable><ImplicitUsings>disable</ImplicitUsings><UseSharedCompilation>false</UseSharedCompilation><NuGetAudit>false</NuGetAudit><OutputPath>$(MSBuildProjectDirectory)/../build-output/main/</OutputPath><AppendTargetFrameworkToOutputPath>false</AppendTargetFrameworkToOutputPath><AppendRuntimeIdentifierToOutputPath>false</AppendRuntimeIdentifierToOutputPath></PropertyGroup>
 <ItemGroup><Compile Remove="MapModeFramework_Shim/**"/><Reference Include="$(GameRefs)/Assembly-CSharp.dll;$(GameRefs)/UnityStubs.dll;$(GameRefs)/Waylith.dll;$(GameRefs)/0Harmony.dll;$(GameRefs)/com.rlabrecque.steamworks.net.dll"><Private>false</Private></Reference></ItemGroup>
 <Target Name="RequireRefs" BeforeTargets="ResolveReferences"><Error Condition="!Exists('$(GameRefs)/Assembly-CSharp.dll')" Text="Provide private 1.7 publicized compile references."/></Target>
</Project>
'''
shim='''<Project Sdk="Microsoft.NET.Sdk">
 <PropertyGroup><TargetFramework>net10.0</TargetFramework><AssemblyName>MapModeFramework</AssemblyName><RootNamespace>MapModeFramework</RootNamespace><GenerateAssemblyInfo>false</GenerateAssemblyInfo><GenerateDependencyFile>false</GenerateDependencyFile><Deterministic>true</Deterministic><DebugType>none</DebugType><Nullable>disable</Nullable><ImplicitUsings>disable</ImplicitUsings><UseSharedCompilation>false</UseSharedCompilation><NuGetAudit>false</NuGetAudit><OutputPath>$(MSBuildProjectDirectory)/../../build-output/shim/</OutputPath><AppendTargetFrameworkToOutputPath>false</AppendTargetFrameworkToOutputPath><AppendRuntimeIdentifierToOutputPath>false</AppendRuntimeIdentifierToOutputPath></PropertyGroup>
 <ItemGroup><Reference Include="$(GameRefs)/Assembly-CSharp.dll;$(GameRefs)/UnityStubs.dll;$(GameRefs)/Waylith.dll;$(GameRefs)/0Harmony.dll;$(GameRefs)/com.rlabrecque.steamworks.net.dll;$(MSBuildProjectDirectory)/../../build-output/main/RealisticPlanets2.dll"><Private>false</Private></Reference></ItemGroup>
</Project>
'''
(a.out/'Source/RealisticPlanets2.csproj').write_text(main); (a.out/'Source/MapModeFramework_Shim/MapModeFramework_Shim.csproj').write_text(shim)
root=ET.parse(a.out/'About/About.xml'); r=root.getroot(); r.find('name').text='Realistic Planet MH (RP2 full port 0.2.0 experimental)'; r.find('author').text='Kothliim (RP2 original); MH adaptation'; r.find('packageId').text='mh.realisticplanetmh'; v=r.find('supportedVersions'); v.clear(); ET.SubElement(v,'li').text='1.7'; r.find('description').text='Experimental full RP2 port for RimWorld 1.7. Original by Kothliim, CC BY-NC-SA 4.0; integrated MMF based on nozomemu (MIT). New disposable worlds only. Do not combine with original RP2 or standalone MMF. Original profiles not modified. Runtime acceptance and MH extensions pending.\n\n'+r.find('description').text; ET.SubElement(r.find('incompatibleWith'),'li').text='koth.realisticplanets2'; ET.indent(root); root.write(a.out/'About/About.xml',encoding='utf-8',xml_declaration=True)
(a.out/'About/PublishedFileId.txt').unlink(missing_ok=True)
(a.out/'loadFolders.xml').write_text('<?xml version="1.0" encoding="utf-8"?>\n<loadFolders><v1.7><li>/</li><li>1.7</li></v1.7></loadFolders>\n')
(a.out/'1.6').rename(a.out/'1.7')
print('Prepared',len(list((a.out/'Source').rglob('*.cs'))),'C# files (original 228 + access attribute)')
