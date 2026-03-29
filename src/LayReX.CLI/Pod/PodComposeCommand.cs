using System.ComponentModel;
using System.Diagnostics;

namespace LayReX.CLI;

/// <summary>
/// Runs <c>docker compose</c> for <c>deploy/version-pod/docker-compose.yml</c> in a LayeredChat repository root.
/// </summary>
internal static class PodComposeCommand
{
    /// <summary>
    /// Runs <c>docker compose ... up -d</c> in <paramref name="repoRoot"/>.
    /// </summary>
    public static async Task<int> UpDetachedAsync(string repoRoot, CancellationToken cancellationToken)
    {
        return await RunAsync(
                repoRoot,
                "up -d",
                "Started version pod in the background (docker compose up -d).",
                cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Runs <c>docker compose ... down</c> in <paramref name="repoRoot"/>.
    /// </summary>
    public static async Task<int> DownAsync(string repoRoot, CancellationToken cancellationToken)
    {
        return await RunAsync(
                repoRoot,
                "down",
                "Stopped version pod stack (docker compose down).",
                cancellationToken)
            .ConfigureAwait(false);
    }

    private static async Task<int> RunAsync(
        string repoRoot,
        string composeTrailingArgs,
        string successLine,
        CancellationToken cancellationToken)
    {
        var composeFile = Path.Combine(repoRoot, "deploy", "version-pod", "docker-compose.yml");
        if (!File.Exists(composeFile))
        {
            Console.Error.WriteLine($"Missing compose file: {composeFile}");
            return 1;
        }

        var arguments = $"compose -f deploy/version-pod/docker-compose.yml {composeTrailingArgs}";
        var psi = new ProcessStartInfo
        {
            FileName = "docker",
            Arguments = arguments,
            WorkingDirectory = repoRoot,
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
                Console.Error.WriteLine("Could not start docker.");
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

            if (process.ExitCode != 0)
            {
                if (!string.IsNullOrWhiteSpace(stderr))
                {
                    Console.Error.WriteLine(stderr.TrimEnd());
                }

                Console.Error.WriteLine($"docker exited with code {process.ExitCode}.");
                return process.ExitCode;
            }

            if (!string.IsNullOrWhiteSpace(stderr))
            {
                Console.Error.WriteLine(stderr.TrimEnd());
            }

            Console.WriteLine(successLine);
            Console.WriteLine($"Working directory: {repoRoot}");
            Console.WriteLine("Check: layrex pod status");
            return 0;
        }
        catch (Win32Exception ex)
        {
            Console.Error.WriteLine("Docker was not found on PATH. Install Docker Desktop and ensure `docker` runs in a terminal.");
            Console.Error.WriteLine(ex.Message);
            return 1;
        }
    }
}
