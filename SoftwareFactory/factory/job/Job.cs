using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>One job on disk: factory/jobs/&lt;id&gt;/.</summary>
sealed class Job
{
    const string Root = "factory/jobs";
    static readonly JsonSerializerOptions Json = new() { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public required string Id { get; init; }
    public required int Issue { get; init; }
    public required string Title { get; init; }
    public required string Branch { get; init; }
    public required string Worktree { get; init; }
    public int? Pr { get; set; }
    public string Stage { get; set; } = "intake";
    public int Round { get; set; }
    public required int RoundLimit { get; set; }
    public string Risk { get; set; } = "";
    public string[] Surfaces { get; set; } = [];
    public Dictionary<string, string> Reviewers { get; set; } = [];
    public required DateTime Started { get; init; }
    public DateTime? Ended { get; set; }

    /// <summary>How many comments of the author the factory has read.</summary>
    public int CommentsRead { get; set; }

    [JsonIgnore] public string Folder => $"{Root}/{Id}";
    [JsonIgnore] public bool IsFinished => Stage is "merged" or "rejected";
    [JsonIgnore] public bool IsWaiting => Stage is "needs-info" or "needs-human";
    [JsonIgnore] public bool IsRunning => !IsFinished && !IsWaiting;

    /// <summary>The approver said yes. Only the merge of the human is missing.</summary>
    [JsonIgnore] public bool IsApproved => Stage == "approve" && File.Exists($"{Folder}/decision.md") && FirstLine("decision.md") == "APPROVE";

    public static List<Job> All() => !Directory.Exists(Root)
        ? []
        : [.. Directory.GetDirectories(Root).Order()
            .Where(folder => File.Exists($"{folder}/job.json"))
            .Select(folder => Load(Path.GetFileName(folder)))];

    public static Job Load(string id)
    {
        var file = $"{Root}/{id}/job.json";
        return File.Exists(file)
            ? JsonSerializer.Deserialize<Job>(File.ReadAllText(file), Json)!
            : throw new Refused($"there is no job '{id}'");
    }

    public void Save() => Write("job.json", JsonSerializer.Serialize(this, Json));

    public void StartRound()
    {
        Round++;
        Directory.CreateDirectory($"{Folder}/round-{Round}");
    }

    public string Read(string file) =>
        File.Exists($"{Folder}/{file}") ? File.ReadAllText($"{Folder}/{file}") : throw new Refused($"{file} does not exist");

    public string FirstLine(string file) => Read(file).Split('\n')[0].Trim();

    public void Write(string file, string text)
    {
        var path = $"{Folder}/{file}";
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }
}
