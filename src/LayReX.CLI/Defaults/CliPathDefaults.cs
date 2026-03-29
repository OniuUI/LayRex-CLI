namespace LayReX.CLI;

/// <summary>
/// Resolves bundle roots and default artifact paths so most commands work from a repo or bundle folder without repeating paths.
/// </summary>
internal static class CliPathDefaults
{
    /// <summary>
    /// Default LayeredChat.ControlPlane base URL when <c>LAYREX_REGISTRY</c> / <c>LAYREX_SERVER</c> and <c>-s</c> are not set (matches typical local <c>dotnet run --urls http://localhost:5050</c>).
    /// </summary>
    public const string DefaultRegistryBaseUrl = "http://localhost:5050/";

    /// <summary>
    /// Resolves the bundle directory: explicit path, environment, or nearest <c>stack.json</c> walking up from the current directory.
    /// </summary>
    public static string ResolveBundleDirectory(string? explicitPathOrNull)
    {
        if (!string.IsNullOrWhiteSpace(explicitPathOrNull))
        {
            return Path.GetFullPath(explicitPathOrNull);
        }

        foreach (var envName in new[] { "LAYREX_BUNDLE", "LAYEREDCHAT_LAYER_BUNDLE_ROOT" })
        {
            var raw = Environment.GetEnvironmentVariable(envName);
            if (string.IsNullOrWhiteSpace(raw))
            {
                continue;
            }

            var full = Path.GetFullPath(raw);
            if (Directory.Exists(full))
            {
                return full;
            }
        }

        var start = Directory.GetCurrentDirectory();
        for (var dir = start; !string.IsNullOrEmpty(dir); dir = Directory.GetParent(dir)?.FullName ?? string.Empty)
        {
            if (File.Exists(Path.Combine(dir, "stack.json")))
            {
                return dir;
            }
        }

        throw new InvalidOperationException(
            "No bundle directory: pass a path, set LAYREX_BUNDLE or LAYEREDCHAT_LAYER_BUNDLE_ROOT, or run from a folder that contains stack.json (or a parent of one).");
    }

    /// <summary>
    /// Default zip path for <c>layer pack</c>: <c>&lt;bundleFolderName&gt;.zip</c> in the current directory.
    /// </summary>
    public static string DefaultPackZipPath(string bundleRootFullPath)
    {
        var name = new DirectoryInfo(bundleRootFullPath).Name;
        if (string.IsNullOrWhiteSpace(name))
        {
            name = "bundle";
        }

        return Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), name + ".zip"));
    }

    /// <summary>
    /// Default output for <c>layer pull</c>: <c>./layers/&lt;layerId&gt;/&lt;version&gt;/layer.json</c> under the current directory.
    /// </summary>
    public static string DefaultPulledLayerJsonPath(string layerId, string version)
    {
        return Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "layers", layerId.Trim(), version.Trim(), "layer.json"));
    }

    /// <summary>
    /// Default pinned stack path next to the bundle.
    /// </summary>
    public static string DefaultPinnedStackPath(string bundleRootFullPath)
    {
        return Path.Combine(bundleRootFullPath, "stack.pinned.json");
    }
}
