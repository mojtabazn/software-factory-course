#!/usr/bin/env dotnet
// The judge. Runs the checks in a folder and writes a verdict.
// Usage: dotnet run factory/gate.cs -- <folder> <report file>
using System.Diagnostics;

var (folder, report) = (args[0], args[1]);
var checks = Path.GetFullPath("factory/checks.ps1");

var start = new ProcessStartInfo("pwsh", ["-NoProfile", "-File", checks])
{
    WorkingDirectory = folder,
    RedirectStandardOutput = true,
};
using var run = Process.Start(start)!;
var log = run.StandardOutput.ReadToEnd();
run.WaitForExit();

Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(report))!);
var verdict = run.ExitCode == 0 ? "PASS" : "FAIL";
File.WriteAllText(report, $"GATE: {verdict}\n\n{log}");
Console.WriteLine($"GATE: {verdict}");
return run.ExitCode;
