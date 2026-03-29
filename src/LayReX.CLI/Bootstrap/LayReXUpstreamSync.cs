using System.ComponentModel;
using System.Diagnostics;

namespace LayReX.CLI;

/// <summary>
/// Keeps a shallow clone of the LayReX GitHub repository under the user profile (for <c>pod</c> and discovery without a monorepo).
/// </summary>
internal static class LayReXUpstreamSync
{
    /// <summary>
    /// Root directory of the cached LayReX tree (contains <c>LayeredChat.sln</c> after a successful clone).
    /// </summary>
    internal static string RepositoryRoot =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "LayReX",
            "upstream");

    /// <summary>
    /// Shallow-clones or fast-forwards the cache to match the default branch on GitHub.
    /// </summary>
    internal static async Task<int> EnsureLatestFromGitHubAsync(CancellationToken cancellationToken)
    {
        var root = RepositoryRoot;
        var gitMarker = Path.Combine(root, ".git");
        if (Directory.Exists(gitMarker))
        {
            return await RunGitAsync("pull --ff-only", root, cancellationToken).ConfigureAwait(false);
        }

        if (Directory.Exists(root) && Directory.EnumerateFileSystemEntries(root).Any())
        {
            Console.Error.WriteLine(
                $"LayReX cache must be a git repo or an empty folder. Remove or fix: {root}");
            return 1;
        }

        var url = LayReXDistributionConstants.UpstreamGitRepositoryUrl;
        if (!Directory.Exists(root))
        {
            var parentDir = Path.GetDirectoryName(root);
            if (string.IsNullOrEmpty(parentDir))
            {
                Console.Error.WriteLine("Invalid LayReX cache path.");
                return 1;
            }

            Directory.CreateDirectory(parentDir);
            var folderName = Path.GetFileName(root);
            return await RunGitAsync($"clone --depth 1 \"{url}\" \"{folderName}\"", parentDir, cancellationToken)
                .ConfigureAwait(false);
        }

        return await RunGitAsync($"clone --depth 1 \"{url}\" .", root, cancellationToken).ConfigureAwait(false);
    }

    private static async Task<int> RunGitAsync(string arguments, string workingDirectory, CancellationToken cancellationToken)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "git",
            Arguments = arguments,
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };

        try
        {
            using var process = new Process { StartInfo = psi };
            if (!process.Start())
            {
                Console.Error.WriteLine("Could not start git.");
                return 1;
            }

            var stdoutTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
            var stderrTask = process.StandardError.ReadToEndAsync(cancellationToken);
            await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
            var stdout = await stdoutTask.ConfigureAwait(false);
            var stderr = await stderrTask.ConfigureAwait(false);
            if (!string.IsNullOrWhiteSpace(stdout))
            {
                Console.WriteLine(stdout.TrimEnd());
            }

            if (!string.IsNullOrWhiteSpace(stderr))
            {
                if (process.ExitCode == 0)
                {
                    Console.WriteLine(stderr.TrimEnd());
                }
                else
                {
                    Console.Error.WriteLine(stderr.TrimEnd());
                }
            }

            if (process.ExitCode != 0)
            {
                Console.Error.WriteLine(
                    "LayReX library sync uses git. Install Git and ensure `git` is on PATH, or set LAYEREDCHAT_REPO to your own checkout.");
            }

            return process.ExitCode;
        }
        catch (Win32Exception ex)
        {
            Console.Error.WriteLine("git was not found on PATH. Install Git to sync LayReX from GitHub, or set LAYEREDCHAT_REPO.");
            Console.Error.WriteLine(ex.Message);
            return 1;
        }
    }
}
