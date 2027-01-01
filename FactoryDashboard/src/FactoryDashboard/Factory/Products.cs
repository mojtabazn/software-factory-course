using System.Text.Json;
using Microsoft.Extensions.Options;

namespace FactoryDashboard.Factory;

/// <summary>The products on this computer. The list is a small file in the profile of the user.</summary>
public sealed class Products : IDisposable
{
    sealed record Saved(string[] Folders, string? Last);

    readonly FactoryOptions _options;
    readonly ILoggerFactory _logs;
    readonly Lock _lock = new();
    List<Product> _all;
    string? _last;

    public Products(IOptions<FactoryOptions> options, IHostEnvironment host, ILoggerFactory logs)
        : this(options.Value, host.ContentRootPath, logs)
    {
    }

    /// <param name="root">The folder where relative paths of the settings start.</param>
    public Products(FactoryOptions options, string root, ILoggerFactory logs)
    {
        (_options, _logs) = (options, logs);
        var saved = File.Exists(_options.ListFile)
            ? JsonSerializer.Deserialize<Saved>(File.ReadAllText(_options.ListFile))!
            : new Saved([.. options.Folders.Select(folder => Path.GetFullPath(folder, root))], null);
        _all = [.. saved.Folders.Where(Product.HasFactory).Select(Open)];
        _last = saved.Last;
    }

    public IReadOnlyList<Product> All => _all;

    /// <summary>The product that was open the last time.</summary>
    public Product? Last => Find(_last) ?? _all.FirstOrDefault();

    public Product? Find(string? key) =>
        _all.FirstOrDefault(product => string.Equals(product.Key, key, StringComparison.OrdinalIgnoreCase));

    public void Remember(Product product)
    {
        if (_last != product.Key)
            Save(_all, product.Key);
    }

    /// <summary>Returns the problem, or null.</summary>
    public string? Add(string path)
    {
        var folder = Path.TrimEndingDirectorySeparator(path.Trim().Trim('"'));
        if (!Path.IsPathFullyQualified(folder) || !Directory.Exists(folder))
            return "This folder does not exist. Give the full path.";
        if (!Product.HasFactory(folder))
            return "This folder has no factory yet. Install it first, as in step 12 of the course.";
        if (Find(Path.GetFileName(folder)) is { } other)
            return $"\"{other.Name}\" is in the list already.";

        var product = Open(folder);
        Save([.. _all, product], product.Key);
        return null;
    }

    /// <summary>Takes a product off the list. Its folder stays as it is.</summary>
    public void Remove(Product product)
    {
        Save([.. _all.Where(other => other != product)], _last);
        product.Dispose();
    }

    Product Open(string folder) => new(folder, _options.PermissionMode, _logs);

    void Save(List<Product> all, string? last)
    {
        lock (_lock)
        {
            (_all, _last) = (all, last);
            Directory.CreateDirectory(Path.GetDirectoryName(_options.ListFile)!);
            File.WriteAllText(_options.ListFile, JsonSerializer.Serialize(new Saved([.. all.Select(product => product.Folder)], last)));
        }
    }

    public void Dispose() => _all.ForEach(product => product.Dispose());
}
