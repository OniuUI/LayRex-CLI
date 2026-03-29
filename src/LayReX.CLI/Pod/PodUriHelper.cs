namespace LayReX.CLI;

/// <summary>
/// Resolves the version-host (pod) base URL from flags, environment, or the local default (compose maps 8088→8080).
/// </summary>
internal static class PodUriHelper
{
    /// <summary>
    /// Default when no URL is configured: host port from <c>deploy/version-pod/docker-compose.yml</c> (8088→container 8080).
    /// </summary>
    public const string DefaultVersionPodBaseUrl = "http://localhost:8088/";

    /// <summary>
    /// Reads optional <c>-u</c> / <c>--url</c> from <paramref name="args"/> starting at <paramref name="i"/>,
    /// then <c>LAYREX_VERSION_POD</c>, <c>LAYREX_POD</c>, <c>LAYEREDCHAT_VERSION_HOST</c>, then <see cref="DefaultVersionPodBaseUrl"/>.
    /// </summary>
    public static Uri ResolvePodBase(string[] args, ref int i)
    {
        var url = Environment.GetEnvironmentVariable("LAYREX_VERSION_POD")
                  ?? Environment.GetEnvironmentVariable("LAYREX_POD")
                  ?? Environment.GetEnvironmentVariable("LAYEREDCHAT_VERSION_HOST");
        while (i < args.Length)
        {
            if (args[i] is "-u" or "--url")
            {
                if (i + 1 >= args.Length)
                {
                    throw new InvalidOperationException("Missing value for -u / --url.");
                }

                url = args[i + 1];
                i += 2;
                continue;
            }

            throw new InvalidOperationException($"Unexpected argument: {args[i]}");
        }

        if (string.IsNullOrWhiteSpace(url))
        {
            url = DefaultVersionPodBaseUrl;
        }

        var trimmed = url.TrimEnd('/') + "/";
        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri))
        {
            throw new InvalidOperationException($"Invalid version-pod URL: {url}");
        }

        return uri;
    }
}
