namespace FactoryDashboard.Factory;

/// <summary>One request in the list of all requests. Job is null while the request waits in the queue.</summary>
public sealed record HistoryRow(int Issue, string Title, string Status, IssueOrigin? Origin, Job? Job)
{
    public string Author => Origin?.Author ?? "";
    public DateTime? Created => Origin?.Created;
    public DateTime? Finished => Job?.Ended;
    public int Rounds => Job?.Round ?? 0;
    public int? PullRequest => Job?.Pr;
    public TimeSpan FactoryTime => Job?.Duration(DateTime.UtcNow) ?? TimeSpan.Zero;

    public bool Matches(string search, string status) =>
        (status == "" || status == Status)
        && (search.Trim() is var words
            && (Title.Contains(words, StringComparison.OrdinalIgnoreCase)
                || Author.Contains(words, StringComparison.OrdinalIgnoreCase)
                || $"#{Issue}" == words || $"{Issue}" == words));
}
