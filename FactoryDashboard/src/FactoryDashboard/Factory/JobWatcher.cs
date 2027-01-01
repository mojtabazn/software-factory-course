namespace FactoryDashboard.Factory;

/// <summary>Notices that a file of a job changed.</summary>
public sealed class JobWatcher : IDisposable
{
    static readonly TimeSpan Calm = TimeSpan.FromMilliseconds(200);
    readonly FileSystemWatcher _files;
    readonly Timer _timer;

    public event Action? Changed;

    public JobWatcher(string folder)
    {
        // Several files change at the same moment. The timer turns them into one signal.
        _timer = new Timer(_ => Changed?.Invoke());
        _files = new FileSystemWatcher(Path.Combine(folder, "factory"))
        {
            IncludeSubdirectories = true,
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.LastWrite,
        };
        _files.Changed += Signal;
        _files.Created += Signal;
        _files.Deleted += Signal;
        _files.Renamed += Signal;
        _files.EnableRaisingEvents = true;
    }

    void Signal(object sender, FileSystemEventArgs change) => _timer.Change(Calm, Timeout.InfiniteTimeSpan);

    public void Dispose()
    {
        _files.Dispose();
        _timer.Dispose();
    }
}
