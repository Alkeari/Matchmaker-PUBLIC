using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Matchmaker.Helpers;

/// <summary>Moves a player's MCM settings from the old Matchmaker folders to the one named for the mod, once, before MCM reads them. Never overwrites a file already in the new folder. No game types, so it stands alone.</summary>
internal static class SettingsMigration
{
    public const string OldFolder = "Matchmaker";
    private const string MovedMarker = ".matchmaker-moved";

    /// <summary>Copies files and subfolders not already present, then removes the old folder (subfolders included, so nothing is dropped).</summary>
    private static void MoveFiles(string from, string to)
    {
        if (!Directory.Exists(from) || File.Exists(Path.Combine(from, MovedMarker))) return;
        if ((File.GetAttributes(from) & FileAttributes.ReparsePoint) != 0) return; // an old folder that is itself a link is not ours: leave it, copy nothing
        if (SameFolder(from, to)) return; // a junction higher up can make both paths one folder: deleting would remove the real settings
        CopyMissing(from, to);
        if (HasLink(from)) { File.WriteAllText(Path.Combine(from, MovedMarker), ""); return; } // a link may lead to someone else's files: copy once, never delete
        ClearReadOnly(from); // MCM can leave the old folder read-only, which refuses Directory.Delete
        Directory.Delete(from, true); // only reached when every copy succeeded
    }

    internal static bool HasLink(string dir) =>
        (File.GetAttributes(dir) & FileAttributes.ReparsePoint) != 0 || Directory.GetDirectories(dir).Any(HasLink);

    private static void ClearReadOnly(string dir)
    {
        File.SetAttributes(dir, FileAttributes.Directory);
        foreach (var file in Directory.GetFiles(dir)) File.SetAttributes(file, FileAttributes.Normal);
        foreach (var sub in Directory.GetDirectories(dir))
            if ((File.GetAttributes(sub) & FileAttributes.ReparsePoint) == 0) ClearReadOnly(sub); // never reach through a junction into someone else's files
    }

    private static void CopyMissing(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var file in Directory.GetFiles(from))
        {
            var target = Path.Combine(to, Path.GetFileName(file));
            if (!File.Exists(target)) { File.Copy(file, target); File.SetAttributes(target, FileAttributes.Normal); } // a read-only copy would stop MCM saving
        }
        foreach (var dir in Directory.GetDirectories(from))
            if ((File.GetAttributes(dir) & FileAttributes.ReparsePoint) == 0) CopyMissing(dir, Path.Combine(to, Path.GetFileName(dir)));
    }

    /// <param name="configsRoot">The game's real Configs folder (the one MCM writes to).</param>
    /// <param name="strayConfigs">Configs folders an earlier release wrongly created (under the game folder); their Matchmaker settings and logs are carried into <paramref name="configsRoot"/>. A folder equal to <paramref name="configsRoot"/> is skipped, so the folder MCM writes is never removed.</param>
    /// <param name="onError">Receives a failure; the move never throws into the game.</param>
    public static void Move(string configsRoot, IEnumerable<string>? strayConfigs = null, Action<string, Exception>? onError = null)
    {
        try
        {
            var settings = Path.Combine(configsRoot, "ModSettings");
            var to = Path.Combine(settings, ModPaths.ModName);
            try { MoveFiles(Path.Combine(settings, "Presets", OldFolder), Path.Combine(to, "Presets")); }
            catch (Exception ex) { onError?.Invoke("Could not move the old presets folder", ex); }
            MoveFiles(Path.Combine(settings, "Global", OldFolder), to);
        }
        catch (Exception ex)
        {
            try { onError?.Invoke("Could not move the old settings folder", ex); } catch { }
        }

        try { MoveStray(configsRoot, strayConfigs, onError); }
        catch { } // never throw into the game, even from a caller's enumerable or onError
    }

    private static void MoveStray(string configsRoot, IEnumerable<string>? strayConfigs, Action<string, Exception>? onError)
    {
        var real = Norm(configsRoot);
        foreach (var stray in (strayConfigs ?? Enumerable.Empty<string>()).Select(Norm).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (stray.Length == 0 || string.Equals(stray, real, StringComparison.OrdinalIgnoreCase)) continue;
            if (SameFolder(stray, configsRoot)) continue; // a junction (BEM) reaches the real folder a second way
            foreach (var kind in new[] { "ModSettings", "ModLogs" })
            {
                try { MoveFiles(Path.Combine(stray, kind, ModPaths.ModName), Path.Combine(configsRoot, kind, ModPaths.ModName)); }
                catch (Exception ex) { onError?.Invoke("Could not move the stray " + kind + " folder", ex); }
            }
        }
    }

    /// <summary>True when both paths reach one physical folder (a junction or link), judged by a marker file written in one and looked for in the other. Any doubt counts as the same, so nothing is deleted.</summary>
    internal static bool SameFolder(string a, string b)
    {
        try
        {
            if (!Directory.Exists(a)) return false;
            Directory.CreateDirectory(b);
            var name = ".mm-same-" + Guid.NewGuid().ToString("N");
            var marker = Path.Combine(b, name);
            File.WriteAllText(marker, "");
            try { return File.Exists(Path.Combine(a, name)); }
            finally { try { File.Delete(marker); } catch { } }
        }
        catch { return true; }
    }

    private static string Norm(string path)
    {
        try { return string.IsNullOrWhiteSpace(path) ? "" : Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar); }
        catch { return ""; }
    }
}
