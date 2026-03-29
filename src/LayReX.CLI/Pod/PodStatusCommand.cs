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
            return 1;
        }
    }
}
