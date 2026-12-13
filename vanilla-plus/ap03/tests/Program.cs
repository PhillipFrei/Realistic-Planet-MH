using RealisticPlanetMH.VanillaPlus;
int count = 0;
void Check(bool ok, string name) { if (!ok) throw new Exception(name); count++; }
void Reject(Action a, string name) { try { a(); } catch (ArgumentException) { count++; return; } catch (InvalidOperationException) { count++; return; } throw new Exception(name); }
int[] expected = [2432,7292,21872,65612,196832,590492,1771472];
for (int i=5;i<=11;i++) Check(GeometryRequest.FullTileCount(i)==expected[i-5], "tile count");
foreach (int n in new[]{int.MinValue,4,12,int.MaxValue}) Reject(()=>GeometryRequest.Begin(n,1), "invalid grid");
foreach(float v in new[]{float.NaN,float.PositiveInfinity,float.NegativeInfinity,0f,.049f,1.01f}) Reject(()=>GeometryRequest.Begin(7,v), "invalid coverage");
Check(GeometryRequest.Current==null,"invalid request leaks");
foreach(float coverage in new[]{.05f,.3f,.5f,1f}) using (var r=GeometryRequest.Begin(8,coverage)) {
 Check(r.Grid==8 && r.Coverage==coverage,"independent values");
 Reject(()=>GeometryRequest.Begin(7,1),"nested request");
 Check(GeometryRequest.Consume()==r,"consume");
 Check(GeometryRequest.Consume()==null,"one-shot");
 Check(Task.Run(()=>GeometryRequest.Consume()==null && GeometryRequest.Current==null).Result,"thread isolation");
}
Check(GeometryRequest.Current==null,"dispose");
try { using var r=GeometryRequest.Begin(6,1); throw new Exception("test"); } catch { }
Check(GeometryRequest.Current==null,"exception cleanup");
var gate=new RootGate(); var grid=new object(); var def=new object();
Check(!gate.Arm(grid,def,false),"not root"); Check(!gate.Take(grid,def),"unarmed");
Check(gate.Arm(grid,def,true),"root"); Check(!gate.Arm(grid,def,true),"no rearm");
Check(!gate.Take(new object(),def),"wrong grid"); Check(!gate.Take(grid,new object()),"wrong def");
gate.Disarm(); Check(!gate.Take(grid,def),"cancelled"); Check(gate.Arm(grid,def,true),"rearm after cancellation");
Check(gate.Take(grid,def),"direct root"); Check(gate.Applied,"applied"); Check(!gate.Take(grid,def),"no repeat");
gate.Disarm(); Check(!gate.Arm(grid,def,true),"no second layer");
Console.WriteLine($"PASS: {count} geometry state and arithmetic checks (no game execution).");
