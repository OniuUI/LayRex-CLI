namespace LayReX.CLI;

/// <summary>
/// Calls the version host <c>GET /health</c> and prints the result.
/// </summary>
internal static class PodStatusCommand
{
    /// <summary>
    /// Runs a health request against the pod base URL.
    /// </summary>
    public static async Task<int> RunAsync(Uri podBase, CancellationToken cancellationToken)
    {
        using var http = new HttpClient { BaseAddress = podBase, Timeout = TimeSpan.FromSeconds(20) };
        try
        {
            using var response = await http.GetAsync(new Uri("health", UriKind.Relative), cancellationToken)
                .ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                Console.Error.WriteLine($"{(int)response.StatusCode} {response.ReasonPhrase}");
                if (!string.IsNullOrWhiteSpace(body))
                {
                    Console.Error.WriteLine(body.Trim());
                }

                return 1;
            }

            var line = string.IsNullOrWhiteSpace(body) ? "OK" : body.Trim();
            Console.WriteLine($"pod {podBase}  {line}");
            return 0;
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException)
        {
            Console.Error.WriteLine($"Version host unreachable at {podBase}");
            Console.Error.WriteLine(ex.Message);
            var msg = ex.Message;
            if (msg.Contains("refused", StringComparison.OrdinalIgnoreCase)
                || msg.Contains("actively refused", StringComparison.OrdinalIgnoreCase)
                || msg.Contains("No connection could be made", StringComparison.OrdinalIgnoreCase))
            {
                Console.Error.WriteLine();
                Console.Error.WriteLine(
                    "Nothing is listening on that port yet. From your machine, run: layrex pod start");
                Console.Error.WriteLine(
                    "(LayReX CLI looks for LayeredChat at LAYEREDCHAT_REPO or under ./libs/LayeredChat from your cwd.)");
            }

            return 1;
        }
    }
}
