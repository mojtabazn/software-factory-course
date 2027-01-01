using System.Text.Json;
using System.Text.Json.Nodes;

namespace FactoryDashboard.Factory;

public sealed record Agent(string Name, string DefaultModel)
{
    public string Task => Name switch
    {
        "builder" => "writes the code",
        "intake" => "accepts the request, or asks a question",
        "spec-writer" => "writes the plan for the builder",
        "reviewer-code" => "checks the code",
        "reviewer-ux" => "tries the page, looks at pictures",
        "reviewer-ui" => "checks the look, looks at pictures",
        "reviewer-security" => "looks for ways to misuse it",
        "approver" => "decides if it is ready for you",
        _ => "",
    };
}

/// <summary>Which model each agent uses for one request. We only read: job.cs saves a choice and knows the rules.</summary>
public sealed class AgentModels(string folder, Shell shell)
{
    static readonly string[] Line = ["builder", "intake", "spec-writer", "reviewer-code", "reviewer-ux", "reviewer-ui", "reviewer-security", "approver"];

    readonly string _agents = Path.Combine(folder, ".opencode", "agents");
    readonly string _choices = Path.Combine(folder, "factory", "choices");
    readonly string _config = Path.Combine(folder, "factory", "config.json");

    /// <summary>The models that config.json knows. None means a factory that is older than the choice.</summary>
    public IReadOnlyList<string> Known => Config?["models"] is JsonObject models ? [.. models.Select(model => model.Key)] : [];

    /// <summary>The builder first, because its model matters most. Then the order of the line. An agent that we do not know comes last.</summary>
    public IReadOnlyList<Agent> Agents => Directory.Exists(_agents)
        ? [.. Directory.EnumerateFiles(_agents, "*.md")
            .Select(file => Path.GetFileNameWithoutExtension(file))
            .OrderBy(name => Array.IndexOf(Line, name) is var place and >= 0 ? place : Line.Length).ThenBy(name => name)
            .Select(name => new Agent(name, FromTables(name) ?? FromFile(name)))]
        : [];

    public IReadOnlyDictionary<string, string> ChoicesFor(int issue)
    {
        var file = Path.Combine(_choices, $"{issue:000}.json");
        return File.Exists(file) ? JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(file))! : [];
    }

    /// <summary>An empty model means: back to the default. Returns the problem, or null.</summary>
    public Task<string?> Choose(int issue, IReadOnlyDictionary<string, string> changes) =>
        shell.Try("dotnet", ["run", "factory/job.cs", "--", "models", $"{issue}", .. changes.Select(change => $"{change.Key}={change.Value}")]);

    JsonNode? Config => File.Exists(_config) ? JsonNode.Parse(File.ReadAllText(_config)) : null;

    /// <summary>The model of a reviewer can depend on the risk, so there can be more than one.</summary>
    string? FromTables(string agent)
    {
        if (!agent.StartsWith("reviewer-") || Config is not { } config)
            return null;
        var name = agent["reviewer-".Length..];
        var models = new[] { "risk", "surface" }
            .SelectMany(table => config[table] as JsonObject ?? [])
            .Select(row => (string?)row.Value?[name])
            .OfType<string>()
            .Distinct();
        return string.Join(" or ", models) is { Length: > 0 } text ? text : null;
    }

    string FromFile(string agent) =>
        File.ReadLines(Path.Combine(_agents, $"{agent}.md")).FirstOrDefault(line => line.StartsWith("model:"))?["model:".Length..].Trim() ?? "default";
}
