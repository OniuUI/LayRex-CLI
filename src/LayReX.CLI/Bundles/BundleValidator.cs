using LayeredChat;

namespace LayReX.CLI;

internal static class BundleValidator
{
    public static void Validate(string bundleRoot)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bundleRoot);
        if (!Directory.Exists(bundleRoot))
        {
            throw new DirectoryNotFoundException($"Bundle directory not found: {bundleRoot}");
        }

        var stackPath = Path.Combine(bundleRoot, "stack.json");
        if (!File.Exists(stackPath))
        {
            throw new FileNotFoundException("stack.json is required at bundle root.", stackPath);
        }

        var stackJson = File.ReadAllText(stackPath);
        var stack = LayerStackManifestJson.Deserialize(stackJson);
        if (stack.Layers.Count == 0)
        {
            throw new InvalidOperationException("stack.json must list at least one layer.");
        }

        foreach (var entry in stack.Layers)
        {
            if (string.IsNullOrWhiteSpace(entry.LayerId) || string.IsNullOrWhiteSpace(entry.Version))
            {
                throw new InvalidOperationException("Each stack entry needs layerId and version.");
            }

            var layerJsonPath = Path.Combine(bundleRoot, "layers", entry.LayerId.Trim(), entry.Version.Trim(), "layer.json");
            if (!File.Exists(layerJsonPath))
            {
                throw new FileNotFoundException($"Missing layer.json for {entry.LayerId}@{entry.Version}.", layerJsonPath);
            }

            var layerJson = File.ReadAllText(layerJsonPath);
            var contribution = LayerContributionJson.Deserialize(layerJson);
            foreach (var rel in contribution.InstructionMarkdownFiles)
            {
                if (string.IsNullOrWhiteSpace(rel))
                {
                    continue;
                }

                var mdPath = Path.Combine(Path.GetDirectoryName(layerJsonPath)!, rel.Replace('/', Path.DirectorySeparatorChar));
                if (!File.Exists(mdPath))
                {
                    throw new FileNotFoundException($"Instruction file '{rel}' missing for layer {entry.LayerId}@{entry.Version}.", mdPath);
                }
            }
        }
    }
}
