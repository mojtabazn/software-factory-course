using System.Text;

namespace FactoryDashboard.Factory;

/// <summary>A file that belongs to a request.</summary>
public sealed record RequestFile(string Name, byte[] Content)
{
    public const long MaxSize = 10 * 1024 * 1024;

    static readonly string[] Texts = [".md", ".txt"];
    static readonly string[] Pictures = [".png", ".jpg", ".jpeg", ".gif", ".webp"];
    static readonly string[] Others = [".pdf", ".html", ".css", ".csv", ".json", ".svg"];

    /// <summary>What the agents can read, for the file dialog.</summary>
    public static string Accepted { get; } = string.Join(',', [.. Texts, .. Pictures, .. Others]);

    public bool IsText => Texts.Contains(Path.GetExtension(Name));

    public static bool IsAccepted(string name) => Accepted.Split(',').Contains(Path.GetExtension(name).ToLowerInvariant());

    /// <summary>A name that is safe in an address and in a folder, and that no other file of the request has.</summary>
    public static string SafeName(string name, IEnumerable<string> taken)
    {
        var safe = string.Concat(Path.GetFileNameWithoutExtension(name).ToLowerInvariant()
            .Select(letter => char.IsAsciiLetterOrDigit(letter) || letter == '_' ? letter : '-')).Trim('-');
        var stem = safe is "" ? "file" : safe[..Math.Min(safe.Length, 60)];
        var extension = Path.GetExtension(name).ToLowerInvariant();
        return Enumerable.Range(1, int.MaxValue)
            .Select(number => number == 1 ? $"{stem}{extension}" : $"{stem}-{number}{extension}")
            .First(candidate => !taken.Contains(candidate));
    }

    public string Text => Encoding.UTF8.GetString(Content).TrimStart('\uFEFF').ReplaceLineEndings("\n").Trim();
}

/// <summary>What somebody wants, in their own words. The agents of the factory give it a structure.</summary>
public sealed class Request
{
    const int TitleLength = 70;
    /// <summary>GitHub allows 65,536 characters in an issue.</summary>
    const int BodyLength = 60_000;

    public string Prompt { get; set; } = "";
    public List<RequestFile> Files { get; } = [];

    /// <summary>A picture alone does not say what to do with it.</summary>
    public bool IsComplete => Text != "";

    /// <summary>Text files become part of the issue. The others need a place of their own.</summary>
    public IReadOnlyList<RequestFile> Attachments => [.. Files.Where(file => !file.IsText)];

    /// <summary>The first line, up to its first sentence.</summary>
    public string Title
    {
        get
        {
            var line = Text.Split('\n')[0].TrimStart('#', ' ').Trim();
            var end = line.IndexOfAny(['.', '!', '?', '؟']);
            var sentence = end > 0 && (end == line.Length - 1 || line[end + 1] == ' ') ? line[..end] : line;
            if (sentence.Length <= TitleLength)
                return sentence;
            var space = sentence.LastIndexOf(' ', TitleLength);
            return $"{sentence[..(space > 0 ? space : TitleLength)].TrimEnd(',', ' ')}...";
        }
    }

    public string? Problem => Text.Length > BodyLength
        ? "This is too long for one request. Split it into smaller behaviours."
        : null;

    /// <summary>The text of the issue. The factory finds the attachments by the hidden line.</summary>
    public string ToMarkdown(string? folder = null, string? url = null) => folder is null
        ? Text
        : $"{Text}\n\nFiles: {string.Join(", ", Attachments.Select(file => $"[{file.Name}]({url}/{file.Name})"))}\n\n<!-- factory-files: {folder} -->";

    string Text => string.Join("\n\n", Files.Where(file => file.IsText).Select(file => file.Text).Prepend(Prompt.ReplaceLineEndings("\n").Trim())
        .Where(text => text != ""));
}
