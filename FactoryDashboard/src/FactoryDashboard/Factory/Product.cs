using System.Collections.Concurrent;

namespace FactoryDashboard.Factory;

/// <summary>One product with the factory in its folder, and everything the dashboard needs to work with it.</summary>
public sealed class Product : IDisposable
{
    readonly JobWatcher _watcher;

    public Product(string folder, string permissionMode, ILoggerFactory logs)
    {
        Folder = folder;
        Key = Path.GetFileName(folder);
        Name = TitleOf(folder) ?? Key;

        var shell = new Shell(folder);
        Jobs = new JobStore(folder);
        Issues = new GitHubIssues(shell, logs.CreateLogger<GitHubIssues>());
        Actions = new FactoryActions(this, shell, permissionMode);
        Models = new AgentModels(folder, shell);
        _watcher = new JobWatcher(folder);
        _watcher.Changed += Issues.FilesChanged;
        _watcher.Changed += Signal;
        Issues.Changed += Signal;
    }

    /// <summary>The name in the address of the page.</summary>
    public string Key { get; }
    public string Name { get; }
    public string Folder { get; }
    public JobStore Jobs { get; }
    public IRequests Issues { get; }
    public FactoryActions Actions { get; }
    public AgentModels Models { get; }

    /// <summary>The ids of the jobs that the dashboard merges now, for every open page.</summary>
    public ConcurrentDictionary<string, bool> Merging { get; } = new();

    /// <summary>A job or the queue changed. This is what makes the dashboard live.</summary>
    public event Action? Changed;

    public static bool HasFactory(string folder) => File.Exists(Path.Combine(folder, "factory", "job.cs"));

    /// <summary>For the Refresh button. Every open page gets the new state.</summary>
    public async Task Refresh()
    {
        await Issues.Refresh();
        Signal();
    }

    void Signal() => Changed?.Invoke();

    /// <summary>The first heading of CLAUDE.md is the name of the product.</summary>
    static string? TitleOf(string folder)
    {
        var rules = Path.Combine(folder, "CLAUDE.md");
        return File.Exists(rules)
            ? File.ReadLines(rules).FirstOrDefault(line => line.StartsWith("# "))?[2..].Trim()
            : null;
    }

    public void Dispose()
    {
        _watcher.Dispose();
        Issues.Dispose();
    }
}
