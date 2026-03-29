namespace LayReX.CLI;

internal static class PodRunPrinter
{
    public static void PrintDockerRunExample()
    {
        Console.WriteLine("Quick start (Docker Compose, detached):");
        Console.WriteLine("  layrex pod start");
        Console.WriteLine();
        Console.WriteLine("Manual build/run from the LayeredChat repository root (bash):");
        Console.WriteLine();
        Console.WriteLine("  docker build -f deploy/version-pod/Dockerfile -t layrex-version-host:latest .");
        Console.WriteLine("  docker run --rm -p 8088:8080 \\");
        Console.WriteLine("    -e LAYEREDCHAT_MANIFEST_PATH=/config/manifest.json \\");
        Console.WriteLine("    -e LAYEREDCHAT_LAYER_BUNDLE_ROOT=/layers \\");
        Console.WriteLine("    -v /path/to/manifest.json:/config/manifest.json:ro \\");
        Console.WriteLine("    -v /path/to/bundle:/layers:ro \\");
        Console.WriteLine("    layrex-version-host:latest");
        Console.WriteLine();
        Console.WriteLine("Windows: use backtick ` for line breaks, or one line with absolute host paths for -v.");
        Console.WriteLine();
        Console.WriteLine("Compose (foreground): docker compose -f deploy/version-pod/docker-compose.yml up");
        Console.WriteLine();
        Console.WriteLine("Stop stack started by layrex pod start: layrex pod stop");
        Console.WriteLine("Check health: layrex pod status   (default http://localhost:8088/)");
    }
}
