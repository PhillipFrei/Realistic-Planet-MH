using RealisticPlanetMH.VanillaPlus;
int count = 0;
void Check(bool ok, string name) { if (!ok) throw new Exception(name); count++; }
void Throws<T>(Action action, string name) where T : Exception
{
    try { action(); } catch (T) { count++; return; }
    throw new Exception("Expected " + typeof(T).Name + ": " + name);
}
Check(Enum.GetNames<SeaLevel>().SequenceEqual(new[]{"Low","Normal","SlightlyHigh","EarthLike","High"}), "legacy enum names");
Check(Enum.GetValues<SeaLevel>().Select(x => (int)x).SequenceEqual(Enumerable.Range(0,5)), "legacy enum values");
Check(ElevationTransform.Resolve(SeaLevel.Normal).IsIdentity, "neutral plan");
foreach (var level in Enum.GetValues<SeaLevel>().Where(x => x != SeaLevel.Normal))
{
    Throws<NotSupportedException>(() => GeometryRequest.Begin(7,1,"",level), "AP03 policy not enabled");
    Check(GeometryRequest.Current == null, "rejected request did not leak");
}
foreach (var n in new[]{-1,5,999}) Throws<ArgumentOutOfRangeException>(() => GeometryRequest.Begin(7,1,"",(SeaLevel)n), "invalid level");
foreach (var x in new[]{double.NaN,double.NegativeInfinity,double.PositiveInfinity,0,-1}) Throws<ArgumentOutOfRangeException>(() => new ElevationTransform(x,0), "invalid scale");
foreach (var x in new[]{double.NaN,double.PositiveInfinity,double.NegativeInfinity}) Throws<ArgumentOutOfRangeException>(() => new ElevationTransform(1,x), "invalid bias");
var root = new object(); var foreign = new object();
var identity = new ElevationScope(ElevationTransform.Identity);
identity.Apply(root, root, _ => throw new Exception("Neutral must never access native noise"));
identity.Verify(root);
Check(!identity.Enabled && identity.AppliedCount == 0, "neutral no-op");
var probe = new ElevationTransform(0.9,100); // synthetic only, not a released sea level
var scope = new ElevationScope(probe);
scope.Apply(null, root, _ => throw new Exception("Missing root"));
scope.Apply(root, foreign, _ => throw new Exception("Foreign layer"));
Check(scope.AppliedCount == 0, "foreign and absent root ignored");
Throws<InvalidOperationException>(() => scope.Verify(root), "missing application fails");
var calls = 0;
scope.Apply(root, root, t => { Check(ReferenceEquals(t, probe), "exact immutable plan"); calls++; });
Check(scope.Enabled && calls == 1 && scope.AppliedCount == 1, "single root application");
scope.Verify(root); Check(true, "successful completion");
Throws<InvalidOperationException>(() => scope.Verify(foreign), "different final surface");
scope.Apply(root, foreign, _ => throw new Exception("Foreign after root"));
Check(calls == 1, "foreign after root ignored");
Throws<InvalidOperationException>(() => scope.Apply(root,root,_ => calls++), "duplicate root");
Check(calls == 1, "duplicate cannot rewrap");
Throws<InvalidOperationException>(() => scope.Verify(root), "swallowed duplicate remains failed");
var broken = new ElevationScope(probe);
Throws<InvalidOperationException>(() => broken.Apply(root,root,_ => throw new InvalidOperationException("synthetic native failure")), "propagate failure");
Throws<InvalidOperationException>(() => broken.Verify(root), "swallowed failure remains failed");
Throws<InvalidOperationException>(() => broken.Apply(root,root,_ => calls++), "no retry after failure");
var fresh = new ElevationScope(probe); fresh.Apply(root,root,_ => calls++); fresh.Verify(root);
Check(calls == 2, "new invocation independent");
using (var request = GeometryRequest.Begin(7,1,"paprika"))
{
    Check(request.SeaLevel == SeaLevel.Normal && request.Elevation.IsIdentity, "old API defaults to neutral");
    Check(ReferenceEquals(GeometryRequest.Current, request), "request owned by thread");
    Check(GeometryRequest.Consume() == request && GeometryRequest.Consume() == null, "one-shot consumption");
    Throws<InvalidOperationException>(() => GeometryRequest.Begin(6,.3f), "nested rejected");
    bool isolated = false;
    var thread = new Thread(() => { isolated = GeometryRequest.Current == null; using var own = GeometryRequest.Begin(6,.3f); isolated &= GeometryRequest.Consume() == own; });
    thread.Start(); thread.Join(); Check(isolated && GeometryRequest.Current == request, "thread isolation");
}
Check(GeometryRequest.Current == null, "scope cleanup");
try { using var request = GeometryRequest.Begin(8,.5f); throw new InvalidOperationException(); } catch (InvalidOperationException) { }
Check(GeometryRequest.Current == null, "exception cleanup");
Check(GeometryRequest.FullTileCount(7)==21872 && GeometryRequest.FullTileCount(10)==590492, "geometry unchanged");
Console.WriteLine($"PASS AP02: {count} portable module and scope checks (synthetic only)");
