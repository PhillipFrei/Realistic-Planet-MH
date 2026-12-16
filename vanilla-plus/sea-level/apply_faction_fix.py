"""Apply the 0.2.4 faction-only fix to the verified AP06 prepared source."""
import hashlib, pathlib, sys
root=pathlib.Path(sys.argv[1])
tests=pathlib.Path(sys.argv[2])
for path, digest in {
    root/'FactionPresetStore.cs': '785d81a202b894ba72637d808a400603c707d76ea19de333d3186d490ead64c9',
    root/'FactionPresetUI.cs': '55ee46dacb0e070060978e88d233ab40bbdd2fbb551fd1cc34a66be2b503d2e8',
    root/'GeometryHooks.cs': '2cdfb7245618ae87d575a1007e28899acc15b03b1658e828104033ce06b1c1a5',
    tests: 'f280919e6d5820014d1b99e33547dcb93fa01d70c03c6ad568ebe204cd4bec1c',
}.items():
    if hashlib.sha256(path.read_bytes()).hexdigest()!=digest:
        raise ValueError(f'AP06 source mismatch: {path.name}')
def edit(path, old, new):
    text=path.read_text()
    if text.count(old)!=1: raise ValueError(f'Unexpected anchor in {path.name}')
    path.write_text(text.replace(old,new))
edit(root/'FactionPresetStore.cs', '    public static string[] ValidateProtectedSelection(', '''    // Normalize only native-protected minima, never silently drop unknown or over-limit entries.
    // Preserve original order and duplicates; return a fresh array, never modify the preset.
    public static (string[] Names, string[] Added) NormalizeProtectedSelection(
        IEnumerable<string> names, IReadOnlyDictionary<string, int> minimums,
        IReadOnlyDictionary<string, int> limits)
    {
        var result = names.ToList();
        var errors = ValidateSelection(result, limits);
        if (errors.Length != 0) throw new InvalidOperationException("Profile not applied: " + string.Join(", ", errors));
        var added = new List<string>();
        var counts = result.GroupBy(n => n, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
        foreach (var pair in minimums.OrderBy(k => k.Key, StringComparer.Ordinal))
        {
            if (pair.Value < 0 || !limits.TryGetValue(pair.Key, out var max) || pair.Value > max)
                throw new InvalidOperationException("Profile not applied: incompatible protected minimum for " + pair.Key);
            int missing = pair.Value - counts.GetValueOrDefault(pair.Key);
            for (int i = 0; i < missing; i++) { result.Add(pair.Key); added.Add(pair.Key); }
        }
        errors = ValidateSelection(result, limits);
        if (errors.Length != 0 || ValidateProtectedSelection(result, minimums).Length != 0)
            throw new InvalidOperationException("Profile not applied: invalid normalized faction selection.");
        return (result.ToArray(), added.ToArray());
    }
    public static string[] ValidateProtectedSelection(''')
edit(root/'FactionPresetUI.cs', '''        var defs = Available(); var errors = Errors(p, defs);
        if (errors.Length != 0) throw new InvalidOperationException("Profile not applied: " + string.Join(", ", errors));
        var resolved = p.DefNames.Select(n => defs[n]).ToArray();
        var state = State(target);''','''        var defs = Available();
        var state = State(target);''')
edit(root/'FactionPresetUI.cs', '''        var protectedErrors = FactionPresetStore.ValidateProtectedSelection(p.DefNames, minimums);
        if (protectedErrors.Length != 0) throw new InvalidOperationException("Profile not applied: " + string.Join(", ", protectedErrors));
        target.Clear(); target.AddRange(resolved); state.LoadedName = p.Name; state.LoadedDefNames = resolved.Select(f => f.defName).ToArray();
        Log.Message($"[Realistic Planet MH] Faction profile loaded: {p.Name}, {resolved.Length} entries.");
        Messages.Message($"Loaded '{p.Name}' ({target.Count(f => f.displayInFactionSelection)} factions).", MessageTypeDefOf.TaskCompletion, false);''','''        var (normalized, added) = FactionPresetStore.NormalizeProtectedSelection(p.DefNames, minimums,
            defs.ToDictionary(k => k.Key, k => k.Value.maxConfigurableAtWorldCreation, StringComparer.Ordinal));
        var resolved = normalized.Select(n => defs[n]).ToArray();
        target.Clear(); target.AddRange(resolved); state.LoadedName = p.Name; state.LoadedDefNames = normalized;
        Log.Message($"[Realistic Planet MH] Faction profile loaded: {p.Name}, {resolved.Length} entries." +
            (added.Length == 0 ? "" : " Protected factions restored: " + string.Join(", ", added)));
        if (added.Length > 0) {
            var labels = string.Join(", ", added.GroupBy(n => n, StringComparer.Ordinal).Select(g => $"{defs[g.Key].LabelCap} (+{g.Count()})"));
            Messages.Message($"Fraktionsprofil '{p.Name}' geladen. Pflichtfraktionen ergänzt: {labels}. Gespeichertes Profil unverändert.", MessageTypeDefOf.TaskCompletion, false);
        } else Messages.Message($"Loaded '{p.Name}' ({target.Count(f => f.displayInFactionSelection)} factions).", MessageTypeDefOf.TaskCompletion, false);''')
edit(root/'GeometryHooks.cs', '[Realistic Planet MH 0.2.3 AP05]', '[Realistic Planet MH 0.2.4 AP05]')
edit(tests, ' Console.WriteLine($"PASS AP04-023:', ''' // 0.2.4: reproduce protected minima from the AP07 warning and test failure boundaries.
 var limits = new Dictionary<string,int>(StringComparer.Ordinal) { ["A"]=3, ["DP_GenericHostile"]=2, ["TribalHostile"]=3 };
 var mins = new Dictionary<string,int>(StringComparer.Ordinal) { ["TribalHostile"]=1, ["DP_GenericHostile"]=1 };
 var original = new[] { "A", "A" };
 var normalized = FactionPresetStore.NormalizeProtectedSelection(original, mins, limits);
 Check(normalized.Names.SequenceEqual(new[]{"A","A","DP_GenericHostile","TribalHostile"}),"protected minima restored in deterministic order");
 Check(normalized.Added.SequenceEqual(new[]{"DP_GenericHostile","TribalHostile"}),"exact additions recorded");
 Check(original.SequenceEqual(new[]{"A","A"}),"input never modified");
 var again=FactionPresetStore.NormalizeProtectedSelection(normalized.Names,mins,limits);
 Check(again.Added.Length==0&&again.Names.SequenceEqual(normalized.Names)&&!ReferenceEquals(again.Names,normalized.Names),"idempotent and fresh result");
 var partial=FactionPresetStore.NormalizeProtectedSelection(new[]{"TribalHostile","A","DP_GenericHostile"},new Dictionary<string,int>{{"TribalHostile",2},{"DP_GenericHostile",1}},limits);
 Check(partial.Names.SequenceEqual(new[]{"TribalHostile","A","DP_GenericHostile","TribalHostile"})&&partial.Added.SequenceEqual(new[]{"TribalHostile"}),"only exact missing counts appended");
 Reject(()=>FactionPresetStore.NormalizeProtectedSelection(new[]{"Unknown"},mins,limits),"unknown faction still rejected");
 Reject(()=>FactionPresetStore.NormalizeProtectedSelection(new[]{"A","A","A","A"},mins,limits),"over-limit faction still rejected");
 Reject(()=>FactionPresetStore.NormalizeProtectedSelection(original,new Dictionary<string,int>{{"DP_GenericHostile",3}},limits),"impossible protected minimum still rejected");
 Reject(()=>FactionPresetStore.NormalizeProtectedSelection(original,new Dictionary<string,int>{{"Missing",1}},limits),"unavailable protected faction still rejected");
 Reject(()=>FactionPresetStore.NormalizeProtectedSelection(original,new Dictionary<string,int>{{"A",-1}},limits),"negative minimum rejected");
 var fpath=Path.Combine(root,"factions","FactionPresets.xml");var fs=new FactionPresetStore(fpath);
 fs.Save(new FactionPreset("Old",original),makeDefault:true);var fbytes=File.ReadAllBytes(fpath);
 var applied=FactionPresetStore.NormalizeProtectedSelection(fs.Get("Old").DefNames,mins,limits);
 Check(applied.Added.Length==2&&File.ReadAllBytes(fpath).SequenceEqual(fbytes)&&fs.Get("Old").DefNames.SequenceEqual(original),"default profile unchanged on normalization");
 Console.WriteLine($"PASS AP04-024:''')
