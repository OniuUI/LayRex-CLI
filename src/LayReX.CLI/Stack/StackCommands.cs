using System.Text.Json;
using LayeredChat;

namespace LayReX.CLI;

internal static class StackCommands
{
    public static int List(string bundleRoot)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bundleRoot);
        var root = Path.GetFullPath(bundleRoot);
        var stackPath = Path.Combine(root, "stack.json");
        if (!File.Exists(stackPath))
        {
            Console.Error.WriteLine($"stack.json not found: {stackPath}");
            return 1;
        }

        var stack = LayerStackManifestJson.Deserialize(File.ReadAllText(stackPath));
        if (stack.Layers.Count == 0)
        {
            Console.WriteLine("(empty stack)");
            return 0;
        }

        foreach (var e in stack.Layers)
        {
            Console.WriteLine($"{e.LayerId}\t{e.Version}");
        }

        return 0;
    }

    public static int Show(string bundleRoot)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bundleRoot);
        var root = Path.GetFullPath(bundleRoot);
        var stackPath = Path.Combine(root, "stack.json");
        if (!File.Exists(stackPath))
        {
            Console.Error.WriteLine($"stack.json not found: {stackPath}");
            return 1;
        }

        var json = File.ReadAllText(stackPath);
        try
        {
            using var doc = JsonDocument.Parse(json);
            Console.WriteLine(JsonSerializer.Serialize(doc, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (JsonException)
        {
            Console.WriteLine(json);
        }

        return 0;
    }

    public static int Pin(string bundleRoot, string outputPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bundleRoot);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);
        BundleValidator.Validate(Path.GetFullPath(bundleRoot));
        var root = Path.GetFullPath(bundleRoot);
        var stackPath = Path.Combine(root, "stack.json");
        var json = File.ReadAllText(stackPath);
        var stack = LayerStackManifestJson.Deserialize(json);
        var pinned = new LayerStackManifest
        {
            SchemaVersion = stack.SchemaVersion,
            Layers = stack.Layers.Select(e => new LayerReferenceEntry
            {
                LayerId = e.LayerId.Trim(),
                Version = e.Version.Trim()
            }).ToList()
        };
        var outFull = Path.GetFullPath(outputPath);
        Directory.CreateDirectory(Path.GetDirectoryName(outFull)!);
        File.WriteAllText(outFull, LayerStackManifestJson.Serialize(pinned));
        Console.WriteLine($"Wrote pinned stack (resolved paths validated on disk): {outFull}");
        return 0;
    }
}
