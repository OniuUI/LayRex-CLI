namespace LayReX.CLI;

/// <summary>
/// Prints the built-in command summary for <c>layrex</c>.
/// </summary>
internal static class CliHelp
{
    /// <summary>
    /// Writes usage lines and default environment behavior to standard output.
    /// </summary>
    internal static void Print()
    {
        Console.WriteLine("LayReX CLI");
        Console.WriteLine("  layrex install");
        Console.WriteLine("  layrex update");
        Console.WriteLine("  layrex layer validate [<bundlePath>]");
        Console.WriteLine("  layrex layer init -o <dir> --layer-id <id> --version <semver>");
        Console.WriteLine("  layrex layer pack [<bundlePath>] [-o <zipPath>]");
        Console.WriteLine("  layrex layer push [<bundlePath>] [-s <registryBaseUrl>]");
        Console.WriteLine("  layrex layer list [-s <registryBaseUrl>]");
        Console.WriteLine("  layrex layer versions <layerId> [-s <registryBaseUrl>]");
        Console.WriteLine("  layrex layer pull <layerId> <version> [-o <file>] [-s <url>]");
        Console.WriteLine("  layrex layer show <layerId> <version> [<bundlePath>]");
        Console.WriteLine("  layrex stack list|show [<bundlePath>]");
        Console.WriteLine("  layrex stack pin [<bundlePath>] [-o <file>]");
        Console.WriteLine("  layrex registry ping [-s <url>]");
        Console.WriteLine("  layrex pod start | stop | run");
        Console.WriteLine("  layrex pod status [-u <versionHostBaseUrl>]");
        Console.WriteLine("install: git sync LayReX from GitHub to local app data, then dotnet tool install -g LayReX.CLI (latest NuGet).");
        Console.WriteLine("update: dotnet tool update -g LayReX.CLI, then git pull LayReX cache (needs git + dotnet on PATH).");
        Console.WriteLine("layer list / push / pull / registry ping: need a running registry unless you pass -s to another URL.");
        Console.WriteLine("Defaults: registry http://localhost:5050/ unless LAYREX_REGISTRY or LAYREX_SERVER or -s.");
        Console.WriteLine("Version host: http://localhost:8088/ unless LAYREX_VERSION_POD, LAYREX_POD, LAYEREDCHAT_VERSION_HOST, or -u.");
        Console.WriteLine("pod start/stop: LAYEREDCHAT_REPO, LayReX cache from layrex install/update, monorepo libs/LayeredChat, or cwd walk-up.");
        Console.WriteLine("Bundle: optional path, or LAYREX_BUNDLE / LAYEREDCHAT_LAYER_BUNDLE_ROOT, or nearest stack.json upward from cwd.");
    }
}
