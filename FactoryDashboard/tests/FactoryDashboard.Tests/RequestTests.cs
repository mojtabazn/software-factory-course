using System.Text.Json.Nodes;
using FactoryDashboard.Factory;

namespace FactoryDashboard.Tests;

public class RequestTests
{
    [Theory]
    [InlineData("Multiply two numbers", "Multiply two numbers")]
    [InlineData("I want to multiply. 6 x 7 shows 42.", "I want to multiply")]
    [InlineData("# Round to 2.5 digits\n\nText", "Round to 2.5 digits")]
    [InlineData("\n\n  Second line first  ", "Second line first")]
    [InlineData("می‌خواهم ضرب کنم؟ بله", "می‌خواهم ضرب کنم")]
    [InlineData("This first line has far more than seventy characters because somebody forgot to stop",
        "This first line has far more than seventy characters because somebody...")]
    public void The_title_is_the_start_of_the_prompt(string prompt, string title) =>
        Assert.Equal(title, new Request { Prompt = prompt }.Title);

    [Fact]
    public void A_text_file_alone_is_a_complete_request()
    {
        var request = new Request();
        Assert.False(request.IsComplete);

        request.Files.Add(new RequestFile("multiply.md", "﻿# Multiply\r\n\r\n6 x 7 shows 42\r\n"u8.ToArray()));

        Assert.True(request.IsComplete);
        Assert.Equal("Multiply", request.Title);
        Assert.Equal("# Multiply\n\n6 x 7 shows 42", request.ToMarkdown());
        Assert.Empty(request.Attachments);
    }

    [Fact]
    public void A_picture_alone_is_not_a_complete_request()
    {
        var request = new Request();
        request.Files.Add(new RequestFile("design.png", [1]));
        Assert.False(request.IsComplete);
    }

    [Fact]
    public void The_issue_tells_the_factory_where_the_files_are()
    {
        var request = new Request { Prompt = "Build this page" };
        request.Files.Add(new RequestFile("design.png", [1]));
        Assert.Equal(
            "Build this page\n\nFiles: [design.png](https://site/design.png)\n\n<!-- factory-files: 20261230-one -->",
            request.ToMarkdown("20261230-one", "https://site"));
    }

    [Theory]
    [InlineData("Home Page (final).PNG", "home-page--final.png")]
    [InlineData("../../secret.png", "secret.png")]
    [InlineData("طرح.png", "file.png")]
    [InlineData("image.png", "image-2.png")]
    public void A_file_gets_a_safe_name_of_its_own(string name, string safe) =>
        Assert.Equal(safe, RequestFile.SafeName(name, ["image.png"]));

    [Theory]
    [InlineData("design.PNG", true)]
    [InlineData("rules.md", true)]
    [InlineData("setup.exe", false)]
    [InlineData("noextension", false)]
    public void Takes_only_files_that_the_agents_can_read(string name, bool accepted) =>
        Assert.Equal(accepted, RequestFile.IsAccepted(name));

    [Fact]
    public void Counts_only_the_answers_of_the_author()
    {
        var issue = JsonNode.Parse("""
            { "number": 4, "title": "Nicer", "author": { "login": "ann" }, "comments": [
              { "author": { "login": "ann" }, "body": "### Factory: one question first" },
              { "author": { "login": "bob" }, "body": "Me too" },
              { "author": { "login": "ann" }, "body": "Only the look" } ] }
            """)!;
        Assert.Equal(1, GitHubIssues.Read(issue).AnswerCount);
    }

    [Fact]
    public void An_issue_knows_who_wrote_it_and_when()
    {
        var issue = JsonNode.Parse(
            """{ "number": 2, "author": { "login": "ali" }, "createdAt": "2026-12-30T02:32:02Z" }""")!;

        Assert.Equal(new IssueOrigin("ali", new DateTime(2026, 12, 30, 2, 32, 2, DateTimeKind.Utc)), GitHubIssues.ReadOrigin(issue));
    }

    [Theory]
    [InlineData("", "", true)]
    [InlineData("MULTIPLY ", "", true)]
    [InlineData("ali", "Queued", true)]
    [InlineData("#2", "", true)]
    [InlineData("", "Merged", false)]
    [InlineData("divide", "", false)]
    public void The_list_finds_a_request_by_title_author_number_and_status(string search, string status, bool found)
    {
        var row = new HistoryRow(2, "Multiply two numbers", "Queued", new IssueOrigin("ali", DateTime.UtcNow), null);

        Assert.Equal(found, row.Matches(search, status));
    }
}
