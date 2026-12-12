// Static, private-reference API contract check (Mono.Cecil): no game process needed.
using Mono.Cecil;
using System.Security.Cryptography;

if (args.Length != 1)
    throw new ArgumentException("Usage: dotnet run --project tests/BridgeApiContracts -- /absolute/private-refs");

string path = Path.Combine(Path.GetFullPath(args[0]), "Assembly-CSharp.dll");
if (!File.Exists(path)) throw new FileNotFoundException("Missing private RimWorld-1.7 Assembly-CSharp.dll", path);
using var game = AssemblyDefinition.ReadAssembly(path);
Console.WriteLine($"Checking {game.Name.FullName}; SHA256 {Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)))}");

TypeDefinition RequireType(string fullName) =>
    game.MainModule.GetType(fullName) ?? throw new Exception($"1.7 type missing: {fullName}");

MethodDefinition RequireMethod(TypeDefinition type, string name, params string[] parameters)
{
    var methods = type.Methods.Where(m => m.Name == name &&
        m.Parameters.Select(p => p.ParameterType.FullName).SequenceEqual(parameters)).ToList();
    if (methods.Count != 1)
        throw new Exception($"1.7 method mismatch: {type.FullName}.{name}({string.Join(",", parameters)}); " +
            $"candidates: {string.Join(" | ", type.Methods.Where(m=>m.Name==name).Select(m=>m.FullName))}");
    Console.WriteLine($"PASS: {methods[0].FullName}");
    return methods[0];
}

void RequireMember(TypeDefinition type, string name)
{
    if (!type.Fields.Any(f => f.Name == name) &&
        !type.Properties.Any(p => p.Name == name))
        throw new Exception($"1.7 field/property missing: {type.FullName}.{name}");
    Console.WriteLine($"PASS: {type.FullName}.{name}");
}

// Check exact method contracts used by the new game-facing bridge.
var wc = RequireType("RimWorld.Planet.WorldComponent");
RequireMethod(wc, ".ctor", "RimWorld.Planet.World");
RequireMethod(wc, "ExposeData");
RequireMethod(wc, "FinalizeInit", "System.Boolean");

var world = RequireType("RimWorld.Planet.World");
RequireMember(world, "grid");
// Generic World.GetComponent<T>() need not be called in AP03.3.

var grid = RequireType("RimWorld.Planet.WorldGrid");
RequireMember(grid, "Surface");
var longLat = RequireMethod(layer, "LongLatOf", "System.Int32");
var center = RequireMethod(layer, "GetTileCenter", "System.Int32");
if (longLat.ReturnType.FullName != "UnityEngine.Vector2" ||
    center.ReturnType.FullName != "UnityEngine.Vector3")
    throw new Exception($"1.7 coordinate type changed: {longLat.ReturnType.FullName}/{center.ReturnType.FullName}");

var layer = RequireType("RimWorld.Planet.PlanetLayer");
RequireMember(layer, "Tiles");
RequireMember(layer, "TilesCount");
var tile = RequireType("RimWorld.Planet.Tile");
foreach (string member in new[] { "elevation", "temperature", "rainfall", "swampiness" })
    RequireMember(tile, member);

var scribe = RequireType("Verse.Scribe");
RequireMember(scribe, "mode");
var scribeValues = RequireType("Verse.Scribe_Values");
foreach (var fieldType in new[] { "System.Int32", "System.Boolean" })
{
    string byref = fieldType + "&";
    var candidates = scribeValues.Methods.Where(m => m.Name == "Look" &&
        m.Parameters.Count >= 3 &&
        m.Parameters[0].ParameterType.FullName == byref &&
        m.Parameters[1].ParameterType.FullName == "System.String" &&
        m.Parameters[2].ParameterType.FullName == fieldType).ToList();
    if (candidates.Count == 0)
        throw new Exception($"1.7 Scribe_Values.Look(ref {fieldType}, string, {fieldType} [optional...]) missing");
    Console.WriteLine($"PASS: {candidates[0].FullName}");
}
RequireType("Verse.LoadSaveMode");
RequireType("Verse.Noise.ModuleBase");

Console.WriteLine("PASS: staged AP03.3 bridge API contract verified against the supplied 1.7 game assembly. " +
    "No method execution, Harmony patch, climate serialization or in-game test performed.");
