using System.Text.Json.Nodes;

/// <summary>AuthorComments leaves out strangers and the comments of the factory itself.</summary>
sealed record Issue(int Number, string Title, string Text, bool IsOpen, string[] Labels, string[] AuthorComments);

static class GitHub
{
    /// <summary>Every comment of the factory starts with this text.</summary>
    public const string FactoryMark = "### Factory:";

    public static List<int> LabelledIssues() =>
        [.. Json("issue", "list", "--label", Settings.QueueLabel, "--state", "open", "--limit", "100", "--json", "number")
            .AsArray().Select(issue => issue!["number"]!.GetValue<int>()).Order()];

    public static Issue Issue(int number)
    {
        var issue = Json("issue", "view", $"{number}", "--json", "title,body,state,labels,author,comments");
        var author = Login(issue);
        return new Issue(
            number,
            issue["title"]!.GetValue<string>(),
            issue["body"]!.GetValue<string>(),
            issue["state"]!.GetValue<string>() == "OPEN",
            [.. issue["labels"]!.AsArray().Select(label => label!["name"]!.GetValue<string>())],
            [.. issue["comments"]!.AsArray()
                .Where(comment => Login(comment!) == author)
                .Select(comment => comment!["body"]!.GetValue<string>())
                .Where(text => !text.StartsWith(FactoryMark))]);
    }

    public static int? OpenPullRequest(string branch) =>
        Json("pr", "list", "--head", branch, "--state", "open", "--json", "number")
            .AsArray().SingleOrDefault()?["number"]!.GetValue<int>();

    public static bool IsMerged(int pr) =>
        Json("pr", "view", $"{pr}", "--json", "state")["state"]!.GetValue<string>() == "MERGED";

    public static List<string> CheckResults(int pr)
    {
        // gh returns an error code while checks are pending or red, so the output decides.
        var output = Shell.Try("gh", ["pr", "checks", $"{pr}", "--json", "bucket"]).Output;
        return output.StartsWith('[')
            ? [.. JsonNode.Parse(output)!.AsArray().Select(check => check!["bucket"]!.GetValue<string>())]
            : [];
    }

    public static string? TryMerge(int pr)
    {
        var result = Shell.Try("gh", ["pr", "merge", $"{pr}", "--merge"]);
        return result.ExitCode == 0 ? null : $"GitHub refused the merge: {result.Error}";
    }

    public static void MarkReady(int pr) => Shell.Run("gh", ["pr", "ready", $"{pr}"]);
    public static void ClosePullRequest(int pr) => Shell.Run("gh", ["pr", "close", $"{pr}"]);
    public static void CommentOnPullRequest(int pr, string text) => Shell.Run("gh", ["pr", "comment", $"{pr}", "--body", text]);
    public static void CommentOnIssue(int issue, string text) => Shell.Run("gh", ["issue", "comment", $"{issue}", "--body", text]);
    public static void AddLabel(int issue, string label) => Shell.Run("gh", ["issue", "edit", $"{issue}", "--add-label", label]);
    public static void RemoveLabel(int issue, string label) => Shell.Try("gh", ["issue", "edit", $"{issue}", "--remove-label", label]);

    static JsonNode Json(params string[] arguments) => JsonNode.Parse(Shell.Run("gh", arguments))!;
    static string Login(JsonNode node) => node["author"]!["login"]!.GetValue<string>();
}
