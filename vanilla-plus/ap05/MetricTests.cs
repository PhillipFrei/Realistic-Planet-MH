using System;
using System.Text.Json;
using RealisticPlanetMH.VanillaPlus;
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
JsonElement Data(float rain=50, string biome="Forest", bool invalid=false, bool reversed=false)
{
    using var m=new WorldMetrics();
    m.Add(0,0,biome,"Flat",false,100,20,rain,0.2f,true,false,new[]{1},2);
    m.Add(1,invalid?3:1,"Ocean","Flat",true,-20,-2,100,0,false,true,invalid?new[]{0,0,8,1}:new[]{0},2);
    return JsonSerializer.SerializeToElement(m.Report());
}
var a=Data(); var b=Data();
string H(JsonElement x,string n)=>x.GetProperty(n).GetString()!;
int I(JsonElement x,string n)=>x.GetProperty(n).GetInt32();
Check(I(a,"total")==2&&I(a,"land")==1&&I(a,"water")==1,"land accounting");
Check(I(a.GetProperty("biomes"),"Forest")==1&&!a.GetProperty("biomes").TryGetProperty("Ocean",out _),"land biomes only");
Check(I(a.GetProperty("hills"),"Flat")==1,"land hilliness");
Check(I(a,"roadTiles")==1&&I(a,"riverTiles")==1,"link presence");
Check(a.GetProperty("rainfall").GetProperty("mean").GetDouble()==50,"land rain");
Check(H(a,"terrainSha256")==H(b,"terrainSha256"),"repeatable hash");
Check(H(a,"topologySha256")==H(b,"topologySha256"),"repeatable topology");
Check(H(a,"terrainSha256")!=H(Data(51),"terrainSha256"),"rain change");
Check(H(a,"terrainSha256")!=H(Data(50,"Desert"),"terrainSha256"),"biome change");
Check(H(a,"topologySha256")==H(Data(51),"topologySha256"),"independent topology");
var bad=Data(invalid:true);Check(I(bad,"invalidIds")==1,"tile ID");Check(I(bad,"invalidNeighbors")==3,"duplicate, out of range, self neighbor");
Check(H(a,"topologySha256")!=H(bad,"topologySha256"),"topology change");
var q=new Metric();q.Add(4);q.Add(1);q.Add(3);q.Add(2);q.Add(float.NaN);q.Add(float.PositiveInfinity);
var stats=JsonSerializer.SerializeToElement(q.Report());Check(I(stats,"valid")==4&&I(stats,"invalid")==2,"finite counts");
Check(stats.GetProperty("mean").GetDouble()==2.5,"mean");Check(I(stats,"p50")==2,"lower quantile");Check(I(stats,"p90")==3,"p90");
Check(JsonSerializer.SerializeToElement(new Metric().Report()).GetProperty("p50").ValueKind==JsonValueKind.Null,"empty stats");
Console.WriteLine($"PASS AP05: {checks} portable metric and fingerprint checks.");
