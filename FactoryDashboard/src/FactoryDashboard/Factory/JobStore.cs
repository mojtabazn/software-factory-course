using System.Text.Json;

namespace FactoryDashboard.Factory;

public sealed record JobFile(string Name, DateTime Written)
{
    public bool IsPicture => Name.EndsWith(".png", StringComparison.OrdinalIgnoreCase);
}

/// <summary>Reads the job folders of the factory. Never writes.</summary>
public sealed class JobStore(string folder)
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    readonly string _root = Path.Combine(folder, "factory", "jobs");

    public IReadOnlyList<Job> All() => !Directory.Exists(_root)
        ? []
        : [.. Directory.GetDirectories(_root).Select(TryLoad).OfType<Job>().OrderByDescending(job => job.Started)];

    public IReadOnlyList<JobFile> Files(Job job)
    {
        var folder = FolderOf(job);
        return !Directory.Exists(folder)
            ? []
            : [.. new DirectoryInfo(folder).GetFiles("*", SearchOption.AllDirectories)
                .Where(file => file.Extension is ".md" or ".png")
                .OrderBy(file => file.LastWriteTimeUtc)
                .Select(file => new JobFile(
                    Path.GetRelativePath(folder, file.FullName).Replace('\\', '/'), file.LastWriteTimeUtc))];
    }

    public string? ReadText(Job job, string name) => TryRead(Path.Combine(FolderOf(job), name))?.WithoutFolder(folder);

    /// <summary>PASS, CHANGES, or null while the reviewer still works.</summary>
    public string? Verdict(Job job, string reviewer) =>
        ReadText(job, $"round-{job.Round}/review-{reviewer}.md")?.Split('\n')[0].Replace("VERDICT:", "").Trim();

    /// <summary>The approver said yes. Only the merge of the human is missing.</summary>
    public bool IsApproved(Job job) => job.Stage == "merging"
        || job.Stage == "approve" && ReadText(job, "decision.md")?.Split('\n')[0].Trim() == "APPROVE";

    /// <summary>The full path of a picture, only when it really belongs to that job.</summary>
    public string? PicturePath(string jobId, string name)
    {
        var job = All().FirstOrDefault(job => job.Id == jobId);
        return job is not null && Files(job).Any(file => file.IsPicture && file.Name == name)
            ? Path.GetFullPath(Path.Combine(FolderOf(job), name))
            : null;
    }

    string FolderOf(Job job) => Path.Combine(_root, job.Id);

    static Job? TryLoad(string folder)
    {
        try
        {
            return TryRead(Path.Combine(folder, "job.json")) is { } text ? JsonSerializer.Deserialize<Job>(text, Json) : null;
        }
        catch (JsonException)
        {
            return null; // The factory is writing this file right now. The next change event brings it back.
        }
    }

    static string? TryRead(string path)
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
        catch (IOException)
        {
            return null;
        }
    }
}
