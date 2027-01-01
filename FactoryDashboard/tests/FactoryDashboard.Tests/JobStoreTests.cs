using FactoryDashboard.Factory;

namespace FactoryDashboard.Tests;

public sealed class JobStoreTests : IDisposable
{
    readonly string _folder = Directory.CreateTempSubdirectory("dashboard").FullName;
    readonly JobStore _store;

    [Theory]
    [InlineData(@"E:\Private\Cinema\src\Movie.cs and e:/private/cinema/README.md", @"src\Movie.cs and README.md")]
    [InlineData(@"cd E:\Private\Cinema", "cd Cinema")]
    public void A_text_never_shows_where_the_product_stands(string text, string shown) =>
        Assert.Equal(shown, text.WithoutFolder(@"E:\Private\Cinema"));

    public JobStoreTests() => _store = new JobStore(_folder);

    [Theory]
    [InlineData("review", Column.InProgress)]
    [InlineData("needs-info", Column.NeedsYou)]
    [InlineData("needs-human", Column.NeedsYou)]
    [InlineData("merged", Column.Done)]
    [InlineData("rejected", Column.Done)]
    public void Puts_a_job_in_the_column_of_its_stage(string stage, Column expected)
    {
        WriteJob("001-one", stage);
        Assert.Equal(expected, Assert.Single(_store.All()).Column);
    }

    [Fact]
    public void Shows_no_jobs_before_the_first_run() => Assert.Empty(_store.All());

    [Fact]
    public void Skips_a_job_that_is_half_written()
    {
        WriteJob("001-one", "build");
        Write("002-two/job.json", "{ \"id\": \"002-");
        Assert.Equal("001-one", Assert.Single(_store.All()).Id);
    }

    [Fact]
    public void Reads_a_verdict_of_the_current_round_only()
    {
        WriteJob("001-one", "review", round: 2);
        Write("001-one/round-1/review-ux.md", "VERDICT: CHANGES\n");
        Write("001-one/round-2/review-code.md", "VERDICT: PASS\n");
        var job = Assert.Single(_store.All());
        Assert.Equal("PASS", _store.Verdict(job, "code"));
        Assert.Null(_store.Verdict(job, "ux"));
    }

    [Theory]
    [InlineData("001-one", "round-1/page.png", true)]
    [InlineData("001-one", "spec.md", false)]
    [InlineData("001-one", "../../secret.png", false)]
    [InlineData("..", "secret.png", false)]
    public void Gives_only_pictures_that_belong_to_the_job(string job, string name, bool allowed)
    {
        WriteJob("001-one", "review");
        Write("001-one/round-1/page.png", "picture");
        Write("001-one/spec.md", "text");
        File.WriteAllText(Path.Combine(_folder, "factory", "secret.png"), "secret");
        Assert.Equal(allowed, _store.PicturePath(job, name) is not null);
    }

    [Theory]
    [InlineData("approve", "APPROVE\n", true)]
    [InlineData("approve", "ESCALATE\n", false)]
    [InlineData("approve", null, false)]
    [InlineData("merging", "APPROVE\n", true)]
    [InlineData("review", "APPROVE\n", false)]
    public void Is_ready_to_merge_only_after_an_approval(string stage, string? decision, bool ready)
    {
        WriteJob("001-one", stage);
        if (decision is not null)
            Write("001-one/decision.md", decision);
        Assert.Equal(ready, _store.IsApproved(Assert.Single(_store.All())));
    }

    void WriteJob(string id, string stage, int round = 1) => Write($"{id}/job.json",
        $$"""{ "id": "{{id}}", "issue": 1, "title": "One", "stage": "{{stage}}", "round": {{round}}, "started": "2026-12-30T01:00:00Z" }""");

    void Write(string name, string text)
    {
        var path = Path.Combine(_folder, "factory", "jobs", name);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);
}
