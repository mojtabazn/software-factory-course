using System.Text.Json;
using System.Text.Json.Nodes;

namespace FactoryDashboard.Factory;

/// <summary>
/// An issue holds only text. Other files wait on a branch of their own, where job.cs finds them.
/// This uses the API of GitHub, so the folder of the product is not touched.
/// </summary>
public sealed class GitHubFiles(Shell shell)
{
    public const string Branch = "factory-files";
    const string Api = "repos/{owner}/{repo}";

    /// <summary>Returns the name of the new folder on the branch.</summary>
    public async Task<string> Save(IReadOnlyList<RequestFile> files)
    {
        await CreateBranch();
        var folder = $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}"[..24];
        foreach (var file in files)
            await Send("PUT", $"{Api}/contents/{folder}/{file.Name}", new
            {
                message = $"File of a request: {file.Name}",
                content = Convert.ToBase64String(file.Content),
                branch = Branch,
            });
        return folder;
    }

    async Task CreateBranch()
    {
        if ((await shell.Run("gh", "api", $"{Api}/git/ref/heads/{Branch}")).Succeeded)
            return;
        var tree = await Send("POST", $"{Api}/git/trees", new
        {
            tree = new[] { new { path = "README.md", mode = "100644", type = "blob", content = "Files that belong to requests. The factory reads them here.\n" } },
        });
        var commit = await Send("POST", $"{Api}/git/commits", new
        {
            message = "A place for the files of requests",
            tree = (string?)tree["sha"],
        });
        await Send("POST", $"{Api}/git/refs", new { @ref = $"refs/heads/{Branch}", sha = (string?)commit["sha"] });
    }

    /// <summary>The content goes through a file, because a command line has no room for a picture.</summary>
    async Task<JsonNode> Send(string method, string address, object content)
    {
        var body = Path.GetTempFileName();
        try
        {
            await File.WriteAllTextAsync(body, JsonSerializer.Serialize(content));
            var result = await shell.Run("gh", "api", "--method", method, address, "--input", body);
            return result.Succeeded ? JsonNode.Parse(result.Output)! : throw new InvalidOperationException(result.Error);
        }
        finally
        {
            File.Delete(body);
        }
    }
}
