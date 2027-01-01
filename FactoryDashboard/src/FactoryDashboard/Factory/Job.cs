namespace FactoryDashboard.Factory;

public enum Column { InProgress, NeedsYou, Done }

/// <summary>The content of job.json. Only job.cs of the factory writes it, we only read.</summary>
public sealed record Job
{
    public required string Id { get; init; }
    public required int Issue { get; init; }
    public required string Title { get; init; }
    public int? Pr { get; init; }
    public required string Stage { get; init; }
    public int Round { get; init; }
    public int RoundLimit { get; init; }
    public string Risk { get; init; } = "";
    public Dictionary<string, string> Reviewers { get; init; } = [];
    public DateTime Started { get; init; }
    public DateTime? Ended { get; init; }
    public int CommentsRead { get; init; }

    public Column Column => Stage switch
    {
        "merged" or "rejected" => Column.Done,
        "needs-info" or "needs-human" => Column.NeedsYou,
        _ => Column.InProgress,
    };

    public TimeSpan Duration(DateTime now) => (Ended ?? now) - Started;
}
