namespace FactoryDashboard.Factory;

public sealed class FactoryOptions
{
    /// <summary>The products of the first start. After that, the list of the user counts.</summary>
    public string[] Folders { get; set; } = [];

    /// <summary>Where the list of products is saved.</summary>
    public string ListFile { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FactoryDashboard", "products.json");

    /// <summary>The permission mode of the Claude Code window that the Run button opens.</summary>
    public string PermissionMode { get; set; } = "acceptEdits";
}
