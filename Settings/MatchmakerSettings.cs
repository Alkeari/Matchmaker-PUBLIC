using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using MCM.Common;
using System.Linq;
using TaleWorlds.InputSystem;
using TaleWorlds.Localization;

namespace Matchmaker.Settings
{
    public class MatchmakerSettings : AttributeGlobalSettings<MatchmakerSettings>, IMatchmakerOptions
    {
        private static readonly (string DisplayName, InputKey Key)[] KeyOptions =
        {
            ("F", InputKey.F),
            ("G", InputKey.G),
            ("H", InputKey.H),
            ("J", InputKey.J),
            ("K", InputKey.K),
            ("L", InputKey.L),
            ("N", InputKey.N),
            ("O", InputKey.O),
            ("P", InputKey.P),
            ("U", InputKey.U),
            ("Y", InputKey.Y),
            ("F1", InputKey.F1),
            ("F2", InputKey.F2),
            ("F3", InputKey.F3),
            ("F4", InputKey.F4),
            ("F5", InputKey.F5),
            ("F6", InputKey.F6),
            ("F7", InputKey.F7),
            ("F8", InputKey.F8),
            ("F9", InputKey.F9),
            ("F10", InputKey.F10),
            ("F11", InputKey.F11),
            ("F12", InputKey.F12),
            ("Numpad *", InputKey.NumpadMultiply),
            ("Numpad /", InputKey.NumpadSlash),
            ("Numpad +", InputKey.NumpadPlus),
            ("Numpad -", InputKey.NumpadMinus),
            ("Numpad 0", InputKey.Numpad0),
            ("Numpad 1", InputKey.Numpad1),
            ("Numpad 2", InputKey.Numpad2),
            ("Numpad 3", InputKey.Numpad3),
            ("Numpad 4", InputKey.Numpad4),
            ("Numpad 5", InputKey.Numpad5),
            ("Numpad 6", InputKey.Numpad6),
            ("Numpad 7", InputKey.Numpad7),
            ("Numpad 8", InputKey.Numpad8),
            ("Numpad 9", InputKey.Numpad9),
            // Saved settings store the index, so new keys go after the original 37.
            ("A", InputKey.A),
            ("B", InputKey.B),
            ("C", InputKey.C),
            ("D", InputKey.D),
            ("E", InputKey.E),
            ("I", InputKey.I),
            ("M", InputKey.M),
            ("Q", InputKey.Q),
            ("R", InputKey.R),
            ("S", InputKey.S),
            ("T", InputKey.T),
            ("V", InputKey.V),
            ("W", InputKey.W),
            ("X", InputKey.X),
            ("Z", InputKey.Z),
            ("1", InputKey.D1),
            ("2", InputKey.D2),
            ("3", InputKey.D3),
            ("4", InputKey.D4),
            ("5", InputKey.D5),
            ("6", InputKey.D6),
            ("7", InputKey.D7),
            ("8", InputKey.D8),
            ("9", InputKey.D9),
            ("0", InputKey.D0),
            ("F13", InputKey.F13),
            ("F14", InputKey.F14),
            ("F15", InputKey.F15),
            ("F16", InputKey.F16),
            ("F17", InputKey.F17),
            ("F18", InputKey.F18),
            ("F19", InputKey.F19),
            ("F20", InputKey.F20),
            ("F21", InputKey.F21),
            ("F22", InputKey.F22),
            ("F23", InputKey.F23),
            ("F24", InputKey.F24),
            ("Numpad .", InputKey.NumpadPeriod),
            ("Numpad Enter", InputKey.NumpadEnter),
            ("Num Lock", InputKey.NumLock),
            ("Space", InputKey.Space),
            ("Enter", InputKey.Enter),
            ("Tab", InputKey.Tab),
            ("Backspace", InputKey.BackSpace),
            ("Caps Lock", InputKey.CapsLock),
            ("Insert", InputKey.Insert),
            ("Delete", InputKey.Delete),
            ("Home", InputKey.Home),
            ("End", InputKey.End),
            ("Page Up", InputKey.PageUp),
            ("Page Down", InputKey.PageDown),
            ("Up Arrow", InputKey.Up),
            ("Down Arrow", InputKey.Down),
            ("Left Arrow", InputKey.Left),
            ("Right Arrow", InputKey.Right),
            ("`", InputKey.Tilde),
            ("-", InputKey.Minus),
            ("=", InputKey.Equals),
            ("[", InputKey.OpenBraces),
            ("]", InputKey.CloseBraces),
            ("\\", InputKey.BackSlash),
            (";", InputKey.SemiColon),
            ("'", InputKey.Apostrophe),
            (",", InputKey.Comma),
            (".", InputKey.Period),
            ("/", InputKey.Slash),
            ("Middle Mouse", InputKey.MiddleMouseButton),
            ("Mouse 4", InputKey.X1MouseButton),
            ("Mouse 5", InputKey.X2MouseButton),
        };

        public override string Id => "Matchmaker";
        public override string DisplayName => new TextObject("{=mm_settings_title}Matchmaker").ToString();
        /// <summary>MCM joins this onto Configs\ModSettings\Global\ as a plain string, so stepping up one folder puts the file in Configs\ModSettings\Matchmaker\ with MCM still loading and saving it.</summary>
        public override string FolderName => "..\\" + Helpers.ModPaths.ModName;
        public override string FormatType => "json2";

        // ── General ─────────────────────────────────────────────────────────

        [SettingPropertyGroup("{=mm_settings_group_general}General", GroupOrder = 0)]
        [SettingPropertyBool("{=mm_settings_enable_mod}Enable Mod", Order = 0, RequireRestart = false,
            HintText = "{=mm_settings_enable_mod_hint}Master toggle to enable or disable the Matchmaker mod entirely.")]
        public bool EnableMod { get; set; } = true;

        // ── Hotkey ──────────────────────────────────────────────────────────

        [SettingPropertyGroup("{=mm_settings_group_hotkey}Hotkey", GroupOrder = 1)]
        [SettingPropertyDropdown("{=mm_settings_hotkey_key}Key", Order = 0, RequireRestart = false,
            HintText = "{=mm_settings_hotkey_key_hint}The key to open Matchmaker. Only works on the Campaign Map.")]
        public Dropdown<string> HotkeySelection { get; set; } = new Dropdown<string>(KeyOptions.Select(o => o.DisplayName).ToArray(), 0);

        [SettingPropertyGroup("{=mm_settings_group_hotkey}Hotkey", GroupOrder = 1)]
        [SettingPropertyBool("{=mm_settings_hotkey_shift}Require SHIFT", Order = 1, RequireRestart = false,
            HintText = "{=mm_settings_hotkey_shift_hint}When enabled, SHIFT must be held while pressing the key.")]
        public bool HotkeyRequireShift { get; set; } = false;

        [SettingPropertyGroup("{=mm_settings_group_hotkey}Hotkey", GroupOrder = 1)]
        [SettingPropertyBool("{=mm_settings_hotkey_ctrl}Require CTRL", Order = 2, RequireRestart = false,
            HintText = "{=mm_settings_hotkey_ctrl_hint}When enabled, CTRL must be held while pressing the key.")]
        public bool HotkeyRequireCtrl { get; set; } = false;

        [SettingPropertyGroup("{=mm_settings_group_hotkey}Hotkey", GroupOrder = 1)]
        [SettingPropertyBool("{=mm_settings_hotkey_alt}Require ALT", Order = 3, RequireRestart = false,
            HintText = "{=mm_settings_hotkey_alt_hint}When enabled, ALT must be held while pressing the key.")]
        public bool HotkeyRequireAlt { get; set; } = false;

        public InputKey GetSelectedKey()
        {
            int index = HotkeySelection?.SelectedIndex ?? 0;
            if (index >= 0 && index < KeyOptions.Length)
                return KeyOptions[index].Key;
            return InputKey.F;
        }

        // ── Candidate Filters / Age ─────────────────────────────────────────

        [SettingPropertyGroup("{=mm_settings_group_filters}Candidate Filters/{=mm_settings_subgroup_age}Age Range", GroupOrder = 2)]
        [SettingPropertyInteger("{=mm_settings_min_age}Minimum Age", 18, 60, Order = 0, RequireRestart = false,
            HintText = "{=mm_settings_min_age_hint}The minimum age for spouse candidates.")]
        public int MinimumAge { get; set; } = 18;

        [SettingPropertyGroup("{=mm_settings_group_filters}Candidate Filters/{=mm_settings_subgroup_age}Age Range", GroupOrder = 2)]
        [SettingPropertyInteger("{=mm_settings_max_age}Maximum Age", 18, 80, Order = 1, RequireRestart = false,
            HintText = "{=mm_settings_max_age_hint}The maximum age for spouse candidates.")]
        public int MaximumAge { get; set; } = 40;

        // ── Candidate Filters / Gender ──────────────────────────────────────

        [SettingPropertyGroup("{=mm_settings_group_filters}Candidate Filters/{=mm_settings_subgroup_gender}Gender", GroupOrder = 2)]
        [SettingPropertyBool("{=mm_settings_allow_same_sex}Allow Same Sex Candidates", Order = 0, RequireRestart = false,
            HintText = "{=mm_settings_allow_same_sex_hint}Off (default): same-gender candidates appear only where a marriage mod allows those couples. On: every same-gender candidate is shown.")]
        public bool AllowSameSexCandidates { get; set; } = false;

        // ── Candidate Filters / Exclusions ──────────────────────────────────

        [SettingPropertyGroup("{=mm_settings_group_filters}Candidate Filters/{=mm_settings_subgroup_exclusions}Exclusions", GroupOrder = 2)]
        [SettingPropertyBool("{=mm_settings_exclude_clan_leaders}Exclude Clan Leaders", Order = 0, RequireRestart = false,
            HintText = "{=mm_settings_exclude_clan_leaders_hint}When enabled, clan leaders are hidden unless a spouse mod lets you marry them.")]
        public bool ExcludeClanLeaders { get; set; } = true;

        [SettingPropertyGroup("{=mm_settings_group_filters}Candidate Filters/{=mm_settings_subgroup_exclusions}Exclusions", GroupOrder = 2)]
        [SettingPropertyBool("{=mm_settings_exclude_wanderers}Exclude Wanderers", Order = 1, RequireRestart = false,
            HintText = "{=mm_settings_exclude_wanderers_hint}When enabled, wanderers (companions without noble status) are hidden unless a spouse mod lets you marry them.")]
        public bool ExcludeWanderers { get; set; } = true;

        [SettingPropertyGroup("{=mm_settings_group_filters}Candidate Filters/{=mm_settings_subgroup_exclusions}Exclusions", GroupOrder = 2)]
        [SettingPropertyBool("{=mm_settings_exclude_player_faction}Exclude Own Clan and Family", Order = 2, RequireRestart = false,
            HintText = "{=mm_settings_exclude_player_faction_hint}When enabled, heroes from your own clan and your close family (parents, children, siblings) will be excluded.")]
        public bool ExcludePlayerFaction { get; set; } = true;

        [SettingPropertyGroup("{=mm_settings_group_filters}Candidate Filters/{=mm_settings_subgroup_exclusions}Exclusions", GroupOrder = 2)]
        [SettingPropertyBool("{=mm_settings_exclude_prisoners}Exclude Prisoners", Order = 3, RequireRestart = false,
            HintText = "{=mm_settings_exclude_prisoners_hint}When enabled, heroes who are currently imprisoned will be excluded.")]
        public bool ExcludePrisoners { get; set; } = true;

        [SettingPropertyGroup("{=mm_settings_group_filters}Candidate Filters/{=mm_settings_subgroup_exclusions}Exclusions", GroupOrder = 2)]
        [SettingPropertyBool("{=mm_settings_exclude_married}Default: Hide Already-Married Heroes", Order = 4, RequireRestart = false,
            HintText = "{=mm_settings_exclude_married_hint}Sets the default state of the in-panel married filter. Can be toggled at any time without reopening the panel. Useful with mods that allow multiple marriages.")]
        public bool ExcludeMarriedHeroes { get; set; } = true;

        // ── Candidate Filters / Minimum Skills ──────────────────────────────

        [SettingPropertyGroup("{=mm_settings_group_filters}Candidate Filters/{=mm_settings_subgroup_skills}Minimum Skills", GroupOrder = 2)]
        [SettingPropertyInteger("{=mm_settings_min_stewardship}Min. Stewardship", 0, 300, Order = 0, RequireRestart = false,
            HintText = "{=mm_settings_min_stewardship_hint}Only show candidates with at least this Stewardship skill value. Set to 0 to disable this filter.")]
        public int MinStewardship { get; set; } = 0;

        [SettingPropertyGroup("{=mm_settings_group_filters}Candidate Filters/{=mm_settings_subgroup_skills}Minimum Skills", GroupOrder = 2)]
        [SettingPropertyInteger("{=mm_settings_min_medicine}Min. Medicine", 0, 300, Order = 1, RequireRestart = false,
            HintText = "{=mm_settings_min_medicine_hint}Only show candidates with at least this Medicine skill value. Set to 0 to disable this filter.")]
        public int MinMedicine { get; set; } = 0;

        [SettingPropertyGroup("{=mm_settings_group_filters}Candidate Filters/{=mm_settings_subgroup_skills}Minimum Skills", GroupOrder = 2)]
        [SettingPropertyInteger("{=mm_settings_min_charm}Min. Charm", 0, 300, Order = 2, RequireRestart = false,
            HintText = "{=mm_settings_min_charm_hint}Only show candidates with at least this Charm skill value. Set to 0 to disable this filter.")]
        public int MinCharm { get; set; } = 0;

        [SettingPropertyGroup("{=mm_settings_group_filters}Candidate Filters/{=mm_settings_subgroup_skills}Minimum Skills", GroupOrder = 2)]
        [SettingPropertyInteger("{=mm_settings_min_leadership}Min. Leadership", 0, 300, Order = 3, RequireRestart = false,
            HintText = "{=mm_settings_min_leadership_hint}Only show candidates with at least this Leadership skill value. Set to 0 to disable this filter.")]
        public int MinLeadership { get; set; } = 0;

        // ── Candidate Filters / Relation ─────────────────────────────────────

        [SettingPropertyGroup("{=mm_settings_group_filters}Candidate Filters/{=mm_settings_subgroup_relation}Relation", GroupOrder = 2)]
        [SettingPropertyInteger("{=mm_settings_min_relation}Minimum Relation", -100, 100, Order = 0, RequireRestart = false,
            HintText = "{=mm_settings_min_relation_hint}Only show candidates with at least this relation score. Set to -100 to disable this filter.")]
        public int MinimumRelation { get; set; } = -100;

        // ── Display Options ─────────────────────────────────────────────────

        [SettingPropertyGroup("{=mm_settings_group_display}Display Options", GroupOrder = 3)]
        [SettingPropertyBool("{=mm_settings_show_age}Show Age", Order = 0, RequireRestart = false,
            HintText = "{=mm_settings_show_age_hint}When enabled, age is shown in the candidate list rows.")]
        public bool ShowAge { get; set; } = true;

        [SettingPropertyGroup("{=mm_settings_group_display}Display Options", GroupOrder = 3)]
        [SettingPropertyBool("{=mm_settings_show_clan}Show Clan Name", Order = 1, RequireRestart = false,
            HintText = "{=mm_settings_show_clan_hint}When enabled, clan name is shown in candidate list rows.")]
        public bool ShowClanName { get; set; } = true;

        [SettingPropertyGroup("{=mm_settings_group_display}Display Options", GroupOrder = 3)]
        [SettingPropertyBool("{=mm_settings_show_clan_tier}Show Clan Tier", Order = 2, RequireRestart = false,
            HintText = "{=mm_settings_show_clan_tier_hint}When enabled, clan tier is shown in the detail panel.")]
        public bool ShowClanTier { get; set; } = true;

        [SettingPropertyGroup("{=mm_settings_group_display}Display Options", GroupOrder = 3)]
        [SettingPropertyBool("{=mm_settings_show_culture}Show Culture", Order = 3, RequireRestart = false,
            HintText = "{=mm_settings_show_culture_hint}When enabled, culture is shown in candidate list rows.")]
        public bool ShowCulture { get; set; } = true;

        [SettingPropertyGroup("{=mm_settings_group_display}Display Options", GroupOrder = 3)]
        [SettingPropertyBool("{=mm_settings_show_location}Show Location", Order = 4, RequireRestart = false,
            HintText = "{=mm_settings_show_location_hint}When enabled, current location is shown in the detail panel.")]
        public bool ShowLocation { get; set; } = true;

        [SettingPropertyGroup("{=mm_settings_group_display}Display Options", GroupOrder = 3)]
        [SettingPropertyBool("{=mm_settings_show_relation}Show Relation", Order = 5, RequireRestart = false,
            HintText = "{=mm_settings_show_relation_hint}When enabled, relation score is shown in candidate list rows and detail panel.")]
        public bool ShowRelation { get; set; } = true;

        [SettingPropertyGroup("{=mm_settings_group_display}Display Options", GroupOrder = 3)]
        [SettingPropertyBool("{=mm_settings_show_compatibility}Show Compatibility Score", Order = 6, RequireRestart = false,
            HintText = "{=mm_settings_show_compatibility_hint}When enabled, romance compatibility score is shown in candidate rows and detail panel.")]
        public bool ShowCompatibilityScore { get; set; } = true;

        [SettingPropertyGroup("{=mm_settings_group_display}Display Options", GroupOrder = 3)]
        [SettingPropertyBool("{=mm_settings_show_dowry}Show Dowry Cost", Order = 7, RequireRestart = false,
            HintText = "{=mm_settings_show_dowry_hint}When enabled, estimated dowry cost is shown in the detail panel.")]
        public bool ShowDowryCost { get; set; } = true;

        [SettingPropertyGroup("{=mm_settings_group_display}Display Options", GroupOrder = 3)]
        [SettingPropertyBool("{=mm_settings_show_skills}Show Skills", Order = 8, RequireRestart = false,
            HintText = "{=mm_settings_show_skills_hint}When enabled, key skills are shown in the detail panel.")]
        public bool ShowSkills { get; set; } = true;

        [SettingPropertyGroup("{=mm_settings_group_display}Display Options", GroupOrder = 3)]
        [SettingPropertyBool("{=mm_settings_show_leadership}Show Leadership", Order = 9, RequireRestart = false,
            HintText = "{=mm_settings_show_leadership_hint}When enabled, Leadership skill is shown in the detail panel.")]
        public bool ShowLeadership { get; set; } = true;

        [SettingPropertyGroup("{=mm_settings_group_display}Display Options", GroupOrder = 3)]
        [SettingPropertyBool("{=mm_settings_show_trade}Show Trade", Order = 10, RequireRestart = false,
            HintText = "{=mm_settings_show_trade_hint}When enabled, Trade skill is shown in the detail panel.")]
        public bool ShowTrade { get; set; } = false;

        [SettingPropertyGroup("{=mm_settings_group_display}Display Options", GroupOrder = 3)]
        [SettingPropertyBool("{=mm_settings_show_traits}Show Personality Traits", Order = 11, RequireRestart = false,
            HintText = "{=mm_settings_show_traits_hint}When enabled, personality traits are shown in the detail panel.")]
        public bool ShowTraits { get; set; } = true;

        // ── Gameplay Features ───────────────────────────────────────────────

        [SettingPropertyGroup("{=mm_settings_group_gameplay}Gameplay Features", GroupOrder = 4)]
        [SettingPropertyBool("{=mm_settings_enable_meet}Enable 'Meet' (View Encyclopedia)", Order = 0, RequireRestart = false,
            HintText = "{=mm_settings_enable_meet_hint}When enabled, a button in the detail panel opens the candidate's Encyclopedia page.")]
        public bool EnableMeetFeature { get; set; } = true;

        [SettingPropertyGroup("{=mm_settings_group_gameplay}Gameplay Features", GroupOrder = 4)]
        [SettingPropertyBool("{=mm_settings_show_all_heroes}Show All Heroes (Ignore Fog of War)", Order = 1, RequireRestart = false,
            HintText = "{=mm_settings_show_all_heroes_hint}When enabled, shows ALL eligible heroes regardless of whether you have met them in-game.")]
        public bool ShowAllHeroes { get; set; } = true;

        [SettingPropertyGroup("{=mm_settings_group_gameplay}Gameplay Features", GroupOrder = 4)]
        [SettingPropertyBool("{=mm_settings_enable_quick_marriage}Enable Quick Marriage", Order = 2, RequireRestart = false,
            HintText = "{=mm_settings_enable_quick_marriage_hint}When enabled, shows a 'Propose' button in the detail panel for instant marriage proposals.")]
        public bool EnableQuickMarriage { get; set; } = false;

        [SettingPropertyGroup("{=mm_settings_group_general}General", GroupOrder = 0)]
        [SettingPropertyBool("{=mm_settings_update_notice}Update Notice", Order = 9, RequireRestart = false,
            HintText = "{=mm_settings_update_notice_hint}Once per game start, asks alkeari.com which version of Matchmaker is newest and shows a message when a newer one is out. Sends nothing about you or your game.")]
        public bool UpdateNotice { get; set; } = true;
    }
}
