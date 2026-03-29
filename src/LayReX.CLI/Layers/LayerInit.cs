using LayeredChat;

namespace LayReX.CLI;

internal static class LayerInit
{
    public static void Scaffold(string outputRoot, string layerId, string version)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outputRoot);
        ArgumentException.ThrowIfNullOrWhiteSpace(layerId);
        ArgumentException.ThrowIfNullOrWhiteSpace(version);
        var root = Path.GetFullPath(outputRoot);
        Directory.CreateDirectory(root);
        var stackPath = Path.Combine(root, "stack.json");
        var stack = new LayerStackManifest
        {
            SchemaVersion = 1,
            Layers = [new LayerReferenceEntry { LayerId = layerId, Version = version }]
        };
        File.WriteAllText(stackPath, LayerStackManifestJson.Serialize(stack));
        var layerDir = Path.Combine(root, "layers", layerId, version);
        Directory.CreateDirectory(layerDir);
        var contribution = new LayerContribution
        {
            SchemaVersion = 1,
            LayerId = layerId,
            SemanticVersion = version,
            InstructionFragment = "Replace with your system instruction fragment."
        };
        File.WriteAllText(Path.Combine(layerDir, "layer.json"), LayerContributionJson.Serialize(contribution));
    }
}
