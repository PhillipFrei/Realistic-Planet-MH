"""AP11d: scoped UI-only extension of the 0.2.12 overlay, RP2 original-first."""
import prepare_0212
from prepare_028 import p, edit

# All original values below are from RP2 4c070862:
# Page_CreateWorldParamsRP.Randomize, WorldPreset.cs and RandomWorldParameters.cs.
s=(p/'WorldCreationPage.cs').read_text()
import re
tilts=['Normal','VeryLow','VeryHigh','Normal','High','Low','VeryLow','Low','High','VeryLow','VeryHigh']
pattern=r'(SeaLevel\.\w+)\), // (\w+)'
matches=list(re.finditer(pattern,s))
assert len(matches)==11
for m,tilt in zip(matches,tilts):
    edit(p,'WorldCreationPage.cs',[(m[0],f'{m[1]}, AxialTilt.{tilt}), // {m[2]}')])

edit(p,'WorldCreationPage.cs',[
    ('OverallPopulation pop, SeaLevel sea)[] presets','OverallPopulation pop, SeaLevel sea, AxialTilt tilt)[] presets'),
    ('seaLevel = p.sea; archiveDigest = null;', '''seaLevel = p.sea; archiveDigest = null;
        if (Mountains.TiltAvailable) tilt = p.tilt;
        // Exact RP2 coverage choices: 20%, 25%, ..., 100%.
        Coverage(this) = Rand.Range(4, 21) / 20f;'''),
    ('        if (ModsConfig.BiotechActive) pollution = RandomizePollution();','''        if (CaveIntegration.Available) caves = RandomizeCaveSystems();
        if (ModsConfig.BiotechActive) pollution = RandomizePollution();
        mountainHeight = Rand.Range(0.75f, 1.25f);
        mountainFrequency = Rand.Range(0.6f, 1.4f);'''),
    ('    private static float RandomizePollution()', '''    // RP2 RandomWorldParameters.RandomizeCaveSystems; original random range 0–1
    // even though the manual GL slider spans 0–2.
    private static float RandomizeCaveSystems()
    {
        return Rand.ByCurve(new SimpleCurve
        {
            {0f, 0f},
            {0.25f, 0.1f},
            {0.5f, 1f},
            {0.75f, 0.1f},
            {1f, 0f}
        });
    }

    private static float RandomizePollution()'''),
    ('        if(!Mountains.TiltAvailable) { LockedSlider(rect,2f,0f,4f,"Unavailable",1f); return; }\n        string label=tilt==AxialTilt.Normal ? "MH.RP2.AxialTilt_Normal".Translate().ToString() : $"{{AxialTiltDegrees.GetTiltDegrees(tilt):0.##}}°";'.replace('{{','{').replace('}}','}'),
     '''        string label=tilt==AxialTilt.Normal ? "MH.RP2.AxialTilt_Normal".Translate().ToString() : $"{AxialTiltDegrees.GetTiltDegrees(tilt):0.##}°";
        if(!Mountains.TiltAvailable) { LockedSlider(rect,(float)tilt,0f,4f,label,1f); return; }'''),
    ('            Widgets.Label(rect,"Unavailable (GL build)");\n            TooltipHandler.TipRegion(rect,"Cave settings are preserved but require the verified Geological Landforms build.");',
     '''            LockedSlider(rect,caves,0f,2f,caves.ToStringPercent(),.05f,
                "Stored cave setting is not applied; requires the verified Geological Landforms build.");
'''.rstrip()),
    ('    private static void LockedSlider(Rect r, float value, float min, float max, string label, float step)',
     '    private static void LockedSlider(Rect r, float value, float min, float max, string label, float step, string reason = "Stored value is not applied in this configuration.")'),
    ('TooltipHandler.TipRegion(r, "Unavailable in this configuration. This value has no effect.");','TooltipHandler.TipRegion(r, reason);'),
    ('Native profiles load directly. RP2 profiles apply native settings and sea level; originals remain unchanged.','Native and RP2 profiles apply supported settings. Inactive values stay stored; originals remain unchanged.'),
])
# Show the same cave row when a non-neutral value is stored without GL, and account for its height.
f=p/'WorldCreationPage.cs'
s=f.read_text()
old='if (ModsConfig.IsActive("m00nl1ght.geologicallandforms"))'
assert s.count(old)==2
f.write_text(s.replace(old,'if (ModsConfig.IsActive("m00nl1ght.geologicallandforms") || caves != 1f)'))
edit(p,'WorldCreationPage.cs',[
  ('Widgets.Label(new Rect(0f, single, 150f, 30f), "GeologicalLandforms.WorldParams.CaveSystems".Translate());',
   'Widgets.Label(new Rect(0f, single, 150f, 30f), ModsConfig.IsActive("m00nl1ght.geologicallandforms") ? "GeologicalLandforms.WorldParams.CaveSystems".Translate().ToString() : "Cave systems");')])
# Version marker only; no generation/patch behavior changes.
edit(p,'GeometryHooks.cs',[('0.2.12 AP11','0.2.13 AP11d')])
