using System.Text.Json.Nodes;

namespace FactoryDashboard.Factory;

/// <summary>Asks GitHub every half minute which issues carry the label of the factory.</summary>
public sealed class GitHubIssues(Shell shell, ILogger<GitHubIssues> log) : IRequests
{
    static readonly TimeSpan Pause = TimeSpan.FromSeconds(30);

    readonly GitHubFiles _files = new(shell);
    readonly CancellationTokenSource _stop = new();
    int _started;

    public event Action? Changed;
    public IReadOnlyList<QueuedIssue> Queued { get; private set; } = [];
    public IReadOnlyDictionary<int, IssueOrigin> Origins { get; private set; } = new Dictionary<int, IssueOrigin>();
    public string? RepositoryUrl { get; private set; }
    public string? Problem { get; private set; }

    /// <summary>Starts with the first page that shows this product. A product that nobody opens costs nothing.</summary>
    public void Start()
    {
        if (Interlocked.Exchange(ref _started, 1) == 0)
            _ = Repeat(_stop.Token);
    }

    async Task Repeat(CancellationToken stopping)
    {
        using var timer = new PeriodicTimer(Pause);
        do
            await Refresh();
        while (!stopping.IsCancellationRequested && await timer.WaitForNextTickAsync(CancellationToken.None));
    }

    public void FilesChanged() { }

    public async Task Refresh()
    {
        try
        {
            RepositoryUrl ??= (string?)(await Json("repo", "view", "--json", "url"))["url"];
            var issues = await Json("issue", "list", "--label", "factory", "--state", "open", "--limit", "100",
                "--json", "number,title,author,comments");
            Queued = [.. issues.AsArray().Select(issue => Read(issue!)).OrderBy(issue => issue.Number)];
            // Without the label: the factory takes it off when it rejects a request.
            var all = await Json("issue", "list", "--state", "all", "--limit", "500", "--json", "number,author,createdAt");
            Origins = all.AsArray().ToDictionary(issue => issue!["number"]!.GetValue<int>(), issue => ReadOrigin(issue!));
            Problem = null;
        }
        catch (Exception problem)
        {
            log.LogWarning(problem, "GitHub did not answer");
            Problem = "GitHub does not answer. The queue can be old.";
        }
        Changed?.Invoke();
    }

    public async Task<string?> Create(Request request)
    {
        string? folder = null;
        if (request.Attachments.Count > 0)
        {
            try
            {
                folder = await _files.Save(request.Attachments);
            }
            catch (InvalidOperationException problem)
            {
                return $"GitHub did not take the files: {problem.Message}";
            }
        }
        var text = Path.GetTempFileName();
        await File.WriteAllTextAsync(text, request.ToMarkdown(folder, $"{RepositoryUrl}/blob/{GitHubFiles.Branch}/{folder}"));
        var result = await shell.Try("gh", "issue", "create", "--title", request.Title, "--body-file", text, "--label", "factory");
        File.Delete(text);
        await Refresh();
        return result;
    }

    public async Task<string?> Answer(Job job, string text)
    {
        var problem = await shell.Try("gh", "issue", "comment", $"{job.Issue}", "--body", text);
        await Refresh();
        return problem;
    }

    /// <summary>GitHub still demands green checks.</summary>
    public async Task<string?> Accept(Job job) =>
        await shell.Try("gh", "pr", "merge", $"{job.Pr}", "--merge")
        ?? await shell.Try("dotnet", "run", "factory/job.cs", "--", "queue");

    public static QueuedIssue Read(JsonNode issue)
    {
        var author = Login(issue);
        var answers = issue["comments"]!.AsArray().Count(comment =>
            Login(comment!) == author && !comment!["body"]!.GetValue<string>().StartsWith(IRequests.FactoryMark));
        return new QueuedIssue(issue["number"]!.GetValue<int>(), issue["title"]!.GetValue<string>(), answers);
    }

    public static IssueOrigin ReadOrigin(JsonNode issue) =>
        new(Login(issue) ?? "unknown", issue["createdAt"]!.GetValue<DateTime>().ToUniversalTime());

    public void Dispose() => _stop.Cancel();

    static string? Login(JsonNode node) => (string?)node["author"]?["login"];

    async Task<JsonNode> Json(params string[] arguments)
    {
        var result = await shell.Run("gh", arguments);
        return result.Succeeded ? JsonNode.Parse(result.Output)! : throw new InvalidOperationException(result.Error);
    }
}
