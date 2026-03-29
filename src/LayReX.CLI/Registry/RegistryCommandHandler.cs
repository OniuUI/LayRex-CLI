using System.Net.Http;
using System.Net.Sockets;

namespace LayReX.CLI;

/// <summary>
/// Dispatches <c>layrex registry</c> subcommands.
/// </summary>
internal static class RegistryCommandHandler
{
    /// <summary>
    /// Runs a registry subcommand. <paramref name="i"/> is the index of the first token after <c>registry</c>.
    /// </summary>
    internal static async Task<int> RunAsync(string[] args, int i)
    {
        if (i >= args.Length)
        {
            Console.Error.WriteLine("Usage: layrex registry ping [-s url]");
            return 1;
        }

        var regSub = args[i++];
        return regSub switch
        {
            "ping" => await RunPingAsync(args, i).ConfigureAwait(false),
            _ => UnknownSubcommand()
        };
    }

    private static async Task<int> RunPingAsync(string[] args, int i)
    {
        var uri = RegistryUriHelper.ResolveBase(args, ref i);

        try
        {
            using var http = new HttpClient { BaseAddress = uri, Timeout = TimeSpan.FromSeconds(30) };
            var response = await http.GetAsync("health", CancellationToken.None).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            var body = await response.Content.ReadAsStringAsync(CancellationToken.None).ConfigureAwait(false);
            Console.WriteLine(string.IsNullOrWhiteSpace(body) ? "OK" : body);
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

    private static int UnknownSubcommand()
    {
        Console.Error.WriteLine("Unknown registry subcommand.");
        return 1;
    }
}
