using System.Text.RegularExpressions;

static class Commands
{
    public static void Queue()
    {
        var jobs = Job.All();
        foreach (var job in jobs.Where(job => !job.IsFinished && job.Pr is not null && GitHub.IsMerged(job.Pr.Value)))
            Finish(job, "merged");

        foreach (var job in jobs.Where(job => !job.IsFinished))
            Console.WriteLine($"{Todo(job)}  {job.Id}  {job.Stage}  round {job.Round}");

        var free = Settings.Concurrency - jobs.Count(job => job.IsRunning);
        foreach (var issue in GitHub.LabelledIssues().Where(issue => jobs.All(job => job.Issue != issue)))
            Console.WriteLine($"{(free-- > 0 ? "new   " : "hold  ")}  #{issue}");
    }

    public static void Create(int number)
    {
        var jobs = Job.All();
        Require(jobs.All(job => job.Issue != number), $"issue #{number} already has a job");
        RequireFreeSlot(jobs);

        var issue = GitHub.Issue(number);
        Require(issue.IsOpen, $"issue #{number} is closed");
        Require(issue.Labels.Contains(Settings.QueueLabel), $"issue #{number} has no label '{Settings.QueueLabel}'");

        var id = $"{number:000}-{Slug(issue.Title)}".TrimEnd('-');
        var job = new Job
        {
            Id = id,
            Issue = number,
            Title = issue.Title,
            Branch = $"factory/{id}",
            Worktree = $".worktrees/{id}",
            RoundLimit = Settings.MaxRounds,
            Started = DateTime.UtcNow,
            CommentsRead = issue.AuthorComments.Length,
        };
        job.Write("issue.md", Quote.Issue(issue, RequestFiles.Save(issue, job)));
        job.Save();
        Console.WriteLine(id);
    }

    public static void Advance(string id, string next)
    {
        var job = Job.Load(id);
        Require(next is not ("merging" or "merged"), "use the merge command");
        Require(!(job.Stage == "needs-human" && next == "build"), "use the feedback command");
        Move(job, next);
    }

    public static void Merge(string id)
    {
        RequireHuman("merges");
        var job = Job.Load(id);
        if (job.Stage == "approve")
            Move(job, "merging");
        Require(job.Stage == "merging", $"{id} is in {job.Stage}, not in approve");

        var problem = Merging.TryMerge(job);
        if (problem is null)
        {
            Finish(job, "merged");
            return;
        }
        job.Write("decision.md", $"ESCALATE\n\n## For the human\n{problem}\n");
        Move(job, "needs-human");
    }

    public static void Feedback(string id, string text)
    {
        var job = Job.Load(id);
        Require(job.Stage == "needs-human", $"{id} does not wait for you");
        job.RoundLimit = job.Round + Settings.MaxRounds;
        GitHub.RemoveLabel(job.Issue, Settings.NeedsHumanLabel);
        Move(job, "build");
        job.Write($"round-{job.Round}/feedback.md", text);
    }

    public static void Reject(string id, string reason)
    {
        var job = Job.Load(id);
        Require(job.IsWaiting, $"{id} is in {job.Stage}. Only a waiting job can be rejected");
        GitHub.CommentOnIssue(job.Issue, $"{GitHub.FactoryMark} rejected\n\n{reason}");
        if (job.Pr is not null)
            GitHub.ClosePullRequest(job.Pr.Value);
        Finish(job, "rejected");
    }

    /// <summary>Tells the orchestrator how to start an agent.</summary>
    public static void Model(string id, string agent)
    {
        var model = Models.For(Job.Load(id), agent);
        Console.WriteLine(Models.ProviderOf(model) is null
            ? $"spawn {agent} with the model {model}"
            : $"run dotnet run factory/agent.cs -- {id} {agent}");
    }

    public static void ShowModels(int issue)
    {
        foreach (var (agent, model) in Models.ChoicesFor(issue))
            Console.WriteLine($"{agent}={model}");
    }

    public static void ChooseModels(int issue, string[] changes)
    {
        RequireHuman("chooses the models");
        Models.Choose(issue, changes);
    }

    public static void Summary()
    {
        foreach (var job in Job.All())
        {
            var minutes = ((job.Ended ?? DateTime.UtcNow) - job.Started).TotalMinutes;
            Console.WriteLine($"{job.Id,-40} {job.Stage,-12} round {job.Round}  PR {job.Pr?.ToString() ?? "-",-5} {minutes:0} min");
        }
    }

    static string Todo(Job job) => job.Stage switch
    {
        "needs-info" when GitHub.Issue(job.Issue).AuthorComments.Length > job.CommentsRead => "answer",
        "needs-info" or "needs-human" or "merging" => "wait  ",
        "approve" when job.IsApproved => "wait  ",
        _ => "resume",
    };

    static void Move(Job job, string next)
    {
        LegalMoves.Require(job.Stage, next);
        Evidence.Require(job, next);
        Effects.Apply(job, next);
        job.Stage = next;
        job.Save();
        Console.WriteLine($"{job.Id}: {next}" + (job.Round > 0 ? $" (round {job.Round} of {job.RoundLimit})" : ""));
        if (next == "rejected")
            Finish(job, next);
    }

    static void Finish(Job job, string stage)
    {
        foreach (var label in new[] { Settings.QueueLabel, Settings.NeedsInfoLabel, Settings.NeedsHumanLabel })
            GitHub.RemoveLabel(job.Issue, label);
        Git.RemoveWorktree(job);
        job.Stage = stage;
        job.Ended = DateTime.UtcNow;
        job.Save();
        Console.WriteLine($"{job.Id}: {stage}");
    }

    static void RequireFreeSlot(IEnumerable<Job> jobs) =>
        Require(jobs.Count(job => job.IsRunning) < Settings.Concurrency, "no free slot, finish a running job first");

    /// <summary>Claude Code sets this variable in every command that an agent runs.</summary>
    static void RequireHuman(string does) =>
        Require(Environment.GetEnvironmentVariable("CLAUDECODE") is null, $"only a human {does}. Stop here and say what waits");

    static void Require(bool condition, string message)
    {
        if (!condition)
            throw new Refused(message);
    }

    static string Slug(string title) =>
        string.Join('-', Regex.Matches(title.ToLowerInvariant(), "[a-z0-9]+").Take(4).Select(word => word.Value));
}
