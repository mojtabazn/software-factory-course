#!/usr/bin/env dotnet
// The judge. Runs the checks on a branch and writes a verdict.
// Usage: dotnet run factory/gate.cs -- <worktree> <report file>
using System.Diagnostics;
using System.IO.Enumeration;
using System.Text.Json.Nodes;

var (worktree, report) = (args[0], args[1]);
var config = JsonNode.Parse(File.ReadAllText("factory/config.json"))!;

var commit = Run("git", "rev-parse", "HEAD").Output.Trim();
var touched = ProtectedFilesTouched();
var checks = Run("pwsh", "-NoProfile", "-File", Path.GetFullPath("factory/checks.ps1"));

var passed = checks.ExitCode == 0 && touched.Length == 0;
var verdict = passed ? "PASS" : "FAIL";

Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(report))!);
File.WriteAllText(report, $"""
    GATE: {verdict}
    COMMIT: {commit}
    PROTECTED FILES CHANGED: {(touched.Length == 0 ? "none" : string.Join(", ", touched))}

    {checks.Output}
    """);
Console.WriteLine($"GATE: {verdict}");
return passed ? 0 : 1;

string[] ProtectedFilesTouched()
{
    var patterns = config["protected"]!.AsArray().Select(pattern => pattern!.GetValue<string>()).ToArray();
    var changed = Run("git", "diff", "--name-only", $"{BaseReference()}...HEAD").Output
        .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    return [.. changed.Where(file => patterns.Any(pattern => FileSystemName.MatchesSimpleExpression(pattern, file)))];
}

string BaseReference()
{
    var branch = config["base_branch"]!.GetValue<string>();
    var hasRemote = Run("git", "rev-parse", "--verify", "--quiet", $"origin/{branch}").ExitCode == 0;
    return hasRemote ? $"origin/{branch}" : branch;
}

(int ExitCode, string Output) Run(string program, params string[] arguments)
{
    var start = new ProcessStartInfo(program, arguments)
    {
        WorkingDirectory = worktree,
        RedirectStandardOutput = true,
    };
    // Build servers would keep the worktree locked after the checks end.
    start.Environment["MSBUILDDISABLENODEREUSE"] = "1";
    start.Environment["UseSharedCompilation"] = "false";

    using var process = Process.Start(start)!;
    var output = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    return (process.ExitCode, output);
}
