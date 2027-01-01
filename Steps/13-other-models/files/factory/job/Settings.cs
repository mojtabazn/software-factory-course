using System.Text.Json.Nodes;

static class Settings
{
    static readonly JsonNode Config = JsonNode.Parse(File.ReadAllText("factory/config.json"))!;

    public static string BaseBranch => Text(Config["base_branch"]);
    public static string RemoteBase => $"origin/{BaseBranch}";
    public static int Concurrency => Config["concurrency"]!.GetValue<int>();
    public static int MaxRounds => Config["max_rounds"]!.GetValue<int>();
    public static string QueueLabel => Text(Config["labels"]!["queue"]);
    public static string NeedsInfoLabel => Text(Config["labels"]!["needs_info"]);
    public static string NeedsHumanLabel => Text(Config["labels"]!["needs_human"]);

    /// <summary>Null for a model that config.json does not know.</summary>
    public static string? ProviderNameOf(string model) => (string?)Config["models"]?[model];

    public static Provider Provider(string name) => Config["providers"]?[name] is { } provider
        ? new Provider(Text(provider["url"]), Text(provider["key"]))
        : throw new Refused($"config.json has no provider '{name}'");

    static string Text(JsonNode? node) => node!.GetValue<string>();
}
