namespace FactoryDashboard.Factory;

/// <summary>One stop on the production line. Kind is the colour: agent, script or github.</summary>
public sealed record Station(string Stage, string Kind, string Activity)
{
    public static readonly IReadOnlyList<Station> Line =
    [
        new("intake", "agent", "intake decides if we build this"),
        new("spec", "agent", "spec-writer turns the wish into criteria"),
        new("build", "agent", "builder writes code and tests"),
        new("gate", "script", "The gate runs the real checks"),
        new("review", "agent", "Reviewers read the change and use the page"),
        new("approve", "agent", "approver reads everything and decides"),
        new("merging", "github", "Last checks, then merge"),
    ];

    public static int IndexOf(string stage) =>
        stage == "merged" ? Line.Count : Line.ToList().FindIndex(station => station.Stage == stage);
}
