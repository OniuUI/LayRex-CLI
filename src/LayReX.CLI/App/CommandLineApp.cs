using LayReX.ControlPlane.Client;

namespace LayReX.CLI;

internal static class CommandLineApp
{
    public static async Task<int> RunAsync(string[] args)
    {
        if (args.Length == 0)
        {
            PrintHelp();
            return 0;
        }

        try
        {
            var i = 0;
            var cmd = args[i++];

            if (cmd is "-h" or "--help" or "help")
            {
                PrintHelp();
                return 0;
            }

            if (cmd == "pod")
            {
                if (i >= args.Length)
                {
                    Console.Error.WriteLine("Usage: layrex pod run | layrex pod status [-u <versionHostBaseUrl>]");
                    return 1;
                }

                var podSub = args[i++];
                if (podSub == "run")
                {
                    PodRunPrinter.PrintDockerRunExample();
                    return 0;
                }

                if (podSub == "status")
                {
                    var j = i;
                    var podBase = PodUriHelper.ResolvePodBase(args, ref j);
                    if (j < args.Length)
                    {
                        Console.Error.WriteLine("Unexpected arguments after pod status options.");
                        return 1;
                    }

                    return await PodStatusCommand.RunAsync(podBase, CancellationToken.None).ConfigureAwait(false);
                }

                Console.Error.WriteLine("Usage: layrex pod run | layrex pod status [-u <versionHostBaseUrl>]");
                return 1;
            }

            if (cmd == "registry")
            {
                if (i >= args.Length)
                {
                    Console.Error.WriteLine("Usage: layrex registry ping [-s url]");
                    return 1;
                }

                var regSub = args[i++];
                return regSub switch
                {
                    "ping" => await RunRegistryPingAsync(args, i).ConfigureAwait(false),
                    _ => UnknownRegistrySub()
                };
            }

            if (cmd == "stack")
            {
                if (i >= args.Length)
                {
                    Console.Error.WriteLine("Usage: layrex stack list|show|pin <bundlePath> …");
                    return 1;
                }

                var stackSub = args[i++];
                return stackSub switch
                {
                    "list" => RunStackList(args, i),
                    "show" => RunStackShow(args, i),
                    "pin" => RunStackPin(args, i),
                    _ => UnknownStackSub()
                };
            }

            if (cmd != "layer")
            {
                Console.Error.WriteLine("Unknown command. Try: layrex help");
                return 1;
            }

            if (i >= args.Length)
            {
                Console.Error.WriteLine("Missing layer subcommand.");
                return 1;
            }

            var sub = args[i++];
            return sub switch
            {
                "validate" => RunValidate(args, ref i),
                "init" => RunInit(args, ref i),
                "pack" => RunPack(args, ref i),
                "push" => await RunPushAsync(args, i).ConfigureAwait(false),
                "list" => await RunLayerListAsync(args, i).ConfigureAwait(false),
                "versions" => await RunLayerVersionsAsync(args, i).ConfigureAwait(false),
                "pull" => await RunLayerPullAsync(args, i).ConfigureAwait(false),
                "show" => RunLayerShowCommand(args, i),
                _ => UnknownSub()
            };
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.Message);
            return 1;
        }
    }

    private static int UnknownSub()
    {
        Console.Error.WriteLine("Unknown layer subcommand.");
        return 1;
    }

    private static int UnknownStackSub()
    {
        Console.Error.WriteLine("Unknown stack subcommand.");
        return 1;
    }

    private static int UnknownRegistrySub()
    {
        Console.Error.WriteLine("Unknown registry subcommand.");
        return 1;
    }

    private static async Task<int> RunRegistryPingAsync(string[] args, int i)
    {
        var uri = RegistryUriHelper.ResolveBase(args, ref i);

        using var http = new HttpClient { BaseAddress = uri, Timeout = TimeSpan.FromSeconds(30) };
        var response = await http.GetAsync("health", CancellationToken.None).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadAsStringAsync(CancellationToken.None).ConfigureAwait(false);
        Console.WriteLine(string.IsNullOrWhiteSpace(body) ? "OK" : body);
        return 0;
    }

    private static int RunStackList(string[] args, int i)
    {
        string? bundleArg = null;
        if (i < args.Length && !args[i].StartsWith("-", StringComparison.Ordinal))
        {
            bundleArg = args[i++];
        }

        if (i < args.Length)
        {
            Console.Error.WriteLine("Unexpected arguments after bundle path.");
            return 1;
        }

        var bundle = CliPathDefaults.ResolveBundleDirectory(bundleArg);
        return StackCommands.List(bundle);
    }

    private static int RunStackShow(string[] args, int i)
    {
        string? bundleArg = null;
        if (i < args.Length && !args[i].StartsWith("-", StringComparison.Ordinal))
        {
            bundleArg = args[i++];
        }

        if (i < args.Length)
        {
            Console.Error.WriteLine("Unexpected arguments after bundle path.");
            return 1;
        }

        var bundle = CliPathDefaults.ResolveBundleDirectory(bundleArg);
        return StackCommands.Show(bundle);
    }

    private static int RunStackPin(string[] args, int i)
    {
        string? bundleArg = null;
        if (i < args.Length && !args[i].StartsWith("-", StringComparison.Ordinal))
        {
            bundleArg = args[i++];
        }

        string? output = null;
        while (i < args.Length)
        {
            var a = args[i++];
            if (a is "-o" or "--output")
            {
                if (i >= args.Length)
                {
                    throw new InvalidOperationException("Missing value for -o.");
                }

                output = args[i++];
            }
            else
            {
                throw new InvalidOperationException($"Unexpected argument: {a}");
            }
        }

        var bundle = CliPathDefaults.ResolveBundleDirectory(bundleArg);
        var outPath = string.IsNullOrWhiteSpace(output)
            ? CliPathDefaults.DefaultPinnedStackPath(bundle)
            : Path.GetFullPath(output);
        return StackCommands.Pin(bundle, outPath);
    }

    private static async Task<int> RunLayerListAsync(string[] args, int i)
    {
        var uri = RegistryUriHelper.ResolveBase(args, ref i);

        using var http = new HttpClient { BaseAddress = uri };
        using var client = new LayReXRegistryClient(http);
        var ids = await client.ListLayerIdsAsync(CancellationToken.None).ConfigureAwait(false);
        if (ids.Count == 0)
        {
            Console.WriteLine("(no layers)");
            return 0;
        }

        foreach (var id in ids.Order(StringComparer.Ordinal))
        {
            Console.WriteLine(id);
        }

        return 0;
    }

    private static async Task<int> RunLayerVersionsAsync(string[] args, int i)
    {
        if (i >= args.Length)
        {
            Console.Error.WriteLine("Usage: layrex layer versions <layerId> [-s url]");
            return 1;
        }

        var layerId = args[i++];
        var uri = RegistryUriHelper.ResolveBase(args, ref i);

        using var http = new HttpClient { BaseAddress = uri };
        using var client = new LayReXRegistryClient(http);
        var versions = await client.ListVersionsAsync(layerId, CancellationToken.None).ConfigureAwait(false);
        if (versions.Count == 0)
        {
            Console.WriteLine("(no versions)");
            return 0;
        }

        foreach (var v in versions.Order(StringComparer.Ordinal))
        {
            Console.WriteLine(v);
        }

        return 0;
    }

    private static async Task<int> RunLayerPullAsync(string[] args, int i)
    {
        if (i + 1 >= args.Length)
        {
            Console.Error.WriteLine("Usage: layrex layer pull <layerId> <version> [-o <file>] [-s url]");
            return 1;
        }

        var layerId = args[i++];
        var version = args[i++];
        string? output = null;
        string? serverFlag = null;
        while (i < args.Length)
        {
            var a = args[i++];
            if (a is "-o" or "--output")
            {
                if (i >= args.Length)
                {
                    throw new InvalidOperationException("Missing value for -o.");
                }

                output = args[i++];
            }
            else if (a is "-s" or "--server")
            {
                if (i >= args.Length)
                {
                    throw new InvalidOperationException("Missing value for -s.");
                }

                serverFlag = args[i++];
            }
            else
            {
                throw new InvalidOperationException($"Unexpected argument: {a}");
            }
        }

        Uri uri;
        if (!string.IsNullOrWhiteSpace(serverFlag))
        {
            var trimmed = serverFlag.TrimEnd('/');
            if (!Uri.TryCreate(trimmed + "/", UriKind.Absolute, out var explicitUri))
            {
                Console.Error.WriteLine("Invalid -s / --server URL.");
                return 1;
            }

            uri = explicitUri;
        }
        else
        {
            var z = 0;
            uri = RegistryUriHelper.ResolveBase(Array.Empty<string>(), ref z);
        }

        if (string.IsNullOrWhiteSpace(output))
        {
            output = CliPathDefaults.DefaultPulledLayerJsonPath(layerId, version);
        }

        using var http = new HttpClient { BaseAddress = uri };
        using var client = new LayReXRegistryClient(http);
        var json = await client.DownloadLayerJsonAsync(layerId, version, CancellationToken.None).ConfigureAwait(false);
        var outPath = Path.GetFullPath(output);
        Directory.CreateDirectory(Path.GetDirectoryName(outPath)!);
        await File.WriteAllTextAsync(outPath, json, CancellationToken.None).ConfigureAwait(false);
        Console.WriteLine($"Wrote {outPath}");
        return 0;
    }

    private static int RunLayerShowCommand(string[] args, int i)
    {
        var remaining = args.Length - i;
        if (remaining < 2)
        {
            Console.Error.WriteLine("Usage: layrex layer show <layerId> <version> [<bundlePath>]");
            return 1;
        }

        string bundle;
        string layerId;
        string version;
        if (remaining == 2)
        {
            bundle = CliPathDefaults.ResolveBundleDirectory(null);
            layerId = args[i++];
            version = args[i++];
        }
        else if (remaining == 3)
        {
            bundle = CliPathDefaults.ResolveBundleDirectory(args[i++]);
            layerId = args[i++];
            version = args[i++];
        }
        else
        {
            Console.Error.WriteLine("Usage: layrex layer show <layerId> <version> [<bundlePath>]");
            return 1;
        }

        return LayerLocalCommands.ShowLocal(bundle, layerId, version);
    }

    private static int RunValidate(string[] args, ref int i)
    {
        string? explicitPath = null;
        if (i < args.Length)
        {
            explicitPath = args[i++];
        }

        if (i < args.Length)
        {
            Console.Error.WriteLine("Usage: layrex layer validate [<bundlePath>]");
            return 1;
        }

        var bundle = CliPathDefaults.ResolveBundleDirectory(explicitPath);
        BundleValidator.Validate(bundle);
        Console.WriteLine("OK: bundle is valid.");
        return 0;
    }

    private static int RunInit(string[] args, ref int i)
    {
        string? output = null;
        string? layerId = null;
        string? version = null;
        while (i < args.Length)
        {
            var a = args[i++];
            if (a is "-o" or "--output")
            {
                if (i >= args.Length)
                {
                    throw new InvalidOperationException("Missing value for --output.");
                }

                output = args[i++];
            }
            else if (a == "--layer-id")
            {
                if (i >= args.Length)
                {
                    throw new InvalidOperationException("Missing value for --layer-id.");
                }

                layerId = args[i++];
            }
            else if (a == "--version")
            {
                if (i >= args.Length)
                {
                    throw new InvalidOperationException("Missing value for --version.");
                }

                version = args[i++];
            }
            else
            {
                throw new InvalidOperationException($"Unexpected argument: {a}");
            }
        }

        if (string.IsNullOrWhiteSpace(output) || string.IsNullOrWhiteSpace(layerId) || string.IsNullOrWhiteSpace(version))
        {
            Console.Error.WriteLine("Usage: layrex layer init -o <dir> --layer-id <id> --version <semver>");
            return 1;
        }

        LayerInit.Scaffold(output, layerId, version);
        Console.WriteLine($"Scaffolded bundle at {Path.GetFullPath(output)}");
        return 0;
    }

    private static int RunPack(string[] args, ref int i)
    {
        string? bundleArg = null;
        if (i < args.Length && !args[i].StartsWith("-", StringComparison.Ordinal))
        {
            bundleArg = args[i++];
        }

        string? output = null;
        while (i < args.Length)
        {
            var a = args[i++];
            if (a is "-o" or "--output")
            {
                if (i >= args.Length)
                {
                    throw new InvalidOperationException("Missing value for -o.");
                }

                output = args[i++];
            }
            else
            {
                throw new InvalidOperationException($"Unexpected argument: {a}");
            }
        }

        var bundle = CliPathDefaults.ResolveBundleDirectory(bundleArg);
        var zipPath = string.IsNullOrWhiteSpace(output)
            ? CliPathDefaults.DefaultPackZipPath(bundle)
            : Path.GetFullPath(output);
        BundlePacker.Pack(bundle, zipPath);
        Console.WriteLine($"Wrote {zipPath}");
        return 0;
    }

    private static async Task<int> RunPushAsync(string[] args, int i)
    {
        string? bundleArg = null;
        if (i < args.Length && !args[i].StartsWith("-", StringComparison.Ordinal))
        {
            bundleArg = args[i++];
        }

        var baseUri = RegistryUriHelper.ResolveBase(args, ref i);
        var bundle = CliPathDefaults.ResolveBundleDirectory(bundleArg);
        await BundlePusher.PushAsync(bundle, baseUri, CancellationToken.None).ConfigureAwait(false);
        Console.WriteLine("Push completed.");
        return 0;
    }

    private static void PrintHelp()
    {
        Console.WriteLine("LayReX CLI");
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
        Console.WriteLine("  layrex pod run");
        Console.WriteLine("  layrex pod status [-u <versionHostBaseUrl>]");
        Console.WriteLine("Defaults: registry http://localhost:5050/ unless LAYREX_REGISTRY or LAYREX_SERVER or -s.");
        Console.WriteLine("Version host: http://localhost:8088/ unless LAYREX_VERSION_POD, LAYREX_POD, LAYEREDCHAT_VERSION_HOST, or -u.");
        Console.WriteLine("Bundle: optional path, or LAYREX_BUNDLE / LAYEREDCHAT_LAYER_BUNDLE_ROOT, or nearest stack.json upward from cwd.");
    }
}
