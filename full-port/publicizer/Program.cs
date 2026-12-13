using Mono.Cecil;
if(args.Length!=2 || File.Exists(args[1]) || Path.GetDirectoryName(Path.GetFullPath(args[0]))==Path.GetDirectoryName(Path.GetFullPath(args[1]))) throw new ArgumentException("Output must be a new file in a separate directory.");
using var resolver=new DefaultAssemblyResolver();
resolver.AddSearchDirectory(Path.GetDirectoryName(Path.GetFullPath(args[0]))!);
resolver.AddSearchDirectory(Path.GetDirectoryName(typeof(object).Assembly.Location)!);
using var a=AssemblyDefinition.ReadAssembly(args[0], new ReaderParameters { AssemblyResolver=resolver });
Console.WriteLine(a.Name.FullName);
foreach(var r in a.MainModule.AssemblyReferences) Console.WriteLine(r.FullName);
int types=0, fields=0, methods=0;
void Visit(TypeDefinition t) {
 if(t.Name=="<Module>") return;
 t.Attributes=(t.Attributes & ~TypeAttributes.VisibilityMask) | (t.IsNested ? TypeAttributes.NestedPublic : TypeAttributes.Public); types++;
 foreach(var f in t.Fields){f.Attributes=(f.Attributes&~FieldAttributes.FieldAccessMask)|FieldAttributes.Public;fields++;}
 foreach(var m in t.Methods){m.Attributes=(m.Attributes&~MethodAttributes.MemberAccessMask)|MethodAttributes.Public;methods++;}
 foreach(var n in t.NestedTypes) Visit(n);
}
foreach(var t in a.MainModule.Types) Visit(t);
a.Write(args[1]); Console.WriteLine($"Publicized {types} types, {fields} fields, {methods} methods (private compile-only copy)");
