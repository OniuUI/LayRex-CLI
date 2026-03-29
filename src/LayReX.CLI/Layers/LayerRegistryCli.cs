using System.Net.Http;
using System.Net.Sockets;
using LayReX.ControlPlane.Client;

namespace LayReX.CLI;

/// <summary>
/// CLI orchestration for layer commands that call the registry HTTP API.
/// </summary>
internal static class LayerRegistryCli
{
    /// <summary>
    /// Lists layer identifiers from the registry.
    /// </summary>
    internal static async Task<int> RunListAsync(string[] args, int i)
    {
        var uri = RegistryUriHelper.ResolveBase(args, ref i);

        try
        {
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
        catch (HttpRequestException ex)
        {
            RegistryConnectionHints.WriteAfterHttpFailure(uri, ex.Message);
            return 1;
        }
        catch (SocketException ex)
        {
            RegistryConnectionHints.WriteAfterHttpFailure(uri, ex.Message);
            return 1;
        }
        catch (TaskCanceledException ex)
        {
            RegistryConnectionHints.WriteAfterHttpFailure(uri, ex.Message);
            return 1;
        }
    }

    /// <summary>
    /// Lists published versions for a layer id.
    /// </summary>
    internal static async Task<int> RunVersionsAsync(string[] args, int i)
    {
        if (i >= args.Length)
        {
            Console.Error.WriteLine("Usage: layrex layer versions <layerId> [-s url]");
            return 1;
        }

        var layerId = args[i++];
        var uri = RegistryUriHelper.ResolveBase(args, ref i);

        try
        {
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
        catch (HttpRequestException ex)
        {
            RegistryConnectionHints.WriteAfterHttpFailure(uri, ex.Message);
            return 1;
        }
        catch (SocketException ex)
        {
            RegistryConnectionHints.WriteAfterHttpFailure(uri, ex.Message);
            return 1;
        }
        catch (TaskCanceledException ex)
        {
            RegistryConnectionHints.WriteAfterHttpFailure(uri, ex.Message);
            return 1;
        }
    }

    /// <summary>
    /// Downloads a <c>layer.json</c> document from the registry.
    /// </summary>
    internal static async Task<int> RunPullAsync(string[] args, int i)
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

        try
        {
            using var http = new HttpClient { BaseAddress = uri };
            using var client = new LayReXRegistryClient(http);
            var json = await client.DownloadLayerJsonAsync(layerId, version, CancellationToken.None)
                .ConfigureAwait(false);
            var outPath = Path.GetFullPath(output);
            Directory.CreateDirectory(Path.GetDirectoryName(outPath)!);
            await File.WriteAllTextAsync(outPath, json, CancellationToken.None).ConfigureAwait(false);
            Console.WriteLine($"Wrote {outPath}");
            return 0;
        }
        catch (HttpRequestException ex)
        {
            RegistryConnectionHints.WriteAfterHttpFailure(uri, ex.Message);
            return 1;
        }
        catch (SocketException ex)
        {
            RegistryConnectionHints.WriteAfterHttpFailure(uri, ex.Message);
            return 1;
        }
        catch (TaskCanceledException ex)
        {
            RegistryConnectionHints.WriteAfterHttpFailure(uri, ex.Message);
            return 1;
        }
    }
}
