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
foreach(var grid in new[]{6,7,8}) {
 int tiles=PlanetRules.TileCount(grid);
 foreach(float pop in new[]{0.5f,1f,2f}) {
  float d=PlanetRules.AdjustDensity(100,tiles,3000,10,pop);
  double target=d*tiles/100000.0*pop;
  Check(Math.Abs(target-70)<0.001,"capacity including mandatory settlements");
 }
 Check(PlanetRules.AdjustDensity(100,tiles,0,0,1)==0,"no available land");
}
Check(PlanetRules.AdjustDensity(100,0,100,0,1)==0,"zero tiles");
Check(PlanetRules.AdjustDensity(float.NaN,100,100,0,1)==0,"NaN density");
Check(PlanetRules.AdjustDensity(100,100,100,0,0)==0,"zero population");
Check(PlanetRules.AdjustDensity(-1,100,100,0,1)==0,"negative density");
Check(PlanetRules.AdjustDensity(100,100,100,0,float.PositiveInfinity)==0,"infinite population");
Check(Math.Abs(PlanetRules.AdjustDensity(1,PlanetRules.TileCount(8),60000,0,1)-9)<0.001,"uncapped compensation");
Console.WriteLine($"PASS: {count} rule/context checks. No game runtime exercised.");
