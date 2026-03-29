using LayeredChat;
using LayReX.ControlPlane.Client;

namespace LayReX.CLI;

internal static class BundlePusher
{
    public static async Task PushAsync(string bundleRoot, Uri registryBase, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bundleRoot);
        ArgumentNullException.ThrowIfNull(registryBase);
        BundleValidator.Validate(bundleRoot);
        var stackPath = Path.Combine(bundleRoot, "stack.json");
        var stack = LayerStackManifestJson.Deserialize(File.ReadAllText(stackPath));
        using var http = new HttpClient { BaseAddress = registryBase };
        using var client = new LayReXRegistryClient(http);
        foreach (var entry in stack.Layers)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var layerJsonPath = Path.Combine(bundleRoot, "layers", entry.LayerId.Trim(), entry.Version.Trim(), "layer.json");
            var json = await File.ReadAllTextAsync(layerJsonPath, cancellationToken).ConfigureAwait(false);
            await client.PushLayerJsonAsync(entry.LayerId.Trim(), entry.Version.Trim(), json, cancellationToken)
                .ConfigureAwait(false);
        }
    }
}
