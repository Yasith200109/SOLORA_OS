namespace Solora.Core.Models;

/// <summary>
/// User preferences persisted locally by SOLORA.
/// Keep this model platform-independent so it can be tested without WinUI.
/// </summary>
public sealed record AppPreferences
{
    public const int CurrentSchemaVersion = 1;

    public int SchemaVersion { get; init; } = CurrentSchemaVersion;

    /// <summary>Supported values: System, Light, Dark.</summary>
    public string Theme { get; init; } = "System";

    public bool ReduceMotion { get; init; }

    public bool LaunchAtStartup { get; init; }

    public static AppPreferences Default => new();
}
