#!/usr/bin/env dotnet
#:package Microsoft.Playwright@1.66.1
#:property PublishAot=false
// The eyes. Opens a page at a real width, walks through steps, and takes a picture.
// Usage: dotnet run factory/look.cs -- <url> <picture.png> <width> [step ...]
// Steps: "fill:<label>=<value>"  "choose:<label>=<option>"  "click:<name>"  "see:<text>"
using Microsoft.Playwright;

var (url, picture, width) = (args[0], args[1], int.Parse(args[2]));

using var playwright = await Playwright.CreateAsync();
await using var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "msedge" });
var page = await browser.NewPageAsync(new() { ViewportSize = new() { Width = width, Height = 900 } });
page.SetDefaultTimeout(10_000);

var missing = new List<string>();
page.Response += (_, response) =>
{
    if (response.Status >= 400 && response.Request.ResourceType is ("stylesheet" or "script"))
        missing.Add($"{response.Status} {response.Url}");
};

try
{
    await page.GotoAsync(url, new() { WaitUntil = WaitUntilState.NetworkIdle });
}
catch (PlaywrightException)
{
    Console.WriteLine($"Cannot open {url}. Is the app running?");
    return 1;
}

var failure = await Walk(args[3..]);

await page.ScreenshotAsync(new() { Path = picture, FullPage = true });
var contentWidth = await page.EvaluateAsync<int>("document.documentElement.scrollWidth");
Console.WriteLine($"""
    STEPS: {failure ?? "all done"}
    WIDTH: {width}, {(contentWidth > width ? $"content is {contentWidth} wide: TOO WIDE" : "content fits")}
    MISSING: {(missing.Count == 0 ? "nothing" : $"{string.Join(", ", missing)}. Did you start the app with the command from CLAUDE.md?")}
    PICTURE: {picture}

    {await page.Locator("body").AriaSnapshotAsync()}
    """);
return failure is null && missing.Count == 0 ? 0 : 1;

async Task<string?> Walk(string[] steps)
{
    foreach (var step in steps)
    {
        try
        {
            await Do(step);
        }
        catch (PlaywrightException problem)
        {
            return $"FAILED at {step}\n{problem.Message}";
        }
        catch (TimeoutException)
        {
            return $"FAILED at {step}: not found in time";
        }
    }
    return null;
}

async Task Do(string step)
{
    var (verb, rest) = Split(step, ':');
    var (label, value) = Split(rest, '=');
    switch (verb)
    {
        case "fill": await Field(label).FillAsync(value); break;
        case "choose": await page.GetByRole(AriaRole.Combobox, new() { Name = label, Exact = true }).SelectOptionAsync(value); break;
        case "click": await Clickable(rest).ClickAsync(); break;
        case "see": await page.GetByText(rest).First.WaitForAsync(); break;
        default: throw new ArgumentException($"Unknown step: {step}");
    }
    // Gives the page a moment to answer.
    await page.WaitForTimeoutAsync(300);
}

ILocator Field(string label) => page.GetByLabel(label, new() { Exact = true });

ILocator Clickable(string name) => page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true })
    .Or(page.GetByRole(AriaRole.Link, new() { Name = name, Exact = true }))
    .Or(Field(name));

static (string Before, string After) Split(string text, char separator)
{
    var parts = text.Split(separator, 2);
    return (parts[0], parts.Length > 1 ? parts[1] : "");
}
