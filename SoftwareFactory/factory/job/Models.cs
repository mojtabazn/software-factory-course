using System.Text.Json;

/// <summary>
/// Which model does the work of an agent. The first that says something wins: your choice for this request,
/// the table of reviewers in config.json, the line "model:" in the file of the agent.
/// </summary>
static class Models
{
    const string AgentFolder = ".opencode/agents";
    const string ChoiceFolder = "factory/choices";
    const string Reviewer = "reviewer-";
    static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    public static string For(Job job, string agent) =>
        Known(ChoicesFor(job.Issue).GetValueOrDefault(agent) ?? FromTable(job, agent) ?? FromFile(agent));

    /// <summary>The model of the user's OpenCode configuration: the orchestrator starts the agent itself.</summary>
    public const string Default = "default";

    public static Dictionary<string, string> ChoicesFor(int issue) => File.Exists(FileOf(issue))
        ? JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(FileOf(issue)))!
        : [];

    /// <summary>A choice looks like builder=deepseek/deepseek-chat (provider/model). Nothing after the sign means: back to the default.</summary>
    public static void Choose(int issue, string[] changes)
    {
        var choices = ChoicesFor(issue);
        foreach (var change in changes)
        {
            if (change.Split('=') is not [var agent, var model])
                throw new Refused($"'{change}' is not <agent>=<model>");
            _ = FileOfAgent(agent);
            if (model == "")
                choices.Remove(agent);
            else
                choices[agent] = Known(model);
        }
        Directory.CreateDirectory(ChoiceFolder);
        File.WriteAllText(FileOf(issue), JsonSerializer.Serialize(choices, Json));
    }

    static string? FromTable(Job job, string agent) =>
        agent.StartsWith(Reviewer) ? job.Reviewers.GetValueOrDefault(agent[Reviewer.Length..]) : null;

    static string FromFile(string agent) =>
        File.ReadLines(FileOfAgent(agent)).FirstOrDefault(line => line.StartsWith("model:"))?["model:".Length..].Trim()
        ?? Default;

    static string Known(string model) =>
        model == Default || model.Contains('/') ? model : throw new Refused($"'{model}' is not 'default' or <provider>/<model>");

    static string FileOf(int issue) => $"{ChoiceFolder}/{issue:000}.json";

    static string FileOfAgent(string agent) =>
        File.Exists($"{AgentFolder}/{agent}.md") ? $"{AgentFolder}/{agent}.md" : throw new Refused($"there is no agent '{agent}'");
}
