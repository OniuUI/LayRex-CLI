using System.IO.Compression;

namespace LayReX.CLI;

internal static class BundlePacker
{
    public static void Pack(string bundleRoot, string outputZipPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bundleRoot);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputZipPath);
        BundleValidator.Validate(bundleRoot);
        var fullRoot = Path.GetFullPath(bundleRoot);
        var outFull = Path.GetFullPath(outputZipPath);
        Directory.CreateDirectory(Path.GetDirectoryName(outFull)!);
        if (File.Exists(outFull))
        {
            File.Delete(outFull);
        }

        ZipFile.CreateFromDirectory(fullRoot, outFull, CompressionLevel.Optimal, includeBaseDirectory: false);
    }
}
