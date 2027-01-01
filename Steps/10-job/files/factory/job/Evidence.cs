/// <summary>What must be true before a move. Files and Git decide, not the words of an agent.</summary>
static class Evidence
{
    public static void Require(Job job, string next)
    {
        switch (job.Stage, next)
        {
            case ("intake", "spec"): FirstLine(job, "intake.md", "DECISION: ACCEPT"); break;
            case ("intake", "needs-info"): FirstLine(job, "intake.md", "DECISION: NEEDS-INFO"); break;
            case ("intake", "rejected"): FirstLine(job, "intake.md", "DECISION: REJECT"); break;
            case ("spec", "build"): True(job.Read("spec.md").Contains("## Acceptance criteria"), "spec.md has no acceptance criteria"); break;
            case ("build", "gate"): BuildIsReady(job); break;
            case ("build", "needs-human"): FirstLine(job, "build.md", "STATUS: BLOCKED"); break;
            case ("gate", _): GateSays(job, next == "review" ? "PASS" : "FAIL"); RoundsLeft(job, next); break;
            case ("review", _): ReviewsSay(job, next == "approve"); RoundsLeft(job, next); break;
            case ("approve", "merging"): FirstLine(job, "decision.md", "APPROVE"); GateSays(job, "PASS"); break;
            case ("approve", "needs-human"): FirstLine(job, "decision.md", "ESCALATE"); break;
        }
    }

    static void BuildIsReady(Job job)
    {
        FirstLine(job, "build.md", "STATUS: READY");
        True(Git.In(job, "status", "--porcelain") == "", "the worktree has uncommitted files");
        True(Git.In(job, "rev-list", "--count", $"{Settings.RemoteBase}..HEAD") != "0", "the branch has no commits");
        Git.In(job, "fetch", "origin");
        True(Git.Head(job) == Git.TryIn(job, "rev-parse", $"origin/{job.Branch}"), "the branch is not pushed");
        job.Pr = GitHub.OpenPullRequest(job.Branch) ?? throw new Refused("the branch has no open pull request");
    }

    static void GateSays(Job job, string verdict)
    {
        var report = $"round-{job.Round}/checks.md";
        FirstLine(job, report, $"GATE: {verdict}");
        True(job.Read(report).Contains($"COMMIT: {Git.Head(job)}"), $"{report} belongs to another commit, run the gate again");
    }

    static void ReviewsSay(Job job, bool allPass)
    {
        var verdicts = job.Reviewers.Keys.Select(name => job.FirstLine($"round-{job.Round}/review-{name}.md")).ToList();
        True(verdicts.All(line => line is "VERDICT: PASS" or "VERDICT: CHANGES"), "a review is missing, or its first line is not a verdict");
        True(verdicts.All(line => line == "VERDICT: PASS") == allPass, allPass ? "a reviewer wants changes" : "every reviewer said PASS");
    }

    static void RoundsLeft(Job job, string next)
    {
        if (next == "build")
            True(job.Round < job.RoundLimit, $"round {job.Round} was the last one, go to needs-human");
        if (next == "needs-human")
            True(job.Round >= job.RoundLimit, $"only round {job.Round} of {job.RoundLimit}, go to build");
    }

    static void FirstLine(Job job, string file, string expected)
    {
        var actual = job.FirstLine(file);
        True(actual == expected, $"{file} starts with '{actual}', not with '{expected}'");
    }

    static void True(bool condition, string message)
    {
        if (!condition)
            throw new Refused(message);
    }
}
