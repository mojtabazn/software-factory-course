static class Git
{
    public static string In(Job job, params string[] arguments) => Shell.Run("git", ["-C", job.Worktree, .. arguments]);

    public static string TryIn(Job job, params string[] arguments) => Shell.Try("git", ["-C", job.Worktree, .. arguments]).Output;

    public static string Head(Job job) => In(job, "rev-parse", "HEAD");

    public static void CreateWorktree(Job job)
    {
        Shell.Run("git", ["fetch", "origin"]);
        Shell.Run("git", ["worktree", "add", "-b", job.Branch, job.Worktree, Settings.RemoteBase]);
    }

    /// <summary>Merges the base branch into the job branch. False means a conflict.</summary>
    public static bool SyncWithBase(Job job)
    {
        In(job, "fetch", "origin");
        if (Shell.Try("git", ["-C", job.Worktree, "merge", "--no-edit", Settings.RemoteBase]).ExitCode == 0)
            return true;
        Shell.Try("git", ["-C", job.Worktree, "merge", "--abort"]);
        return false;
    }

    /// <summary>Cleaning is best effort: a locked file must not stop a finished job.</summary>
    public static void RemoveWorktree(Job job)
    {
        Shell.Try("git", ["worktree", "remove", "--force", job.Worktree]);
        Shell.Try("git", ["worktree", "prune"]);
        Shell.Try("git", ["branch", "-D", job.Branch]);
        Shell.Try("git", ["push", "origin", "--delete", job.Branch]);
    }
}
