namespace FactoryDashboard;

/// <summary>The one user of the dashboard, from appsettings.json. Good enough for one computer, not for a server.</summary>
public sealed class LoginOptions
{
    public string User { get; init; } = "";
    public string Password { get; init; } = "";

    /// <summary>Upper and lower case count only in the password. Nobody comes in when no password is set.</summary>
    public bool Accepts(string? user, string? password) =>
        Password != "" && password == Password && string.Equals(user?.Trim(), User, StringComparison.OrdinalIgnoreCase);
}
