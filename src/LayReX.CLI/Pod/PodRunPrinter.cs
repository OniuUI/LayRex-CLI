namespace LayReX.CLI;

internal static class PodRunPrinter
{
    public static void PrintDockerRunExample()
    {
        Console.WriteLine("Example: run the LayReX version pod from the LayeredChat repo root:");
        Console.WriteLine();
        Console.WriteLine("  docker build -f deploy/version-pod/Dockerfile -t layrex-version-host:latest .");
        Console.WriteLine("  docker run --rm -p 8088:8080 \\");
        Console.WriteLine("    -e LAYEREDCHAT_MANIFEST_PATH=/config/manifest.json \\");
        Console.WriteLine("    -e LAYEREDCHAT_LAYER_BUNDLE_ROOT=/layers \\");
        Console.WriteLine("    -v /path/to/manifest.json:/config/manifest.json:ro \\");
        Console.WriteLine("    -v /path/to/bundle:/layers:ro \\");
        Console.WriteLine("    layrex-version-host:latest");
        Console.WriteLine();
        Console.WriteLine("Or use: docker compose -f deploy/version-pod/docker-compose.yml up");
        Console.WriteLine();
        Console.WriteLine("Check the running host: layrex pod status   (default http://localhost:8088/)");
    }
}
