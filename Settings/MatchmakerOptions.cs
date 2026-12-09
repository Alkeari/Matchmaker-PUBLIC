using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Matchmaker.Helpers;
using TaleWorlds.InputSystem;

namespace Matchmaker.Settings
{
    /// <summary>The settings in use: MCM's when MCM is loaded, otherwise the built-in defaults.</summary>
    public static class MatchmakerOptions
    {
        private static readonly IMatchmakerOptions Defaults = new DefaultOptions();
        private static bool? _mcmLoaded;
        private static string? _reported;

        public static IMatchmakerOptions Current
        {
            get
            {
                if (McmLoaded)
                {
                    try
                    {
                        var s = ReadFromMcm();
                        if (s != null) { Report("MCM"); return s; }
                    }
                    catch (Exception ex)
                    {
                        _mcmLoaded = false;
                        MmLog.Error("Reading MCM settings (falling back to defaults)", ex);
                    }
                }
                Report("built-in defaults");
                return Defaults;
            }
        }

        private static void Report(string source)
        {
            if (_reported == source) return;
            _reported = source;
            MmLog.Info("Settings loaded from " + source);
        }

        internal static bool McmLoaded
        {
            get
            {
                if (_mcmLoaded == null)
                {
                    try { _mcmLoaded = AppDomain.CurrentDomain.GetAssemblies().Any(a => { var n = a.GetName().Name; return n == "MCM" || (n != null && n.StartsWith("MCMv5", StringComparison.Ordinal)); }); }
                    catch (Exception) { _mcmLoaded = false; }
                }
                return _mcmLoaded.Value;
            }
        }

        // Kept in its own method so the JIT never resolves an MCM type unless MCM is present.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static IMatchmakerOptions? ReadFromMcm() => MatchmakerSettings.Instance;

        /// <summary>Same defaults as MatchmakerSettings.</summary>
        private sealed class DefaultOptions : IMatchmakerOptions
        {
            public bool EnableMod => true;
            public bool HotkeyRequireShift => false;
            public bool HotkeyRequireCtrl => false;
            public bool HotkeyRequireAlt => false;
            public InputKey GetSelectedKey() => InputKey.F;
            public int MinimumAge => 18;
            public int MaximumAge => 40;
            public bool AllowSameSexCandidates => false;
            public bool ExcludeClanLeaders => true;
            public bool ExcludeWanderers => true;
            public bool ExcludePlayerFaction => true;
            public bool ExcludePrisoners => true;
            public bool ExcludeMarriedHeroes => true;
            public int MinStewardship => 0;
            public int MinMedicine => 0;
            public int MinCharm => 0;
            public int MinLeadership => 0;
            public int MinimumRelation => -100;
            public bool ShowAge => true;
            public bool ShowClanName => true;
            public bool ShowClanTier => true;
            public bool ShowCulture => true;
            public bool ShowLocation => true;
            public bool ShowRelation => true;
            public bool ShowCompatibilityScore => true;
            public bool ShowDowryCost => true;
            public bool ShowSkills => true;
            public bool ShowLeadership => true;
            public bool ShowTrade => false;
            public bool ShowTraits => true;
            public bool EnableMeetFeature => true;
            public bool ShowAllHeroes => true;
            public bool EnableQuickMarriage => false;
            public bool UpdateNotice => true;
        }
    }
}
