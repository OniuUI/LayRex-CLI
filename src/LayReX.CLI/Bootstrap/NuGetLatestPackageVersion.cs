using System.Net.Http;
using System.Text.Json;

namespace LayReX.CLI;

/// <summary>
/// Resolves the newest published version from the NuGet.org flat container index (no extra packages required).
/// </summary>
internal static class NuGetLatestPackageVersion
{
    /// <summary>
    /// Returns the latest listed version for <paramref name="packageId"/>, or <c>null</c> if the feed has no entry or the request failed.
    /// </summary>
    internal static async Task<string?> TryGetLatestVersionAsync(string packageId, CancellationToken cancellationToken)
    {
        var lower = packageId.ToLowerInvariant();
        var url = $"https://api.nuget.org/v3-flatcontainer/{lower}/index.json";
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
            http.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "LayReX-CLI/1.0 (bootstrap)");
            using var response = await http.GetAsync(url, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken)
                .ConfigureAwait(false);
            if (!doc.RootElement.TryGetProperty("versions", out var versions) ||
                versions.ValueKind != JsonValueKind.Array ||
                versions.GetArrayLength() == 0)
            {
                return null;
            }

            var last = versions[versions.GetArrayLength() - 1].GetString();
            return string.IsNullOrWhiteSpace(last) ? null : last;
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (TaskCanceledException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
