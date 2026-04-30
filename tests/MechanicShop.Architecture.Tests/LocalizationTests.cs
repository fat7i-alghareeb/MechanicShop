using System.Reflection;
using System.Text.Json;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Architecture.Tests;

public class LocalizationTests
{
    private static readonly string BasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "..", "src", "MechanicShop.Api", "Resources");

    [Fact]
    public void AllLocalizationKeys_ShouldExistInJsonFiles()
    {
        // 1. Get all constant values from LocalizationKeys
        var keys = GetConstants(typeof(LocalizationKeys));

        // 2. Load JSON files
        var enJson = LoadJson(Path.Combine(BasePath, "SharedResource.en.json"));
        var arJson = LoadJson(Path.Combine(BasePath, "SharedResource.ar.json"));

        // 3. Assertions
        var missingEn = keys.Where(k => !enJson.ContainsKey(k)).ToList();
        var missingAr = keys.Where(k => !arJson.ContainsKey(k)).ToList();

        Assert.Empty(missingEn);
        Assert.Empty(missingAr);
    }

    private static List<string> GetConstants(Type type)
    {
        var constants = new List<string>();

        // Get constants from the type itself
        constants.AddRange(type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
            .Where(f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
            .Select(f => (string)f.GetValue(null)!));

        // Recursively get constants from nested types
        foreach (var nestedType in type.GetNestedTypes(BindingFlags.Public))
        {
            constants.AddRange(GetConstants(nestedType));
        }

        return constants;
    }

    private static Dictionary<string, string> LoadJson(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Resource file not found at: {path}");
        }

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<Dictionary<string, string>>(json) 
               ?? new Dictionary<string, string>();
    }
}
