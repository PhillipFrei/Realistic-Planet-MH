import prepare_028
from prepare_028 import p,HERE,edit,shutil
shutil.copyfile(HERE/'DensityHooks.cs',p/'DensityHooks.cs')
edit(p,'VanillaPlus.csproj',[('<Compile Include="Mountains.cs" />','<Compile Include="Mountains.cs" /><Compile Include="DensityHooks.cs" />')])
edit(p,'VanillaPlusMod.cs',[('Mountains.Install();','Mountains.Install(); DensityHooks.Install();')])
edit(p,'GeometryHooks.cs',[('0.2.8 AP06','0.2.9 AP07-08')])
keys=['RiverDensity','AncientRoadDensity','FactionRoadDensity']
fields=[k[0].lower()+k[1:] for k in keys]
join=', '.join
edit(p,'Geometry.cs',[('    public int Grid { get; }','    internal float '+join(k+'=1f' for k in keys)+';\n    public int Grid { get; }')])
with (p/'Geometry.cs').open('a') as f:f.write('\n'+(HERE/'DensityMath.cs').read_text())
edit(p,'WorldPresetStore.cs',[
('float MountainFrequency=1f);','float MountainFrequency=1f, '+join('float '+k+'=1f' for k in keys)+');'),
('e.Attribute("mountainFrequency") ?? 1f));','e.Attribute("mountainFrequency") ?? 1f, '+join(f'(float?)e.Attribute("{v}") ?? 1f' for v in fields)+'));'),
('        if (!float.IsFinite(p.MountainHeight)', '        if ('+' || '.join('!DensityMath.Valid(p.'+k+')' for k in keys)+') throw new InvalidDataException("Invalid river or road density");\n        if (!float.IsFinite(p.MountainHeight)'),
('e.Add(new XAttribute("mountainHeight",','e.Add('+join(f'new XAttribute("{v}",p.{k})' for k,v in zip(keys,fields))+');\n            e.Add(new XAttribute("mountainHeight",')])
edit(p,'LegacyProfiles.cs',[('archive.Digest));','archive.Digest, '+join(f'{k}: XmlConvert.ToSingle(Field("{v}","1"))' for k,v in zip(keys,fields))+'));')])
edit(p,'Rp2WorldPresetArchive.cs',[('native parameters and sea level.', 'native parameters, sea level, river and road densities.')])
edit(p,'WorldCreationPage.cs',[
('    private float mountainHeight=', '    private float '+join(v+'=1f' for v in fields)+';\n    private float mountainHeight='),
('seaLevel, mountainHeight, mountainFrequency);','seaLevel, mountainHeight, mountainFrequency, '+join(fields)+');'),
('mountainHeight=mountainFrequency=1f;', '='.join(fields)+'=1f; mountainHeight=mountainFrequency=1f;'),
('archiveDigest, mountainHeight, mountainFrequency);','archiveDigest, mountainHeight, mountainFrequency, '+join(fields)+');'),
('mountainHeight=p.MountainHeight;',' '.join(f'{v}=p.{k};' for k,v in zip(keys,fields))+' mountainHeight=p.MountainHeight;'),
('float Height, float Frequency);','float Height, float Frequency, '+join('float '+k for k in keys)+');'),
('__state.MountainFrequency=s.Frequency;', '__state.MountainFrequency=s.Frequency; '+' '.join(f'__state.{k}=s.{k};' for k in keys)),
('private void DoDensitySlider(', 'private float DoDensitySlider('),
('LockedSlider(rect, value, 0f, 2f, currentLabel, 0.05f);','''if (!DensityHooks.Ready) { LockedSlider(rect,value,0f,2f,currentLabel,0.05f); return value; }
        value=Widgets.HorizontalSlider(rect,value,0f,2f,true,currentLabel,null,null,0.05f);'''),
('rect.height), tip);\n    }\n\n    private void DoSeaLevelSlider','rect.height), tip);\n        return value;\n    }\n\n    private void DoSeaLevelSlider'),
*[(f'DoDensitySlider(yPos, width, "MH.RP2.{k}".Translate(), "MH.RP2.{k}Tip".Translate(), 1f);',f'{v}=DoDensitySlider(yPos, width, "MH.RP2.{k}".Translate(), "MH.RP2.{k}Tip".Translate(), {v});') for k,v in zip(keys,fields)]])
edit(p,'WorldPresetUI.cs',[('Load native + sea level','Load supported settings'),('\\nOriginal archive:', '\\nRivers {p.RiverDensity:P0}, ancient roads {p.AncientRoadDensity:P0}, faction roads {p.FactionRoadDensity:P0}\\nOriginal archive:')])
edit(p,'WorldCreationPage.cs',[
('"MH.RP2.AncientRoadDensityTip".Translate(), ancientRoadDensity)', '"MH.RP2.AncientRoadDensityTip".Translate() + (ancientRoadDensity==0f ? " (off)" : $" Minimum sites per route: {DensityMath.Minimum(4,ancientRoadDensity)}."), ancientRoadDensity)')])
