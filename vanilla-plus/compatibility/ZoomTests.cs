using RealisticPlanetMH.VanillaPlus;
int checks=0;
void Check(bool ok){if(!ok)throw new Exception("Zoom decision "+checks); checks++;}
Check(!ZoomDecision.Changed(0,0,100,50));
Check(!ZoomDecision.Changed(100,50,100,50));
Check(ZoomDecision.Changed(100,50,101,50));
Check(ZoomDecision.Changed(100,50,100,49));
foreach(float bad in new[]{0f,-1f,float.NaN,float.PositiveInfinity}){
 Check(!ZoomDecision.Changed(bad,50,120,60));
 Check(!ZoomDecision.Changed(100,50,120,bad));
}
foreach(bool change in new[]{false,true})
foreach(int tasks in new[]{0,1,100})
foreach(int layers in new[]{0,1,100})
 Check(ZoomDecision.Fill(change,tasks,layers)==(change&&tasks==0&&layers==0));
Console.WriteLine($"PASS {checks} zoom decision checks");
