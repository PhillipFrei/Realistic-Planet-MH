from pathlib import Path
import sys

if __name__ == "__main__":
    p=Path(sys.argv[1])
    m=p/'MountainTests.cs'
    s=m.read_text().replace(',x,',',').replace('1000,.1,','1000,').replace('Check(MountainMath.Height(1000,.3,1.5f)==1000);','Check(MountainMath.Height(100,1.5f)==150);')
    m.write_text(s)
    m=p/'DensityTests.cs'
    s=m.read_text()
    s=s[:s.index('Check(DensityMath.Minimum')]+'''Check(DensityMath.Scale(5,0)==0 && DensityMath.Scale(5,1)==5 && DensityMath.Scale(5,2)==10);
Check(DensityMath.Cutoff(.05f,0)>1 && DensityMath.Cutoff(.05f,1)==.05f && DensityMath.Cutoff(.05f,2)==.025f);
for(int i=1;i<=40;i++){
 float a=(i-1)/20f,b=i/20f;
 Check(DensityMath.Scale(5,a)<DensityMath.Scale(5,b));
 Check(DensityMath.Cutoff(.05f,a)>DensityMath.Cutoff(.05f,b));
 Check(DensityMath.Runoff(123,a)<DensityMath.Runoff(123,b));
}
'''+s[s.index('var dir='):]
    s=s.replace(' var preset=Load(',''' Check(old.MountainHeight==1 && old.MountainFrequency==1);
 Check(Load("<hillinessBias>-0.5</hillinessBias>").MountainFrequency==.5f);
 Check(Load("<climateConfig><hillinessBias>1.5</hillinessBias></climateConfig>").MountainFrequency==2);
 Check(Load("<mountains>0</mountains><climateConfig/>").MountainFrequency==1);
 foreach(var bad in new[]{"<mountainHeight>NaN</mountainHeight>","<mountainousness>3</mountainousness>","<mountainHeight>1</mountainHeight><mountainHeight>1</mountainHeight>"}){
 try{Load("<climateConfig>"+bad+"</climateConfig>");throw new Exception("Invalid profile");}catch(InvalidDataException){n++;}}
 var preset=Load(''').replace('<riverDensity>1.55','<hillinessBias>1</hillinessBias><climateConfig><mountainHeight>1.3</mountainHeight><mountainousness>0.4</mountainousness></climateConfig><riverDensity>1.55').replace(' Check(preset.RiverDensity',' Check(preset.MountainHeight==1.3f && preset.MountainFrequency==.4f);\n Check(preset.RiverDensity')
    m.write_text(s)
    m=p/'DensityProbe.cs'
    s=m.read_text().replace('WorldGenStep_AncientRoads),"GenerateAncientRoads"','WorldGenStep_AncientSites),"GenerateAncientSites"').replace('"GenerateFinalLinks","Links",2','"GenerateRoadEndpoints","Nodes",1')
    m.write_text(s+'''
var target=(MethodInfo)AccessTools.DeclaredMethod(h,"EndpointPredicate").Invoke(null,null);
var code=PatchProcessor.GetOriginalInstructions(target);
var output=(List<CodeInstruction>)AccessTools.DeclaredMethod(h,"Threshold").Invoke(null,new object[]{code});
if(output.Count!=code.Count+1) throw new Exception("Threshold");
Console.WriteLine("PASS endpoint threshold "+target);
''')
