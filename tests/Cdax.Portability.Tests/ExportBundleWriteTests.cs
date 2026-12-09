using Cdax.Portability;

namespace Cdax.Portability.Tests;

public sealed class ExportBundleWriteTests
{
    private static readonly DateTimeOffset _created = new(2026, 11, 19, 0, 0, 0, TimeSpan.Zero);

    private static List<BundleFile> SampleFiles() => [new("a.txt", [1, 2, 3]), new("sub/b.txt", [4, 5, 6])];

    private static string NewDirectory() => Path.Combine(Path.GetTempPath(), "cdax-bundle-" + Guid.NewGuid().ToString("N"));

    [Fact]
    public void WriteTo_writes_every_file_including_the_manifest()
    {
        var dir = NewDirectory();
        try
        {
            ExportBundleWriter.WriteTo(ExportBundleWriter.Build("inst-1", _created, SampleFiles()), dir);

            Assert.True(File.Exists(Path.Combine(dir, "manifest.json")));
            Assert.Equal([4, 5, 6], File.ReadAllBytes(Path.Combine(dir, "sub", "b.txt")));
        }
        finally
        {
            if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true);
        }
    }

    [Fact]
    public void A_failed_WriteTo_leaves_no_partial_export_behind()
    {
        // "a.txt" is a file, so creating the folder "a.txt" for the second entry fails part-way through the write.
        var files = new List<BundleFile> { new("a.txt", [1, 2, 3]), new("a.txt/b.txt", [4, 5, 6]) };
        var bundle = ExportBundleWriter.Build("inst-1", _created, files);
        var dir = NewDirectory();
        try
        {
            Assert.ThrowsAny<IOException>(() => ExportBundleWriter.WriteTo(bundle, dir));

            Assert.False(Directory.Exists(dir) && Directory.EnumerateFileSystemEntries(dir).Any());

            // The same directory can be used again once the cause is gone.
            ExportBundleWriter.WriteTo(ExportBundleWriter.Build("inst-1", _created, SampleFiles()), dir);
            Assert.True(File.Exists(Path.Combine(dir, "manifest.json")));
        }
        finally
        {
            if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true);
        }
    }

    [Fact]
    public void A_failed_WriteTo_into_an_existing_empty_directory_empties_it_but_keeps_it()
    {
        var files = new List<BundleFile> { new("a.txt", [1]), new("a.txt/b.txt", [2]) };
        var bundle = ExportBundleWriter.Build("inst-1", _created, files);
        var dir = NewDirectory();
        Directory.CreateDirectory(dir);
        try
        {
            Assert.ThrowsAny<IOException>(() => ExportBundleWriter.WriteTo(bundle, dir));

            Assert.True(Directory.Exists(dir));
            Assert.Empty(Directory.EnumerateFileSystemEntries(dir));
        }
        finally
        {
            if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true);
        }
    }
}
