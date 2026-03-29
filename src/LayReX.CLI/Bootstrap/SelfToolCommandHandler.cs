using System.ComponentModel;
using System.Diagnostics;

namespace LayReX.CLI;

/// <summary>
/// Installs or updates the global tool from NuGet.org (latest published build) and syncs the LayReX GitHub tree to the local cache.
/// </summary>
internal static class SelfToolCommandHandler
{
    /// <summary>
    /// Syncs LayReX from GitHub, then installs the latest <see cref="LayReXDistributionConstants.CliNuGetPackageId"/> global tool from NuGet.
    /// </summary>
    internal static async Task<int> InstallAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("Syncing LayReX library from GitHub…");
        var gitExit = await LayReXUpstreamSync.EnsureLatestFromGitHubAsync(cancellationToken).ConfigureAwait(false);

        Console.WriteLine("Installing LayReX.CLI global tool (latest from NuGet.org)…");
        var version = await NuGetLatestPackageVersion
            .TryGetLatestVersionAsync(LayReXDistributionConstants.CliNuGetPackageId, cancellationToken)
            .ConfigureAwait(false);
        var toolArgs = version is null
            ? $"tool install -g {LayReXDistributionConstants.CliNuGetPackageId}"
            : $"tool install -g {LayReXDistributionConstants.CliNuGetPackageId} --version {version}";
        if (version is not null)
        {
            Console.WriteLine($"Resolved NuGet version: {version}");
        }

        var toolExit = await RunDotnetAsync(toolArgs, cancellationToken).ConfigureAwait(false);
        if (toolExit == 0)
        {
            Console.WriteLine(
                "LayReX.CLI install finished. Ensure ~/.dotnet/tools (or Windows equivalent) is on PATH.");
            Console.WriteLine($"LayReX library cache: {LayReXUpstreamSync.RepositoryRoot}");
        }

        if (toolExit != 0)
        {
            return toolExit;
        }

        return gitExit;
    }

    /// <summary>
    /// Updates the global tool to the latest NuGet version, then fast-forwards the LayReX GitHub cache.
    /// </summary>
    internal static async Task<int> UpdateAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("Updating LayReX.CLI global tool from NuGet.org…");
        var toolExit = await RunDotnetAsync(
                $"tool update -g {LayReXDistributionConstants.CliNuGetPackageId}",
                cancellationToken)
            .ConfigureAwait(false);
        if (toolExit != 0)
        {
            return toolExit;
        }

        Console.WriteLine("LayReX CLI updated. Syncing LayReX library from GitHub…");
        var gitExit = await LayReXUpstreamSync.EnsureLatestFromGitHubAsync(cancellationToken).ConfigureAwait(false);
        if (gitExit == 0)
        {
            Console.WriteLine($"LayReX library cache: {LayReXUpstreamSync.RepositoryRoot}");
        }

        return gitExit;
    }

    private static async Task<int> RunDotnetAsync(string arguments, CancellationToken cancellationToken)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = arguments,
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
                Console.Error.WriteLine("Could not start dotnet.");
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
                WriteHintsAfterDotnetFailure(arguments, stderr);
            }

            return process.ExitCode;
        }
        catch (Win32Exception ex)
        {
            Console.Error.WriteLine("dotnet was not found on PATH. Install the .NET SDK so `dotnet` runs in this terminal.");
            Console.Error.WriteLine(ex.Message);
            return 1;
        }
    }

    private static void WriteHintsAfterDotnetFailure(string arguments, string stderr)
    {
        var lower = stderr.ToLowerInvariant();
        if (arguments.Contains("install", StringComparison.Ordinal) && lower.Contains("already installed"))
        {
            Console.Error.WriteLine("If you meant to refresh the tool and library, run: layrex update");
        }
        else if (arguments.Contains("update", StringComparison.Ordinal) &&
                 (lower.Contains("not found") || lower.Contains("no tool")))
        {
            Console.Error.WriteLine("If the tool is not installed yet, run: layrex install");
        }
    }
}
