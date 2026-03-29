namespace LayReX.CLI;

/// <summary>
/// Parses arguments for <c>layrex stack</c> and delegates to <see cref="StackCommands"/>.
/// </summary>
internal static class StackCommandHandler
{
    /// <summary>
    /// Runs a stack subcommand. On entry, <paramref name="i"/> is the index of the first token after <c>stack</c>.
    /// </summary>
    internal static int Run(string[] args, ref int i)
    {
        if (i >= args.Length)
        {
            Console.Error.WriteLine("Usage: layrex stack list|show|pin <bundlePath> …");
            return 1;
        }

        var stackSub = args[i++];
        return stackSub switch
        {
            "list" => RunList(args, i),
            "show" => RunShow(args, i),
            "pin" => RunPin(args, i),
            _ => UnknownSubcommand()
        };
    }

    private static int RunList(string[] args, int i)
    {
        string? bundleArg = null;
        if (i < args.Length && !args[i].StartsWith("-", StringComparison.Ordinal))
        {
            bundleArg = args[i++];
        }

        if (i < args.Length)
        {
            Console.Error.WriteLine("Unexpected arguments after bundle path.");
            return 1;
        }

        var bundle = CliPathDefaults.ResolveBundleDirectory(bundleArg);
        return StackCommands.List(bundle);
    }

    private static int RunShow(string[] args, int i)
    {
        string? bundleArg = null;
        if (i < args.Length && !args[i].StartsWith("-", StringComparison.Ordinal))
        {
            bundleArg = args[i++];
        }

        if (i < args.Length)
        {
            Console.Error.WriteLine("Unexpected arguments after bundle path.");
            return 1;
        }

        var bundle = CliPathDefaults.ResolveBundleDirectory(bundleArg);
        return StackCommands.Show(bundle);
    }

    private static int RunPin(string[] args, int i)
    {
        string? bundleArg = null;
        if (i < args.Length && !args[i].StartsWith("-", StringComparison.Ordinal))
        {
            bundleArg = args[i++];
        }

        string? output = null;
        while (i < args.Length)
        {
            var a = args[i++];
            if (a is "-o" or "--output")
            {
                if (i >= args.Length)
                {
                    throw new InvalidOperationException("Missing value for -o.");
                }

                output = args[i++];
            }
            else
            {
                throw new InvalidOperationException($"Unexpected argument: {a}");
            }
        }

        var bundle = CliPathDefaults.ResolveBundleDirectory(bundleArg);
        var outPath = string.IsNullOrWhiteSpace(output)
            ? CliPathDefaults.DefaultPinnedStackPath(bundle)
            : Path.GetFullPath(output);
        return StackCommands.Pin(bundle, outPath);
    }

    private static int UnknownSubcommand()
    {
        Console.Error.WriteLine("Unknown stack subcommand.");
        return 1;
    }
}
