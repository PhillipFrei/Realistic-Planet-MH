using System.Xml.Linq;
using Planets.Utilities.Serialization;
using Verse;
// Portable file-path and transaction tests. This is a fake Scribe, NOT a RimWorld serialization test.
var tmp = Path.Combine(Path.GetTempPath(), "mh-profile-tests-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(tmp); GenFilePaths.ConfigFolderPath = tmp;
int n=0;
void Check(bool ok,string label) { if(!ok) throw new Exception(label); n++; Console.WriteLine("PASS: "+label); }
string Folder(string name) => Path.Combine(tmp,name);
string Write(string folder,string name,string value,string root="Fixture") { Directory.CreateDirectory(folder); var p=Path.Combine(folder,name+".xml"); new XDocument(new XElement(root,new XElement("name",name),new XElement("value",value))).Save(p); return p; }
try {
    foreach(var suffix in new[]{"FactionPresets","WorldGenPresets","BiomeProfiles",Path.Combine("BiomePresets","TropicalRainforest"),"BiomePresets_Legacy"}) {
        var own=Folder("RealisticPlanetMH_RP2_"+suffix); var original=Folder("RealisticPlanets_"+suffix);
        var originalFile=Write(original,"Original","original"); var bytes=File.ReadAllBytes(originalFile);
        var store=new XmlPresetStore<Fixture>(own,"Fixture",p=>p.Name,p=>0,null,true);
        Check(store.GetAll(true).Single().Value=="original",suffix+": original directly listed");
        Check(store.Exists("ORIGINAL") && store.Load("ORIGINAL").Value=="original",suffix+": case-insensitive load");
        Check(!store.Delete("Original") && File.ReadAllBytes(originalFile).SequenceEqual(bytes),suffix+": delete rejected, original unchanged");
        Check(store.Save(new Fixture{Name="original",Value="local"}),suffix+": local copy written");
        Check(store.GetAll().Count==1 && store.Load("Original").Value=="local",suffix+": MH copy shadows original");
        Check(File.ReadAllBytes(originalFile).SequenceEqual(bytes),suffix+": save leaves original untouched");
        Check(store.Delete("Original") && store.Load("Original").Value=="original",suffix+": deleting MH copy exposes original again");
        Check(!Directory.EnumerateFiles(own,"*.tmp").Any(),suffix+": temp files removed");
    }
    var oldBiomeRoot=Folder("RealisticPlanets_BiomePresets"); var flat=Write(oldBiomeRoot,"Flat","old");
    var legacy=new XmlPresetStore<Fixture>(Folder("RealisticPlanetMH_RP2_BiomePresets_Legacy"),"Fixture",p=>p.Name,p=>0,null,true);
    Check(legacy.Load("Flat").Value=="old" && File.Exists(flat),"flat old biome file read in place");
    Check(MhPresetPaths.BiomeFolders(tmp).Contains("TropicalRainforest"),"per-biome folder union");
    var wb=Write(Folder("RealisticPlanets2_Presets"),"RP_World","worldbuilder");
    Check(MhPresetPaths.ReadFiles(tmp,Folder("RealisticPlanetMH_RP2_WorldbuilderPresets")).Contains(wb),"Worldbuilder original folder mapping");
    var bad=Write(Folder("RealisticPlanets_FactionPresets"),"Bad","invalid","WrongRoot");
    var factions=new XmlPresetStore<Fixture>(Folder("RealisticPlanetMH_RP2_FactionPresets"),"Fixture",p=>p.Name,p=>0,null,true);
    Check(factions.Load("Bad")==null && factions.GetAll(true).Count==1,"invalid root rejected without hiding valid files");
    File.WriteAllText(bad,"<!DOCTYPE Fixture [<!ENTITY x SYSTEM 'file:///etc/passwd'>]><Fixture>&x;</Fixture>");
    Check(factions.Load("Bad")==null,"DTD rejected");
    string absent=Folder("RealisticPlanets_NoSuch"); var empty=new XmlPresetStore<Fixture>(Folder("RealisticPlanetMH_RP2_NoSuch"),"Fixture",p=>p.Name,p=>0,null,true);
    Check(empty.GetAll(true).Count==0 && !Directory.Exists(absent),"no original folder created");
    if(!OperatingSystem.IsWindows()) { var link=Folder("RealisticPlanetMH_RP2_Redirected"); Directory.CreateSymbolicLink(link,Folder("RealisticPlanets_FactionPresets")); bool rejected=false; try{ MhPresetPaths.RequireOwnedFolder(tmp,link); }catch(IOException){rejected=true;} Check(rejected,"redirected MH directory rejected"); }
    Console.WriteLine($"PASS: {n} portable profile checks (fake Scribe, not runtime serialization)");
} finally { Directory.Delete(tmp,true); }
public class Fixture : IExposable { public string Name,Value; public void ExposeData(){if(Scribe.Loading){Name=Scribe.Doc.Root.Element("name")?.Value;Value=Scribe.Doc.Root.Element("value")?.Value;}else{Scribe.Doc.Root.Add(new XElement("name",Name),new XElement("value",Value));}} }
namespace Verse {
    public interface IExposable { void ExposeData(); }
    public static class GenFilePaths { public static string ConfigFolderPath; }
    public static class Messages { public static void Message(string a,object b,bool c){} }
    public static class Scribe { public static Saver saver=new();public static Loader loader=new(); public static XDocument Doc;public static bool Loading;public static void ForceStop(){Doc=null;} }
    public class Saver { string path;public void InitSaving(string p,string root){path=p;Scribe.Loading=false;Scribe.Doc=new XDocument(new XElement(root));}public void FinalizeSaving(){Scribe.Doc.Save(path);} }
    public class Loader { public void InitLoading(string p){Scribe.Loading=true;Scribe.Doc=XDocument.Load(p);}public void FinalizeLoading(){} }
    public static class Ext { public static void SortBy<T,K>(this List<T> l,Func<T,K> key){l.Sort((a,b)=>Comparer<K>.Default.Compare(key(a),key(b)));} }
}
namespace Planets.Core { public static class Controller { public static bool DebugEnabled=>false; } }
namespace Planets.Utilities.Logging { public static class RPLog { public static void D(string s){} public static void E(string s){} } }
namespace RimWorld { public static class MessageTypeDefOf { public static object RejectInput=new(); } }
