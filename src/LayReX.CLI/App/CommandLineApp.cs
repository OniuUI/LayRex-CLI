namespace LayReX.CLI;

/// <summary>
/// Top-level entry for parsing argv and dispatching to command handlers.
/// </summary>
internal static class CommandLineApp
{
    /// <summary>
    /// Parses arguments and runs the matching subcommand.
    /// </summary>
    public static async Task<int> RunAsync(string[] args)
    {
        if (args.Length == 0)
        {
            CliHelp.Print();
            return 0;
        }

        try
        {
            var i = 0;
            var cmd = args[i++];

            if (cmd is "-h" or "--help" or "help")
            {
                CliHelp.Print();
                return 0;
            }

            if (cmd == "install")
            {
                if (i < args.Length)
                {
                    Console.Error.WriteLine("Usage: layrex install");
                    Console.Error.WriteLine(
                        "Syncs LayReX from GitHub to the local cache, then installs the latest LayReX.CLI from NuGet.org.");
                    return 1;
                }

                return await SelfToolCommandHandler.InstallAsync(CancellationToken.None).ConfigureAwait(false);
            }

            if (cmd == "update")
            {
                if (i < args.Length)
                {
                    Console.Error.WriteLine("Usage: layrex update");
                    Console.Error.WriteLine(
                        "Updates LayReX.CLI from NuGet.org, then updates the LayReX GitHub cache used for pod compose.");
                    return 1;
                }

                return await SelfToolCommandHandler.UpdateAsync(CancellationToken.None).ConfigureAwait(false);
            }

            if (cmd == "pod")
            {
                return await PodCommandHandler.RunAsync(args, i).ConfigureAwait(false);
            }

            if (cmd == "registry")
            {
                return await RegistryCommandHandler.RunAsync(args, i).ConfigureAwait(false);
            }

            if (cmd == "stack")
            {
                return StackCommandHandler.Run(args, ref i);
            }

            if (cmd != "layer")
            {
                Console.Error.WriteLine("Unknown command. Try: layrex help");
                return 1;
            }

            return await LayerCommandHandler.RunAsync(args, i).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.Message);
            return 1;
        }
    }
}
