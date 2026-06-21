namespace App.WindowsApp.Helpers;

/// <summary>
/// Generates short, human-readable, prefixed string IDs
/// (the project spec requires NVARCHAR-based IDs, not IDENTITY ints).
/// Example: CUS-7F3A2B
/// </summary>
public static class IdGenerator
{
    public static string New(string prefix)
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpper();
        return $"{prefix}-{suffix}";
    }
}
