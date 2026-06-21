namespace App.Core.Enums;

/// <summary>
/// Drives a single form between Add / Edit / View behavior,
/// as required by the project spec (mode-driven form pattern).
/// </summary>
public enum FormMode
{
    Add,
    Edit,
    View
}
