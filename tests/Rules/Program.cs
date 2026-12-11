using RealisticPlanetMH;
int count = 0;
void Check(bool ok, string description) { if(!ok) throw new Exception(description); count++; }
Check(PlanetRules.TileCount(6)==7292,"grid6");
Check(PlanetRules.TileCount(7)==21872,"grid7");
Check(PlanetRules.TileCount(8)==65612,"grid8");
Check(GenerationContext.Current==null,"no context when loading saves");
using(var outer = new GenerationContext(7,true)) {
 Check(GenerationContext.Current==outer,"active context");
 try { using var inner = new GenerationContext(99,false); Check(inner.Grid==7,"invalid input"); throw new InvalidOperationException(); }
 catch(InvalidOperationException) {}
 Check(GenerationContext.Current==outer,"nested exception restores outer");
 Task.Run(()=>Check(GenerationContext.Current==null,"thread isolation")).GetAwaiter().GetResult();
}
Check(GenerationContext.Current==null,"context cleanup");
for(int i=6;i<=8;i++) { var context=new GenerationContext(i,true); context.Dispose(); context.Dispose(); Check(GenerationContext.Current==null,"repeat generation and duplicate cleanup"); }
Console.WriteLine($"PASS: {count} rule/context checks. No game runtime exercised.");
