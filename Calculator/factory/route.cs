#!/usr/bin/env dotnet
// The team list. Turns risk and surfaces into reviewers and models.
// Usage: dotnet run factory/route.cs -- <risk> [ui] [security]
using System.Text.Json.Nodes;

var risk = args[0];
var surfaces = args[1..];
var config = JsonNode.Parse(File.ReadAllText("factory/config.json"))!;

var teams = surfaces
    .Select(surface => config["surface"]![surface]!)
    .Prepend(config["risk"]![risk]!);

foreach (var team in teams)
    foreach (var (reviewer, model) in team.AsObject())
        Console.WriteLine($"reviewer-{reviewer}: {model}");
