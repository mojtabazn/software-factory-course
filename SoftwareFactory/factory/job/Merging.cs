static class Merging
{
    static readonly TimeSpan CiTimeout = TimeSpan.FromMinutes(20);
    static readonly TimeSpan CiPause = TimeSpan.FromSeconds(15);

    /// <summary>Returns null when the pull request is merged, or the problem for the human.</summary>
    public static string? TryMerge(Job job)
    {
        if (!Git.SyncWithBase(job))
            return $"The branch conflicts with {Settings.BaseBranch}.";

        var report = $"{job.Folder}/round-{job.Round}/merge-checks.md";
        if (Shell.Try("dotnet", ["run", "factory/gate.cs", "--", job.Worktree, report]).ExitCode != 0)
            return $"The gate fails after the sync with {Settings.BaseBranch}. See round-{job.Round}/merge-checks.md.";

        Git.In(job, "push", "origin", job.Branch);
        GitHub.MarkReady(job.Pr!.Value);
        return WaitForCi(job.Pr.Value) ?? GitHub.TryMerge(job.Pr.Value);
    }

    static string? WaitForCi(int pr)
    {
        var deadline = DateTime.UtcNow + CiTimeout;
        while (DateTime.UtcNow < deadline)
        {
            var results = GitHub.CheckResults(pr);
            if (results.Any(result => result is "fail" or "cancel"))
                return "CI is red on GitHub. Open the pull request to see the log.";
            if (results.Count > 0 && results.All(result => result is "pass" or "skipping"))
                return null;
            Thread.Sleep(CiPause);
        }
        return $"CI gave no result in {CiTimeout.TotalMinutes} minutes.";
    }
}
