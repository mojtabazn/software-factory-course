using System.Diagnostics;
using System.Text;

namespace FactoryDashboard.Factory;

public sealed record ShellResult(bool Succeeded, string Output, string Error);

/// <summary>Runs programs in the folder of the product. Arguments never pass through a shell.</summary>
public sealed class Shell(string folder)
{
    public async Task<ShellResult> Run(string program, params string[] arguments)
    {
        var start = StartInfo(program, arguments);
        start.RedirectStandardOutput = true;
        start.RedirectStandardError = true;
        start.StandardOutputEncoding = Encoding.UTF8;
        start.StandardErrorEncoding = Encoding.UTF8;
        start.CreateNoWindow = true;

        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        return new ShellResult(process.ExitCode == 0, await output, await error);
    }

    /// <summary>Returns the problem, or null.</summary>
    public async Task<string?> Try(string program, params string[] arguments)
    {
        var result = await Run(program, arguments);
        return result.Succeeded ? null : $"{result.Error}{result.Output}".Trim().WithoutFolder(folder);
    }

    public void Open(string program, params string[] arguments)
    {
        using var process = Process.Start(StartInfo(program, arguments));
    }

    ProcessStartInfo StartInfo(string program, string[] arguments)
    {
        var start = new ProcessStartInfo(program, arguments) { WorkingDirectory = folder };
        // The settings of this website must not reach the apps that the agents start.
        foreach (var name in start.Environment.Keys.Where(name => name.StartsWith("ASPNETCORE_") || name.StartsWith("DOTNET_LAUNCH")).ToList())
            start.Environment.Remove(name);
        return start;
    }
}
