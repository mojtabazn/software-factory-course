namespace FactoryDashboard.Factory;

/// <summary>AnswerCount is the number of comments that the author wrote, without those of the factory.</summary>
public sealed record QueuedIssue(int Number, string Title, int AnswerCount);

/// <summary>Who wrote a request, and when (UTC).</summary>
public sealed record IssueOrigin(string Author, DateTime Created);

/// <summary>Where the requests of a product wait. Methods that change something return the problem, or null.</summary>
public interface IRequests : IDisposable
{
    const string FactoryMark = "### Factory:";

    event Action? Changed;
    IReadOnlyList<QueuedIssue> Queued { get; }
    IReadOnlyDictionary<int, IssueOrigin> Origins { get; }
    /// <summary>Null when there is no website to link to.</summary>
    string? RepositoryUrl { get; }
    string? Problem { get; }

    /// <summary>The first page that shows the product calls this.</summary>
    void Start();
    /// <summary>A file of the factory changed.</summary>
    void FilesChanged();
    /// <summary>Reads everything again, right now.</summary>
    Task Refresh();
    Task<string?> Create(Request request);
    Task<string?> Answer(Job job, string text);
    /// <summary>The human accepts a job that the factory did not dare to merge.</summary>
    Task<string?> Accept(Job job);
}
