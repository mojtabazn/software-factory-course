#!/usr/bin/env dotnet
// Starts one agent on a chosen provider/model, in its own OpenCode process. The file of the agent stays the same.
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
    if (model == Models.Default)
        throw new Refused($"{agent} uses the default model. Spawn {agent} yourself");
    var result = Start(job, model);
    job.Write($"{(job.Round > 0 ? $"round-{job.Round}/" : "")}run-{agent}.json", result.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine($"{agent} on {model}: {(result["is_error"]?.GetValue<bool>() == true ? "error" : "done")}");
    return result["is_error"]?.GetValue<bool>() == true ? 1 : 0;
}
catch (Refused refused)
{
    Console.Error.WriteLine($"REFUSED: {refused.Message}");
    return 1;
}

JsonNode Start(Job job, string model)
{
    var start = new ProcessStartInfo("opencode",
        ["run", "--agent", agent, "--model", model, Facts(job)])
    {
        RedirectStandardInput = true,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        StandardOutputEncoding = System.Text.Encoding.UTF8,
    };

    var started = DateTime.UtcNow;
    using var process = Process.Start(start)!;
    process.StandardInput.Close();
    using var limit = new Timer(_ => process.Kill(entireProcessTree: true), null, TimeSpan.FromMinutes(MaxMinutes), Timeout.InfiniteTimeSpan);

    var output = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    var report = Path.Combine(job.Folder, ReportOf(job));
    var wrote = File.Exists(report) && File.GetLastWriteTimeUtc(report) >= started;
    return new JsonObject
    {
        ["model"] = model,
        ["exit_code"] = process.ExitCode,
        ["is_error"] = process.ExitCode != 0 || !wrote,
        ["result"] = output.Trim(),
    };
}

string ReportOf(Job job) => agent switch
{
    "intake" => "intake.md",
    "spec-writer" => "spec.md",
    "builder" => "build.md",
    "approver" => "decision.md",
    _ => $"round-{job.Round}/{agent.Replace("reviewer-", "review-")}.md",
};

static string Facts(Job job) => $"""
    Job folder: {Path.GetFullPath(job.Folder)}
    Worktree: {Path.GetFullPath(job.Worktree)}
    Issue number: {job.Issue}
    Round: {job.Round}
    """;
