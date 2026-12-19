"""Execute the actual prepared randomization methods with deterministic test doubles.
No Unity/game launch. UI-state wiring is checked statically; real UI rendering remains AP12.
"""
import pathlib, re, subprocess, sys, tempfile

if __name__ == "__main__":
    source=(pathlib.Path(sys.argv[1])/'WorldCreationPage.cs').read_text()
    def method(name):
        m=re.search(r'    private (?:static )?(?:void|float) '+name+r'\(\)\s*\{',source)
        assert m, name
        start=m.start()
        depth=1
        end=m.end()
        while depth:
            depth+=(source[end]=='{')-(source[end]=='}')
            end+=1
        return source[start:end]

    # Stored-control guards share the same rendering and height condition.
    assert source.count('if (ModsConfig.IsActive("m00nl1ght.geologicallandforms") || caves != 1f)')==2
    for expected in ['LockedSlider(rect,(float)tilt,0f,4f,label,1f)',
                     'LockedSlider(rect,caves,0f,2f,caves.ToStringPercent(),.05f,',
                     'LockedSlider(rect,value,0f,2f,currentLabel,0.05f); return value;',
                     'label + " (inactive)"',
                     'if (CaveIntegration.Available) caves = RandomizeCaveSystems();']:
        assert source.count(expected)==1, expected

    prefix=r'''
using System;
using System.Collections.Generic;
using System.Linq;
enum OverallRainfall { AlmostNone, Little, LittleBitLess, Normal, LittleBitMore, High, VeryHigh }
enum OverallTemperature { VeryCold, Cold, LittleBitColder, Normal, LittleBitWarmer }
enum OverallPopulation { AlmostNone, Little, LittleBitLess, Normal, LittleBitMore, High, VeryHigh }
enum SeaLevel { Low, Normal, SlightlyHigh, EarthLike, High }
enum AxialTilt { VeryLow, Low, Normal, High, VeryHigh }
static class ModsConfig {
    public static bool BiotechActive, Alpha, FC;
    public static bool IsActive(string id)=>id switch {
        "sarg.alphabiomes"=>Alpha, "thereallemon.factioncontrol"=>FC,
        _=>throw new Exception("Unexpected mod lookup")
    };
}
static class Mountains { public static bool TiltAvailable; }
static class CaveIntegration { public static bool Available; }
class SimpleCurve : List<(float,float)> { public void Add(float x,float y)=>Add((x,y)); }
static class GenText { public static string RandomSeedString()=>"new-seed"; }
static class Rand {
    public static int Choice, CoverageChoice; public static bool Upper;
    public static int Range(int a,int b) {
        if(a==0 && b==(ModsConfig.Alpha?11:8)) return Choice;
        if(a==4 && b==21) return CoverageChoice;
        throw new Exception($"Unexpected range {a}..{b}");
    }
    public static float Range(float a,float b) {
        if((a,b)==(.75f,1.25f)||(a,b)==(.6f,1.4f)) return Upper?b:a;
        throw new Exception("Unexpected float range");
    }
    public static float ByCurve(SimpleCurve c) {
        if(c.SequenceEqual(new (float,float)[]{(0,0),(.25f,.1f),(.5f,1),(.75f,.1f),(1,0)})) return .5f;
        if(c.SequenceEqual(new (float,float)[]{(0,0),(.025f,.3f),(.05f,1),(.275f,.2f),(.5f,.2f),(.75f,.05f),(1,0)})) return .05f;
        throw new Exception("Unexpected weighted curve");
    }
}
class Page {
    string seed="old", archiveDigest="digest";
    float coverage=.05f, caves=1.75f, pollution=.7f, mountainHeight=1, mountainFrequency=1;
    float riverDensity=.3f, ancientRoadDensity=1.5f, factionRoadDensity=.8f;
    int grid=7;
    SeaLevel seaLevel=SeaLevel.SlightlyHigh;
    AxialTilt tilt=AxialTilt.VeryHigh;
    OverallRainfall rain=OverallRainfall.AlmostNone;
    OverallTemperature temp=OverallTemperature.Normal;
    OverallPopulation pop=OverallPopulation.High;
    static ref string Seed(Page p)=>ref p.seed;
    static ref float Coverage(Page p)=>ref p.coverage;
    static ref OverallRainfall Rain(Page p)=>ref p.rain;
    static ref OverallTemperature Temperature(Page p)=>ref p.temp;
    static ref OverallPopulation Population(Page p)=>ref p.pop;
'''
    suffix=r'''
    static void Check(bool value) { if(!value) throw new Exception("Randomize regression"); }
    static void Main() {
        var sea=new[]{SeaLevel.Normal,SeaLevel.Low,SeaLevel.Low,SeaLevel.EarthLike,SeaLevel.Normal,SeaLevel.Normal,SeaLevel.EarthLike,SeaLevel.High,SeaLevel.EarthLike,SeaLevel.High,SeaLevel.Normal};
        var axes=new[]{AxialTilt.Normal,AxialTilt.VeryLow,AxialTilt.VeryHigh,AxialTilt.Normal,AxialTilt.High,AxialTilt.Low,AxialTilt.VeryLow,AxialTilt.Low,AxialTilt.High,AxialTilt.VeryLow,AxialTilt.VeryHigh};
        var rain=new[]{3,2,2,4,4,1,5,5,5,6,2};
        var temp=new[]{2,3,1,2,2-0,0,3,2,3,3,2-0};
        var pop=new[]{3,2,2,3,4,2,5,2,3,2,2};
        // Check original native temperature names explicitly, including LittleBitColder.
        var temps=new[]{OverallTemperature.Normal,OverallTemperature.LittleBitWarmer,OverallTemperature.Cold,OverallTemperature.Normal,OverallTemperature.LittleBitColder,OverallTemperature.VeryCold,OverallTemperature.LittleBitWarmer,OverallTemperature.Normal,OverallTemperature.LittleBitWarmer,OverallTemperature.LittleBitWarmer,OverallTemperature.LittleBitColder};
        int n=0;
        for(int flags=0;flags<32;flags++) {
            ModsConfig.Alpha=(flags&1)!=0; ModsConfig.FC=(flags&2)!=0; ModsConfig.BiotechActive=(flags&4)!=0;
            Mountains.TiltAvailable=(flags&8)!=0; CaveIntegration.Available=(flags&16)!=0;
            for(int i=0;i<(ModsConfig.Alpha?11:8);i++) for(int c=4;c<=20;c++) for(int upper=0;upper<2;upper++) {
                Rand.Choice=i;Rand.CoverageChoice=c;Rand.Upper=upper==1;
                var p=new Page();p.RandomizeSupported();
                Check(p.seed=="new-seed" && p.archiveDigest==null && p.coverage==c/20f);
                Check(p.seaLevel==sea[i] && p.tilt==(Mountains.TiltAvailable?axes[i]:AxialTilt.VeryHigh));
                Check((int)p.rain==rain[i] && p.temp==temps[i] && (int)p.pop==(ModsConfig.FC?5:pop[i]));
                Check(p.caves==(CaveIntegration.Available?.5f:1.75f) && p.pollution==(ModsConfig.BiotechActive?.05f:.7f));
                Check(p.mountainHeight==(Rand.Upper?1.25f:.75f) && p.mountainFrequency==(Rand.Upper?1.4f:.6f));
                Check(p.grid==7 && p.riverDensity==.3f && p.ancientRoadDensity==1.5f && p.factionRoadDensity==.8f);
                n++;
            }
        }
        Console.WriteLine($"PASS {n} deterministic original Randomize combinations; guarded settings preserved; inactive-row wiring verified");
    }
}
'''
    suffix=suffix.replace('        var temp=new[]{2,3,1,2,2-0,0,3,2,3,3,2-0};\n','')
    with tempfile.TemporaryDirectory() as d:
        p=pathlib.Path(d)
        (p/'Probe.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net10.0</TargetFramework><OutputType>Exe</OutputType><NuGetAudit>false</NuGetAudit></PropertyGroup></Project>')
        (p/'Program.cs').write_text(prefix+'\n'.join(method(x) for x in ('RandomizeSupported','RandomizeCaveSystems','RandomizePollution'))+suffix)
        (p/'NuGet.Config').write_text('<configuration><packageSources><clear /></packageSources></configuration>')
        subprocess.run(['dotnet','run','--project',str(p/'Probe.csproj'),'-c','Release','--configfile',str(p/'NuGet.Config')],cwd=p,check=True)
