#nullable enable
using Mono.Cecil;
using Mono.Cecil.Cil;
var refs=Path.GetFullPath(args[0]);
using var resolver=new DefaultAssemblyResolver();
resolver.AddSearchDirectory(refs);
resolver.AddSearchDirectory(Path.GetDirectoryName(typeof(object).Assembly.Location)!);
foreach(var p in args.Skip(1)) resolver.AddSearchDirectory(Path.GetDirectoryName(Path.GetFullPath(p))!);
var rp=new ReaderParameters { AssemblyResolver=resolver };
var names=new HashSet<string>{"Assembly-CSharp","UnityStubs","Waylith","0Harmony","com.rlabrecque.steamworks.net"};
int members=0, typeRefs=0, fail=0, nonPublic=0, patches=0, forwarders=0;
string? Scope(TypeReference t) => t.Scope is AssemblyNameReference a ? a.Name : null;
IEnumerable<TypeDefinition> AllTypes(IEnumerable<TypeDefinition> roots){foreach(var t in roots){yield return t;foreach(var n in AllTypes(t.NestedTypes))yield return n;}}
foreach(var path in args.Skip(1)) {
 using var a=AssemblyDefinition.ReadAssembly(path,rp); var m=a.MainModule;
 Console.WriteLine(a.Name.FullName);
 Console.WriteLine("TargetFramework: "+a.CustomAttributes.FirstOrDefault(x=>x.AttributeType.FullName=="System.Runtime.Versioning.TargetFrameworkAttribute")?.ConstructorArguments[0].Value);
 foreach(var attr in a.CustomAttributes.Where(x=>x.AttributeType.Name.Contains("IgnoresAccess"))) Console.WriteLine("Access: "+attr.ConstructorArguments[0].Value);
 foreach(var t in m.GetTypeReferences().Where(t=>names.Contains(Scope(t)??""))) { typeRefs++; try { if(t.Resolve()==null) throw new Exception("unresolved type"); } catch(Exception e){fail++;Console.WriteLine("FAIL type "+t.FullName+": "+e.Message);} }
 foreach(var member in m.GetMemberReferences().Where(x=>names.Contains(Scope(x.DeclaringType)??""))) {
  members++; try {
   if(member is MethodReference mr){var d=mr.Resolve();if(d==null)throw new Exception("unresolved method"); if(!d.IsPublic){nonPublic++;Console.WriteLine("Non-public: "+member.FullName+" ["+Scope(member.DeclaringType)+"]");}}
   else if(member is FieldReference fr){var d=fr.Resolve();if(d==null)throw new Exception("unresolved field");if(!d.IsPublic){nonPublic++;Console.WriteLine("Non-public: "+member.FullName+" ["+Scope(member.DeclaringType)+"]");}}
  }catch(Exception e){fail++;Console.WriteLine("FAIL member "+member.FullName+": "+e.Message);}
 }
 foreach(var t in AllTypes(m.Types)) if(t.CustomAttributes.Any(a=>a.AttributeType.FullName=="HarmonyLib.HarmonyPatch")) {patches++; Console.WriteLine("Patch class: "+t.FullName);}
 foreach(var t in m.ExportedTypes.Where(x=>x.IsForwarder)){forwarders++;try{if(t.Resolve()==null)throw new Exception("unresolved forwarded type");}catch(Exception e){fail++;Console.WriteLine("FAIL forwarder "+t.FullName+": "+e.Message);}}
}
Console.WriteLine($"RESULT: {typeRefs} game/reference types, {members} game/reference members, {nonPublic} non-public members (requires access bypass), {patches} Harmony patch classes, {forwarders} shim forwarders, {fail} unresolved references");
return fail==0?0:1;
