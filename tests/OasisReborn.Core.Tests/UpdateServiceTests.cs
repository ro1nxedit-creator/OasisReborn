using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using OasisReborn.Core.Update;
using Xunit;

namespace OasisReborn.Core.Tests;

public class UpdateServiceTests
{
    private static string NewTempDirectory()
    {
        var directory = Path.Combine(Path.GetTempPath(), "oasis-update-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        return directory;
    }

    private static string CreateZip(string directory, string json)
    {
        var zipPath = Path.Combine(directory, "update.zip");
        using var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create);
        var entry = zip.CreateEntry("update.json");
        using var writer = new StreamWriter(entry.Open(), Encoding.UTF8);
        writer.Write(json);
        return zipPath;
    }

    [Fact]
    public void The_local_version_comes_from_the_manifest()
    {
        var directory = NewTempDirectory();

        try
        {
            File.WriteAllText(Path.Combine(directory, "manifest.json"), "{ \"version\": \"abc1234\", \"files\": {} }");

            var service = new UpdateService(directory);

            Assert.Equal("abc1234", service.LocalVersion);
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Fact]
    public void The_local_version_is_null_without_a_manifest()
    {
        var directory = NewTempDirectory();

        try
        {
            Assert.Null(new UpdateService(directory).LocalVersion);
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    [Fact]
    public void An_update_package_is_incremental_only_when_it_starts_from_the_local_version()
    {
        var directory = NewTempDirectory();

        try
        {
            var zip = CreateZip(directory, "{ \"from\": \"abc1234\", \"to\": \"def5678\", \"files\": [] }");

            Assert.True(UpdateService.IsIncrementalFor(zip, "abc1234"));
            Assert.False(UpdateService.IsIncrementalFor(zip, "9999999"));
            Assert.False(UpdateService.IsIncrementalFor(zip, null));
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }
}
