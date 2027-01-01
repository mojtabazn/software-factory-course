static class Router
{
    public static Dictionary<string, string> ReviewersFor(Job job) =>
        Shell.Run("dotnet", ["run", "factory/route.cs", "--", job.Risk, .. job.Surfaces])
            .Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Split(": "))
            .ToDictionary(parts => parts[0]["reviewer-".Length..], parts => parts[1]);
}
