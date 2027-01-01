namespace FactoryDashboard.Factory;

/// <summary>Where a product stands on this computer is nobody's business, so a full path never reaches the page.</summary>
public static class ShortPaths
{
    public static string WithoutFolder(this string text, string folder) =>
        new[] { folder, folder.Replace('\\', '/') }.Aggregate(text, (rest, path) => rest
            .Replace($"{path}\\", "", StringComparison.OrdinalIgnoreCase)
            .Replace($"{path}/", "", StringComparison.OrdinalIgnoreCase)
            .Replace(path, Path.GetFileName(folder), StringComparison.OrdinalIgnoreCase));
}
