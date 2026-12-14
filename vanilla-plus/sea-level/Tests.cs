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
// Analytical calibration checks, not observed ocean coverage.
var levels = Enum.GetValues<SeaLevel>();
var expectedMin = new[]{-1000d/3d,-500d,-2000d/3d,-2500d/3d,-10000d/9d};
bool Near(double x, double y) => Math.Abs(x-y) < 1e-9;
double Map(ElevationTransform t, double x) => t.Scale*x+t.Bias;
Check(ReferenceEquals(ElevationTransform.Resolve(SeaLevel.Normal),ElevationTransform.Identity), "neutral returns exact identity");
Check(ElevationTransform.NativeMin == -500 && ElevationTransform.NativeMax == 5000, "native range constants");
var thresholds = new List<double>();
for (int i=0; i<levels.Length; i++)
{
    var level = levels[i]; var t = ElevationTransform.Resolve(level);
    Check(Near(ElevationTransform.TargetMinimum(level),expectedMin[i]), "RP2-relative minimum " + level);
    Check(Near(Map(t,-500),expectedMin[i]), "nominal minimum endpoint " + level);
    Check(Near(Map(t,5000),5000), "maximum endpoint " + level);
    Check(double.IsFinite(t.Scale) && t.Scale>0 && double.IsFinite(t.Bias), "finite increasing transform " + level);
    Check(t.IsIdentity == (level==SeaLevel.Normal), "only Normal identity " + level);
    double zero = -t.Bias/t.Scale;
    thresholds.Add(zero);
    Check(Near(Map(t,zero),0) && Map(t,zero-1)<0 && Map(t,zero+1)>0, "zero crossing " + level);
    Check(Map(t,-600)<Map(t,-500) && Map(t,5001)>Map(t,5000), "no clipping outside nominal range " + level);
    for (int j=0; j<11; j++)
    {
        double fraction=j/10d;
        Check(Near(Map(t,-500+5500*fraction),expectedMin[i]+(5000-expectedMin[i])*fraction), "affine interpolation " + level + "/" + j);
    }
    foreach(var grid in new[]{5,7,10,11}) foreach(var coverage in new[]{.05f,.3f,1f})
    {
        using var request=GeometryRequest.Begin(grid,coverage,"test",level);
        Check(request.SeaLevel==level && request.Grid==grid && request.Coverage==coverage && Near(request.Elevation.Scale,t.Scale) && Near(request.Elevation.Bias,t.Bias), "request geometry independent " + level);
        Check(GeometryRequest.Consume()==request && GeometryRequest.Consume()==null, "one-shot level " + level);
    }
    Check(GeometryRequest.Current==null, "level scope cleared " + level);
    var localRoot=new object(); var local=new ElevationScope(t); int applied=0;
    local.Apply(localRoot,new object(),_=>throw new Exception("foreign layer"));
    local.Apply(localRoot,localRoot,actual=>{Check(ReferenceEquals(t,actual),"exact per-world plan");applied++;});
    local.Verify(localRoot);
    Check(applied==(level==SeaLevel.Normal?0:1) && local.AppliedCount==applied,"level applies exactly once " + level);
}
Check(thresholds.Zip(thresholds.Skip(1),(a,b)=>a<b).All(x=>x), "strictly ordered native zero thresholds");
Check(thresholds[0]<0 && thresholds[1]==0 && thresholds[4]>0, "low exposes land, high floods land in model");
foreach (var x in new[]{-500d,-1d,0d,1d,5000d})
    Check(BitConverter.DoubleToInt64Bits(Map(ElevationTransform.Identity,x))==BitConverter.DoubleToInt64Bits(x), "neutral arithmetic identity");
using (var request=GeometryRequest.Begin(7,1,"",SeaLevel.High)) Check(!request.Elevation.IsIdentity,"previous high");
using (var request=GeometryRequest.Begin(7,1)) Check(request.SeaLevel==SeaLevel.Normal && request.Elevation.IsIdentity,"next default remains neutral");
try { using var request=GeometryRequest.Begin(7,1,"",SeaLevel.Low); throw new InvalidOperationException(); } catch(InvalidOperationException) { }
Check(GeometryRequest.Current==null,"non-neutral exception cleanup");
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
Console.WriteLine($"PASS AP03: {count} portable module and scope checks (synthetic only)");
