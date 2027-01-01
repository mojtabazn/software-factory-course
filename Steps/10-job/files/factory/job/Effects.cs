using System.Text.RegularExpressions;

/// <summary>What happens on disk and on GitHub when a job moves.</summary>
static class Effects
{
    public static void Apply(Job job, string next)
    {
        switch (job.Stage, next)
        {
            case ("intake", "spec"): Accept(job); break;
            case ("intake", "needs-info"): AskAuthor(job); break;
            case ("intake", "rejected"): GitHub.CommentOnIssue(job.Issue, $"{GitHub.FactoryMark} not accepted\n\n{job.Read("intake.md")}"); break;
            case ("needs-info", "intake"): ReadAnswer(job); break;
            case (_, "build"): job.StartRound(); break;
            case (_, "needs-human"): AskHuman(job); break;
        }
    }

    static void Accept(Job job)
    {
        var intake = job.Read("intake.md");
        job.Risk = Value(intake, "RISK");
        job.Surfaces = [.. Value(intake, "SURFACE").Split(',', StringSplitOptions.TrimEntries).Where(surface => surface != "none")];
        job.Reviewers = Router.ReviewersFor(job);
        GitHub.CommentOnIssue(job.Issue, $"{GitHub.FactoryMark} accepted\n\n{intake}");
        Git.CreateWorktree(job);
    }

    static void AskAuthor(Job job)
    {
        GitHub.CommentOnIssue(job.Issue, $"{GitHub.FactoryMark} one question first\n\n{job.Read("intake.md")}");
        GitHub.AddLabel(job.Issue, Settings.NeedsInfoLabel);
    }

    static void ReadAnswer(Job job)
    {
        var issue = GitHub.Issue(job.Issue);
        if (issue.AuthorComments.Length <= job.CommentsRead)
            throw new Refused("the author has not answered yet");
        job.Write("answer.md", Quote.Answer(issue.AuthorComments));
        job.CommentsRead = issue.AuthorComments.Length;
        GitHub.RemoveLabel(job.Issue, Settings.NeedsInfoLabel);
    }

    static void AskHuman(Job job)
    {
        var reason = job.Stage switch
        {
            "build" => job.Read("build.md"),
            "gate" => $"The gate still fails after round {job.Round}. See round-{job.Round}/checks.md.",
            "review" => $"The reviewers still want changes after round {job.Round}. See the reviews in round-{job.Round}/.",
            _ => job.Read("decision.md"),
        };
        var comment = $"{GitHub.FactoryMark} needs a human\n\n{reason}";
        if (job.Pr is null)
            GitHub.CommentOnIssue(job.Issue, comment);
        else
            GitHub.CommentOnPullRequest(job.Pr.Value, comment);
        if (job.Stage == "approve")
            GitHub.MarkReady(job.Pr!.Value); // the work is done, only your decision is missing
        GitHub.AddLabel(job.Issue, Settings.NeedsHumanLabel);
    }

    static string Value(string text, string key)
    {
        var match = Regex.Match(text, $@"^{key}:\s*(.+?)\s*$", RegexOptions.Multiline);
        return match.Success ? match.Groups[1].Value : throw new Refused($"intake.md has no line '{key}: ...'");
    }
}
