namespace LayReX.CLI;

/// <summary>
/// Dispatches <c>layrex layer</c> subcommands to bundle-local or registry-backed handlers.
/// </summary>
internal static class LayerCommandHandler
{
    /// <summary>
    /// Runs a layer subcommand. <paramref name="i"/> is the index of the first token after <c>layer</c>.
    /// </summary>
    internal static async Task<int> RunAsync(string[] args, int i)
    {
        if (i >= args.Length)
        {
            Console.Error.WriteLine("Missing layer subcommand.");
            return 1;
        }

        var sub = args[i++];
        return sub switch
        {
            "validate" => LayerBundleCli.RunValidate(args, ref i),
            "init" => LayerBundleCli.RunInit(args, ref i),
            "pack" => LayerBundleCli.RunPack(args, ref i),
            "push" => await LayerBundleCli.RunPushAsync(args, i).ConfigureAwait(false),
            "list" => await LayerRegistryCli.RunListAsync(args, i).ConfigureAwait(false),
            "versions" => await LayerRegistryCli.RunVersionsAsync(args, i).ConfigureAwait(false),
            "pull" => await LayerRegistryCli.RunPullAsync(args, i).ConfigureAwait(false),
            "show" => LayerBundleCli.RunShow(args, i),
            _ => UnknownSubcommand()
        };
    }

    private static int UnknownSubcommand()
    {
        Console.Error.WriteLine("Unknown layer subcommand.");
        return 1;
    }
}
