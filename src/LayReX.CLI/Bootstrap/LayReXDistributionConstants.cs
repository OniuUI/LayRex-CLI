namespace LayReX.CLI;

/// <summary>
/// Published package identity and upstream source locations for bootstrap commands.
/// </summary>
internal static class LayReXDistributionConstants
{
    /// <summary>
    /// NuGet package id for the <c>layrex</c> global tool (published from GitHub CI).
    /// </summary>
    internal const string CliNuGetPackageId = "LayReX.CLI";

    /// <summary>
    /// HTTPS remote for the LayReX / LayeredChat tree (library, deploy assets, samples).
    /// </summary>
    internal const string UpstreamGitRepositoryUrl = "https://github.com/OniuUI/LayReX.git";
}
