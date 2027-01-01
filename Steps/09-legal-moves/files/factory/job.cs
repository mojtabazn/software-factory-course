#!/usr/bin/env dotnet
// First version: only the map of legal moves.
// Usage: dotnet run factory/job.cs -- <stage now> <next stage>
var legal = new Dictionary<string, string[]>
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

var (now, next) = (args[0], args[1]);
if (!legal.TryGetValue(now, out var moves) || !moves.Contains(next))
{
    Console.WriteLine($"REFUSED: {now} -> {next} is not a legal move");
    return 1;
}
Console.WriteLine($"OK: {now} -> {next}");
return 0;
