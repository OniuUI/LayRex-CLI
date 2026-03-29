namespace LayReX.CLI;

/// <summary>
/// CLI parsing and orchestration for layer commands that operate on bundle directories (validate, scaffold, pack, push, local show).
/// </summary>
internal static class LayerBundleCli
{
    /// <summary>
    /// Validates a bundle directory layout.
    /// </summary>
    internal static int RunValidate(string[] args, ref int i)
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

    /// <summary>
    /// Scaffolds a new bundle directory from <c>layer init</c> flags.
    /// </summary>
    internal static int RunInit(string[] args, ref int i)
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

    /// <summary>
    /// Packs a bundle into a zip file.
    /// </summary>
    internal static int RunPack(string[] args, ref int i)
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

    /// <summary>
    /// Uploads a bundle to the registry.
    /// </summary>
    internal static async Task<int> RunPushAsync(string[] args, int i)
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

    /// <summary>
    /// Pretty-prints a <c>layer.json</c> from the resolved bundle.
    /// </summary>
    internal static int RunShow(string[] args, int i)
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
}
