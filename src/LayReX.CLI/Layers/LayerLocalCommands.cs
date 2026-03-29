using System.Text.Json;
using LayeredChat;

namespace LayReX.CLI;

internal static class LayerLocalCommands
{
    public static int ShowLocal(string bundleRoot, string layerId, string version)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bundleRoot);
        ArgumentException.ThrowIfNullOrWhiteSpace(layerId);
        ArgumentException.ThrowIfNullOrWhiteSpace(version);
        var path = Path.Combine(Path.GetFullPath(bundleRoot), "layers", layerId.Trim(), version.Trim(), "layer.json");
        if (!File.Exists(path))
        {
            Console.Error.WriteLine($"Not found: {path}");
            return 1;
        }

        var json = File.ReadAllText(path);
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
}
