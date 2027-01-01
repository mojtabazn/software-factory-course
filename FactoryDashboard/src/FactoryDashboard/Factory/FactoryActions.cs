namespace FactoryDashboard.Factory;

/// <summary>
/// What the buttons on a job do. A job only changes through job.cs,
/// so the rules of the factory stay in one place. Each method returns the problem, or null.
/// </summary>
public sealed class FactoryActions(Product product, Shell shell, string permissionMode)
{
    public Task<string?> Feedback(Job job, string text) =>
        shell.Try("dotnet", "run", "factory/job.cs", "--", "feedback", job.Id, text);

    public Task<string?> Reject(Job job, string reason) =>
        shell.Try("dotnet", "run", "factory/job.cs", "--", "reject", job.Id, reason);

    /// <summary>job.cs syncs with main, runs the gate again, waits for CI and merges. This takes minutes.</summary>
    public Task<string?> Merge(Job job) => shell.Try("dotnet", "run", "factory/job.cs", "--", "merge", job.Id);

    /// <summary>Brings the merged code to this computer.</summary>
    public Task<string?> Pull() => shell.Try("git", "pull", "--ff-only");

    /// <summary>Opens a real Claude Code window, so you see it work and can answer its questions.
    /// The terminal comes from FACTORY_TERMINAL (default xterm) and must accept -e &lt;command&gt;.</summary>
    public string? Run(int issue)
    {
        var terminal = Environment.GetEnvironmentVariable("FACTORY_TERMINAL") is { Length: > 0 } chosen
            ? chosen
            : "xterm";
        try
        {
            // Shell.Open runs in the product folder, so the terminal starts there.
            shell.Open(terminal, "-T", $"Factory: {product.Name}", "-e",
                "claude", "--permission-mode", permissionMode,
                $"/factory run only issue #{issue}, and stop when its job is finished or waits for a human. Leave the other issues in the queue.");
            return null;
        }
        catch (Exception problem) when (problem is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            return $"Cannot open terminal '{terminal}': {problem.Message}";
        }
    }
}
