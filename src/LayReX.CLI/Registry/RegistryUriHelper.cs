namespace LayReX.CLI;

/// <summary>
/// Parses registry base URL from flags, environment variables, or the local default.
/// </summary>
internal static class RegistryUriHelper
{
    /// <summary>
    /// Reads optional <c>-s</c> / <c>--server</c> from <paramref name="args"/> starting at <paramref name="i"/>,
    /// then <c>LAYREX_REGISTRY</c> / <c>LAYREX_SERVER</c>, then <see cref="CliPathDefaults.DefaultRegistryBaseUrl"/>.
    /// </summary>
    public static Uri ResolveBase(string[] args, ref int i)
    {
        var server = ReadServerFromArgsAndEnvironment(args, ref i);
        if (string.IsNullOrWhiteSpace(server))
        {
            var trimmed = CliPathDefaults.DefaultRegistryBaseUrl.TrimEnd('/') + "/";
            if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var def))
            {
                throw new InvalidOperationException("Invalid built-in default registry URL.");
            }

            return def;
        }

        if (!TryParseBase(server, out var uri))
        {
            throw new InvalidOperationException($"Invalid registry URL: {server}");
        }

        return uri;
    }

    private static string? ReadServerFromArgsAndEnvironment(string[] args, ref int i)
    {
        var server = Environment.GetEnvironmentVariable("LAYREX_REGISTRY")
                     ?? Environment.GetEnvironmentVariable("LAYREX_SERVER");
        while (i < args.Length)
        {
            if (args[i] is "-s" or "--server")
            {
                if (i + 1 >= args.Length)
                {
                    throw new InvalidOperationException("Missing value for -s / --server.");
                }

                server = args[i + 1];
                i += 2;
                continue;
            }

            throw new InvalidOperationException($"Unexpected argument: {args[i]}");
        }

        return server;
    }

    private static bool TryParseBase(string? server, out Uri baseUri)
    {
        if (string.IsNullOrWhiteSpace(server))
        {
            baseUri = null!;
            return false;
        }

        var trimmed = server.TrimEnd('/');
        if (!Uri.TryCreate(trimmed + "/", UriKind.Absolute, out var parsed))
        {
            baseUri = null!;
            return false;
        }

        baseUri = parsed;
        return true;
    }
}
