namespace LayReX.CLI;

/// <summary>
/// Dispatches <c>layrex pod</c> subcommands (compose lifecycle, hints, health).
/// </summary>
internal static class PodCommandHandler
{
    /// <summary>
    /// Runs a pod subcommand. <paramref name="i"/> is the index of the first token after <c>pod</c>.
    /// </summary>
    internal static async Task<int> RunAsync(string[] args, int i)
    {
        if (i >= args.Length)
        {
            Console.Error.WriteLine(
                "Usage: layrex pod start | stop | run | status [-u <versionHostBaseUrl>]");
            return 1;
        }

        var podSub = args[i++];
        if (podSub == "run")
        {
            PodRunPrinter.PrintDockerRunExample();
            return 0;
        }

        if (podSub == "start")
        {
            if (i < args.Length)
            {
                Console.Error.WriteLine("Unexpected arguments after pod start.");
                return 1;
            }

            var root = LayeredChatRepoLocator.TryFindLayeredChatRootWithVersionPodCompose();
            if (string.IsNullOrEmpty(root))
            {
                Console.Error.WriteLine(
                    "Could not find LayeredChat with deploy/version-pod/docker-compose.yml.");
                Console.Error.WriteLine(
                    "Run from your monorepo root (with libs/LayeredChat), from inside libs/LayeredChat, or set LAYEREDCHAT_REPO / LAYREX_REPO.");
                return 1;
            }

            return await PodComposeCommand.UpDetachedAsync(root, CancellationToken.None).ConfigureAwait(false);
        }

        if (podSub == "stop")
        {
            if (i < args.Length)
            {
                Console.Error.WriteLine("Unexpected arguments after pod stop.");
                return 1;
            }

            var root = LayeredChatRepoLocator.TryFindLayeredChatRootWithVersionPodCompose();
            if (string.IsNullOrEmpty(root))
            {
                Console.Error.WriteLine(
                    "Could not find LayeredChat with deploy/version-pod/docker-compose.yml.");
                Console.Error.WriteLine(
                    "Set LAYEREDCHAT_REPO / LAYREX_REPO or run from a directory above libs/LayeredChat.");
                return 1;
            }

            return await PodComposeCommand.DownAsync(root, CancellationToken.None).ConfigureAwait(false);
        }

        if (podSub == "status")
        {
            var j = i;
            var podBase = PodUriHelper.ResolvePodBase(args, ref j);
            if (j < args.Length)
            {
                Console.Error.WriteLine("Unexpected arguments after pod status options.");
                return 1;
            }

            return await PodStatusCommand.RunAsync(podBase, CancellationToken.None).ConfigureAwait(false);
        }

        Console.Error.WriteLine(
            "Usage: layrex pod start | stop | run | status [-u <versionHostBaseUrl>]");
        return 1;
    }
}
