using System.Text.Json;
using RealisticPlanetMH.VanillaPlus;
int count=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);count++;}
JsonElement Json(object? value)=>JsonSerializer.SerializeToElement(value);
Check(SeaDiagnostics.Report(null,null)==null,"unscoped has no requested level");
foreach(var level in Enum.GetValues<SeaLevel>())
{
    using var req=GeometryRequest.Begin(7,1,"paprika",level);
    var scope=new ElevationScope(req.Elevation);
    var root=new object();scope.Apply(root,root,_=>{});scope.Verify(root);
    var s=Json(SeaDiagnostics.Report(req,scope));
    Check(s.GetProperty("requested").GetString()==level.ToString(),"requested");
    Check(s.GetProperty("effective").GetString()==level.ToString(),"effective");
    Check(s.GetProperty("appliedCount").GetInt32()==(level==SeaLevel.Normal?0:1),"actual count");
    Check(s.GetProperty("targetMin").GetDouble()==ElevationTransform.TargetMinimum(level),"target minimum");
    Check(s.GetProperty("targetMax").GetDouble()==5000,"native maximum");
    Check(s.GetProperty("scale").GetDouble()==req.Elevation.Scale&&s.GetProperty("bias").GetDouble()==req.Elevation.Bias,"exact coefficients");
}
Check(GeometryRequest.Current==null,"scope cleanup");
using(var req=GeometryRequest.Begin(7,1,"",SeaLevel.Low))
{
    var s=Json(SeaDiagnostics.Report(req,new ElevationScope(req.Elevation)));
    Check(s.GetProperty("effective").GetString()=="Normal"&&s.GetProperty("appliedCount").GetInt32()==0,"unapplied not claimed effective");
}
var w=new WaterMetrics();
w.Add("Ocean",true,-400);w.Add("Ocean",true,-50);w.Add("Lake",true,40);w.Add("ForeignWater",true,-10);w.Add("TemperateForest",false,10);
w.Add("Ocean",false,float.NaN);w.Add("<missing>",false,float.PositiveInfinity);
var r=Json(w.Report());
foreach(var (key,value) in new (string,int)[]{("total",7),("ocean",3),("lake",1),("otherWater",1),("land",2),("conflicts",1),("missing",1),("invalidElevation",2),("belowZero",3)})
    Check(r.GetProperty(key).GetInt32()==value,"water "+key);
Check(Json(new WaterMetrics().Report()).GetProperty("total").GetInt32()==0,"fresh independent counters");
Console.WriteLine($"PASS AP05-023: {count} diagnostic contracts (synthetic only)");
