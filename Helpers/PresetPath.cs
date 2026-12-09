using System;

namespace Matchmaker.Helpers;

/// <summary>MCM keeps presets in ModSettings\Presets\&lt;Id&gt;\; ours go in ModSettings\Matchmaker\Presets\.</summary>
internal static class PresetPath
{
    public const string SettingsId = "Matchmaker";
    private const string From = @"ModSettings\Presets\" + SettingsId + @"\";
    private const string To = @"ModSettings\" + ModPaths.ModName + @"\Presets\";

    /// <summary>The redirected folder, or null when the path is not our preset folder.</summary>
    public static string? Rewrite(string? path)
    {
        if (path == null || !path.EndsWith(From, StringComparison.OrdinalIgnoreCase)) return null;
        return path.Substring(0, path.Length - From.Length) + To;
    }
}
