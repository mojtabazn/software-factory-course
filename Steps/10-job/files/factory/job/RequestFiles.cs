using System.IO.Compression;
using System.Text.RegularExpressions;

/// <summary>
/// The files that the author sent with a request, such as a design. An issue holds only text, so they wait
/// on the branch "factory-files" in a folder of their own. The issue names that folder in a hidden line.
/// </summary>
static partial class RequestFiles
{
    const string Branch = "factory-files";

    /// <summary>Copies them to files/ in the job folder and returns their names.</summary>
    public static string[] Save(Issue issue, Job job)
    {
        var mark = Mark().Match(issue.Text);
        if (!mark.Success)
            return [];

        var folder = $"{job.Folder}/files";
        Directory.CreateDirectory(folder);
        var archive = $"{folder}.zip";
        Shell.Run("git", ["fetch", "origin", Branch]);
        Shell.Run("git", ["archive", "--format=zip", $"--output={archive}", $"origin/{Branch}:{mark.Groups[1].Value}"]);
        ZipFile.ExtractToDirectory(archive, folder, overwriteFiles: true);
        File.Delete(archive);
        return [.. Directory.GetFiles(folder).Select(file => Path.GetFileName(file)).Order()];
    }

    [GeneratedRegex(@"^<!-- factory-files: ([a-z0-9-]+) -->\s*$", RegexOptions.Multiline)]
    private static partial Regex Mark();
}
