using FactoryDashboard.Factory;

namespace FactoryDashboard.Tests;

public sealed class AgentModelsTests : IDisposable
{
    readonly string _folder = Directory.CreateTempSubdirectory().FullName;
    readonly AgentModels _models;

    public AgentModelsTests()
    {
        _models = new AgentModels(_folder, new Shell(_folder));
        Write(".claude/agents/reviewer-code.md", "---\nname: reviewer-code\nmodel: opus\n---\n");
        Write(".claude/agents/builder.md", "---\nname: builder\nmodel: deepseek-flash\n---\n");
        Write(".claude/agents/intake.md", "---\nname: intake\nmodel: opus\n---\n");
    }

    [Fact]
    public void The_builder_comes_first_and_each_agent_has_the_model_of_its_file()
    {
        Assert.Equal(["builder", "intake", "reviewer-code"], _models.Agents.Select(agent => agent.Name));
        Assert.Equal("deepseek-flash", _models.Agents[0].DefaultModel);
    }

    [Fact]
    public void The_table_of_reviewers_goes_before_the_file()
    {
        Write("factory/config.json", """{ "risk": { "low": { "code": "haiku" }, "medium": { "code": "sonnet" }, "high": { "code": "sonnet" } } }""");

        Assert.Equal("haiku or sonnet", _models.Agents[2].DefaultModel);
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
        Write("factory/choices/013.json", """{ "builder": "deepseek-v4-pro" }""");

        Assert.Equal("deepseek-v4-pro", _models.ChoicesFor(13)["builder"]);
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
