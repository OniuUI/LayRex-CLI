namespace LayReX.CLI;

/// <summary>
/// Finds a LayReX / LayeredChat repository root that contains the version-pod compose file.
/// </summary>
internal static class LayeredChatRepoLocator
{
    /// <summary>
    /// Returns the directory that contains <c>LayeredChat.sln</c> and <c>deploy/version-pod/docker-compose.yml</c>,
    /// using <c>LAYEREDCHAT_REPO</c> / <c>LAYREX_REPO</c>, the <c>layrex install</c> / <c>update</c> GitHub cache, walking up from the current directory, or <c>libs/LayeredChat</c> under the current directory.
    /// </summary>
    public static string? TryFindLayeredChatRootWithVersionPodCompose()
    {
        var fromEnv = Environment.GetEnvironmentVariable("LAYEREDCHAT_REPO")
                      ?? Environment.GetEnvironmentVariable("LAYREX_REPO");
        if (IsVersionPodComposeRoot(fromEnv))
        {
            return Path.GetFullPath(fromEnv!);
        }

        if (IsVersionPodComposeRoot(LayReXUpstreamSync.RepositoryRoot))
        {
            return Path.GetFullPath(LayReXUpstreamSync.RepositoryRoot);
        }

        for (var dir = Directory.GetCurrentDirectory();
             !string.IsNullOrEmpty(dir);
             dir = Directory.GetParent(dir)?.FullName ?? string.Empty)
        {
            if (IsVersionPodComposeRoot(dir))
            {
                return Path.GetFullPath(dir);
            }

            var nested = Path.Combine(dir, "libs", "LayeredChat");
            if (IsVersionPodComposeRoot(nested))
            {
                return Path.GetFullPath(nested);
            }
        }

        return null;
    }

    private static bool IsVersionPodComposeRoot(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
        {
            return false;
        }

        return File.Exists(Path.Combine(path, "deploy", "version-pod", "docker-compose.yml"))
               && File.Exists(Path.Combine(path, "LayeredChat.sln"));
    }
}
