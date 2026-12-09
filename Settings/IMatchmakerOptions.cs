using TaleWorlds.InputSystem;

namespace Matchmaker.Settings
{
    /// <summary>Every setting the mod reads, free of MCM types, so the mod runs with or without MCM.</summary>
    public interface IMatchmakerOptions
    {
        bool EnableMod { get; }
        bool HotkeyRequireShift { get; }
        bool HotkeyRequireCtrl { get; }
        bool HotkeyRequireAlt { get; }
        InputKey GetSelectedKey();
        int MinimumAge { get; }
        int MaximumAge { get; }
        bool AllowSameSexCandidates { get; }
        bool ExcludeClanLeaders { get; }
        bool ExcludeWanderers { get; }
        bool ExcludePlayerFaction { get; }
        bool ExcludePrisoners { get; }
        bool ExcludeMarriedHeroes { get; }
        int MinStewardship { get; }
        int MinMedicine { get; }
        int MinCharm { get; }
        int MinLeadership { get; }
        int MinimumRelation { get; }
        bool ShowAge { get; }
        bool ShowClanName { get; }
        bool ShowClanTier { get; }
        bool ShowCulture { get; }
        bool ShowLocation { get; }
        bool ShowRelation { get; }
        bool ShowCompatibilityScore { get; }
        bool ShowDowryCost { get; }
        bool ShowSkills { get; }
        bool ShowLeadership { get; }
        bool ShowTrade { get; }
        bool ShowTraits { get; }
        bool EnableMeetFeature { get; }
        bool ShowAllHeroes { get; }
        bool EnableQuickMarriage { get; }
        bool UpdateNotice { get; }
    }
}
