using FactoryDashboard.Factory;

namespace FactoryDashboard.Tests;

public sealed class AgentModelsTests : IDisposable
{
    readonly string _folder = Directory.CreateTempSubdirectory().FullName;
    readonly AgentModels _models;

    public AgentModelsTests()
    {
        _models = new AgentModels(_folder, new Shell(_folder));
        Write(".opencode/agents/reviewer-code.md", "---\nname: reviewer-code\ndescription: x\n---\n");
        Write(".opencode/agents/builder.md", "---\nname: builder\nmodel: deepseek/deepseek-chat\n---\n");
        Write(".opencode/agents/intake.md", "---\nname: intake\ndescription: x\n---\n");
    }

    [Fact]
    public void The_builder_comes_first_and_each_agent_has_the_model_of_its_file()
    {
        Assert.Equal(["builder", "intake", "reviewer-code"], _models.Agents.Select(agent => agent.Name));
        Assert.Equal("deepseek/deepseek-chat", _models.Agents[0].DefaultModel);
    }

    [Fact]
    public void The_table_of_reviewers_goes_before_the_file()
    {
        Write("factory/config.json", """{ "risk": { "low": { "code": "default" }, "medium": { "code": "default" }, "high": { "code": "default" } } }""");

        Assert.Equal("default", _models.Agents[2].DefaultModel);
    }

    [Fact]
    public void An_older_factory_knows_no_models()
    {
        Write("factory/config.json", """{ "host": "github" }""");

        Assert.Empty(_models.Known);
    }

    [Fact]
    public void Choices_belong_to_one_request()
    {
        Write("factory/choices/013.json", """{ "builder": "deepseek/deepseek-chat" }""");

        Assert.Equal("deepseek/deepseek-chat", _models.ChoicesFor(13)["builder"]);
        Assert.Empty(_models.ChoicesFor(14));
    }

    void Write(string name, string text)
    {
        var file = Path.Combine(_folder, name);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, text);
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);
}
