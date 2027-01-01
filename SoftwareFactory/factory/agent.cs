#!/usr/bin/env dotnet
// Starts one agent on a model of another company, in its own process. The file of the agent stays the same.
// Usage: dotnet run factory/agent.cs -- <job> <agent>
#:include job/*.cs
#:property PublishAot=false
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;

const int MaxMinutes = 60;

if (args is not [var id, var agent])
{
    Console.WriteLine("Usage: dotnet run factory/agent.cs -- <job> <agent>");
    return 2;
}

try
{
    var job = Job.Load(id);
    var model = Models.For(job, agent);
    var provider = Models.ProviderOf(model) ?? throw new Refused($"{model} is a Claude model. Spawn {agent} yourself");
    var result = Start(job, model, provider);
    job.Write($"{(job.Round > 0 ? $"round-{job.Round}/" : "")}run-{agent}.json", result.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine($"{agent} on {model}: {result["result"]}");
    return result["is_error"]?.GetValue<bool>() == true ? 1 : 0;
}
catch (Refused refused)
{
    Console.Error.WriteLine($"REFUSED: {refused.Message}");
    return 1;
}

JsonNode Start(Job job, string model, Provider provider)
{
    var start = new ProcessStartInfo("claude",
        ["-p", Facts(job), "--agent", agent, "--model", model, "--permission-mode", "acceptEdits", "--output-format", "stream-json", "--verbose"])
    {
        RedirectStandardInput = true,
        RedirectStandardOutput = true,
        StandardOutputEncoding = System.Text.Encoding.UTF8,
    };
    UseProvider(start, model, provider);

    var started = DateTime.UtcNow;
    using var process = Process.Start(start)!;
    process.StandardInput.Close();
    using var limit = new Timer(_ => process.Kill(entireProcessTree: true), null, TimeSpan.FromMinutes(MaxMinutes), Timeout.InfiniteTimeSpan);

    JsonNode? answer = null;
    while (process.StandardOutput.ReadLine() is { } line)
    {
        if (ResultIn(line) is not { } result)
            continue;
        answer = result;
        // An answer without a report: the agent waits for a program in the background, and goes on after it.
        if (File.GetLastWriteTimeUtc(Path.Combine(job.Folder, ReportOf(job))) >= started)
            break;
    }
    // Claude Code stays open as long as a program of the agent runs, for example the app that it tried.
    if (!process.HasExited)
        process.Kill(entireProcessTree: true);
    return answer ?? throw new Refused($"{agent} on {model} gave no answer. The limit is {MaxMinutes} minutes");
}

static JsonNode? ResultIn(string line) =>
    line.StartsWith('{') && JsonNode.Parse(line) is { } message && (string?)message["type"] == "result" ? message : null;

string ReportOf(Job job) => agent switch
{
    "intake" => "intake.md",
    "spec-writer" => "spec.md",
    "builder" => "build.md",
    "approver" => "decision.md",
    _ => $"round-{job.Round}/{agent.Replace("reviewer-", "review-")}.md",
};

static void UseProvider(ProcessStartInfo start, string model, Provider provider)
{
    // Settings of the Claude session that called us must not reach the other company.
    foreach (var name in start.Environment.Keys.Where(name => name.StartsWith("CLAUDE") || name.StartsWith("ANTHROPIC")).ToList())
        start.Environment.Remove(name);

    start.Environment["ANTHROPIC_BASE_URL"] = provider.Url;
    start.Environment["ANTHROPIC_AUTH_TOKEN"] = KeyOf(provider);
    foreach (var size in new[] { "OPUS", "SONNET", "HAIKU" })
        start.Environment[$"ANTHROPIC_DEFAULT_{size}_MODEL"] = model;
}

static string KeyOf(Provider provider) =>
    Environment.GetEnvironmentVariable(provider.Key)
    ?? Environment.GetEnvironmentVariable(provider.Key, EnvironmentVariableTarget.User) // set after this terminal was opened
    ?? throw new Refused($"the environment variable {provider.Key} is not set");

static string Facts(Job job) => $"""
    Job folder: {Path.GetFullPath(job.Folder)}
    Worktree: {Path.GetFullPath(job.Worktree)}
    Issue number: {job.Issue}
    Round: {job.Round}
    """;
