namespace LayReX.CLI;

/// <summary>
/// Explains how to fix common registry connectivity failures for operators.
/// </summary>
internal static class RegistryConnectionHints
{
    /// <summary>
    /// Writes stderr guidance after a failed HTTP call to the layer registry.
    /// </summary>
    internal static void WriteAfterHttpFailure(Uri registryBase, string? errorMessage)
    {
        if (!string.IsNullOrWhiteSpace(errorMessage))
        {
            Console.Error.WriteLine(errorMessage);
        }

        Console.Error.WriteLine($"Registry base URL: {registryBase}");
        Console.Error.WriteLine(
            "The registry is a separate process. Start LayeredChat.ControlPlane locally, point -s / LAYREX_REGISTRY at your deployment, then retry.");
        Console.Error.WriteLine("Check reachability: layrex registry ping [-s <url>]");
    }
}
