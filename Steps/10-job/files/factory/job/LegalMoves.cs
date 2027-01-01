/// <summary>The map of legal moves.</summary>
static class LegalMoves
{
    static readonly Dictionary<string, string[]> Legal = new()
    {
        ["intake"] = ["spec", "needs-info", "rejected"],
        ["needs-info"] = ["intake", "rejected"],
        ["spec"] = ["build"],
        ["build"] = ["gate", "needs-human"],
        ["gate"] = ["review", "build", "needs-human"],
        ["review"] = ["approve", "build", "needs-human"],
        ["approve"] = ["merging", "needs-human"],
        ["merging"] = ["merged", "needs-human"],
        ["needs-human"] = ["build", "rejected"],
    };

    public static void Require(string now, string next)
    {
        if (!Legal.TryGetValue(now, out var moves) || !moves.Contains(next))
            throw new Refused($"{now} -> {next} is not a legal move");
    }
}
