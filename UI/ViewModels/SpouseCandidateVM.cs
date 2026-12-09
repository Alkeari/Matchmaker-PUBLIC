using System;
using System.Collections.Generic;
using System.Linq;
using Matchmaker.Helpers;
using Matchmaker.Settings;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace Matchmaker.UI.ViewModels
{
    public class SpouseCandidateVM : ViewModel
    {
        private readonly Hero _hero;
        private readonly Hero _mainHero;
        private readonly Action? _closeUIAction;
        private readonly Action<SpouseCandidateVM>? _selectAction;

        // ── Backing fields ──────────────────────────────────────────────────

        private string _name = string.Empty;
        private string _clanName = string.Empty;
        private string _cultureName = string.Empty;
        private string _location = string.Empty;
        private string _marriageStatusText = string.Empty;
        private string _listSubtitleText = string.Empty;
        private string _detailSubtitleText = string.Empty;
        private string _traitsDisplayText = string.Empty;
        private string _genderIcon = string.Empty;
        private int _age;
        private int _compatibilityScore;
        private int _dowryCost;
        private int _relation;
        private int _stewardship;
        private int _medicine;
        private int _charm;
        private int _engineering;
        private int _leadership;
        private int _trade;
        private int _clanTier;
        private bool _isFemale;
        private bool _isMarried;
        private HintViewModel? _skillsHint;
        private HintViewModel? _traitsHint;
        private HintViewModel? _compatibilityHint;

        // Display toggles (snapshot from settings at construction)
        private bool _showAge;
        private bool _showClanName;
        private bool _showClanTier;
        private bool _showCulture;
        private bool _showLocation;
        private bool _showDowry;
        private bool _showCompatibility;
        private bool _showRelation;
        private bool _showSkills;
        private bool _showLeadership;
        private bool _showTrade;
        private bool _showTraits;
        private bool _showPropose;
        private bool _showMeet;

        public SpouseCandidateVM(Hero hero, Action? closeUIAction = null, Action<SpouseCandidateVM>? selectAction = null)
        {
            _hero = hero;
            _mainHero = Hero.MainHero;
            _closeUIAction = closeUIAction;
            _selectAction = selectAction;

            SnapshotSettings();
            CalculateAllValues();
        }

        public Hero Hero => _hero;

        // ── Core data properties ────────────────────────────────────────────

        [DataSourceProperty]
        public string Name
        {
            get => _name;
            set { if (value != _name) { _name = value; OnPropertyChangedWithValue(value, nameof(Name)); } }
        }

        [DataSourceProperty]
        public string ClanName
        {
            get => _clanName;
            set { if (value != _clanName) { _clanName = value; OnPropertyChangedWithValue(value, nameof(ClanName)); } }
        }

        [DataSourceProperty]
        public string CultureName
        {
            get => _cultureName;
            set { if (value != _cultureName) { _cultureName = value; OnPropertyChangedWithValue(value, nameof(CultureName)); } }
        }

        [DataSourceProperty]
        public string Location
        {
            get => _location;
            set { if (value != _location) { _location = value; OnPropertyChangedWithValue(value, nameof(Location)); } }
        }

        [DataSourceProperty]
        public string MarriageStatusText
        {
            get => _marriageStatusText;
            set { if (value != _marriageStatusText) { _marriageStatusText = value; OnPropertyChangedWithValue(value, nameof(MarriageStatusText)); } }
        }

        [DataSourceProperty]
        public string ListSubtitleText
        {
            get => _listSubtitleText;
            set { if (value != _listSubtitleText) { _listSubtitleText = value; OnPropertyChangedWithValue(value, nameof(ListSubtitleText)); } }
        }

        [DataSourceProperty]
        public string DetailSubtitleText
        {
            get => _detailSubtitleText;
            set { if (value != _detailSubtitleText) { _detailSubtitleText = value; OnPropertyChangedWithValue(value, nameof(DetailSubtitleText)); } }
        }

        [DataSourceProperty]
        public string TraitsDisplayText
        {
            get => _traitsDisplayText;
            set { if (value != _traitsDisplayText) { _traitsDisplayText = value; OnPropertyChangedWithValue(value, nameof(TraitsDisplayText)); } }
        }

        [DataSourceProperty]
        public string GenderIcon
        {
            get => _genderIcon;
            set { if (value != _genderIcon) { _genderIcon = value; OnPropertyChangedWithValue(value, nameof(GenderIcon)); } }
        }

        [DataSourceProperty]
        public int Age
        {
            get => _age;
            set { if (value != _age) { _age = value; OnPropertyChangedWithValue(value, nameof(Age)); } }
        }

        [DataSourceProperty]
        public int CompatibilityScore
        {
            get => _compatibilityScore;
            set { if (value != _compatibilityScore) { _compatibilityScore = value; OnPropertyChangedWithValue(value, nameof(CompatibilityScore)); } }
        }

        [DataSourceProperty]
        public int DowryCost
        {
            get => _dowryCost;
            set { if (value != _dowryCost) { _dowryCost = value; OnPropertyChangedWithValue(value, nameof(DowryCost)); } }
        }

        [DataSourceProperty]
        public int Relation
        {
            get => _relation;
            set { if (value != _relation) { _relation = value; OnPropertyChangedWithValue(value, nameof(Relation)); } }
        }

        [DataSourceProperty]
        public int Stewardship
        {
            get => _stewardship;
            set { if (value != _stewardship) { _stewardship = value; OnPropertyChangedWithValue(value, nameof(Stewardship)); } }
        }

        [DataSourceProperty]
        public int Medicine
        {
            get => _medicine;
            set { if (value != _medicine) { _medicine = value; OnPropertyChangedWithValue(value, nameof(Medicine)); } }
        }

        [DataSourceProperty]
        public int Charm
        {
            get => _charm;
            set { if (value != _charm) { _charm = value; OnPropertyChangedWithValue(value, nameof(Charm)); } }
        }

        [DataSourceProperty]
        public int Engineering
        {
            get => _engineering;
            set { if (value != _engineering) { _engineering = value; OnPropertyChangedWithValue(value, nameof(Engineering)); } }
        }

        [DataSourceProperty]
        public int Leadership
        {
            get => _leadership;
            set { if (value != _leadership) { _leadership = value; OnPropertyChangedWithValue(value, nameof(Leadership)); } }
        }

        [DataSourceProperty]
        public int Trade
        {
            get => _trade;
            set { if (value != _trade) { _trade = value; OnPropertyChangedWithValue(value, nameof(Trade)); } }
        }

        [DataSourceProperty]
        public int ClanTier
        {
            get => _clanTier;
            set { if (value != _clanTier) { _clanTier = value; OnPropertyChangedWithValue(value, nameof(ClanTier)); } }
        }

        [DataSourceProperty]
        public bool IsFemale
        {
            get => _isFemale;
            set { if (value != _isFemale) { _isFemale = value; OnPropertyChangedWithValue(value, nameof(IsFemale)); } }
        }

        [DataSourceProperty]
        public bool IsMarried
        {
            get => _isMarried;
            set { if (value != _isMarried) { _isMarried = value; OnPropertyChangedWithValue(value, nameof(IsMarried)); } }
        }

        // ── Hint view models ────────────────────────────────────────────────

        [DataSourceProperty]
        public HintViewModel? SkillsHint
        {
            get => _skillsHint;
            set { if (value != _skillsHint) { _skillsHint = value; OnPropertyChangedWithValue(value, nameof(SkillsHint)); } }
        }

        [DataSourceProperty]
        public HintViewModel? TraitsHint
        {
            get => _traitsHint;
            set { if (value != _traitsHint) { _traitsHint = value; OnPropertyChangedWithValue(value, nameof(TraitsHint)); } }
        }

        [DataSourceProperty]
        public HintViewModel? CompatibilityHint
        {
            get => _compatibilityHint;
            set { if (value != _compatibilityHint) { _compatibilityHint = value; OnPropertyChangedWithValue(value, nameof(CompatibilityHint)); } }
        }

        // ── Display toggle properties (snapshot from settings) ──────────────

        [DataSourceProperty]
        public bool ShowAge
        {
            get => _showAge;
            set { if (value != _showAge) { _showAge = value; OnPropertyChangedWithValue(value, nameof(ShowAge)); } }
        }

        [DataSourceProperty]
        public bool ShowClanName
        {
            get => _showClanName;
            set { if (value != _showClanName) { _showClanName = value; OnPropertyChangedWithValue(value, nameof(ShowClanName)); } }
        }

        [DataSourceProperty]
        public bool ShowClanTier
        {
            get => _showClanTier;
            set { if (value != _showClanTier) { _showClanTier = value; OnPropertyChangedWithValue(value, nameof(ShowClanTier)); } }
        }

        [DataSourceProperty]
        public bool ShowCulture
        {
            get => _showCulture;
            set { if (value != _showCulture) { _showCulture = value; OnPropertyChangedWithValue(value, nameof(ShowCulture)); } }
        }

        [DataSourceProperty]
        public bool ShowLocation
        {
            get => _showLocation;
            set { if (value != _showLocation) { _showLocation = value; OnPropertyChangedWithValue(value, nameof(ShowLocation)); } }
        }

        [DataSourceProperty]
        public bool ShowDowry
        {
            get => _showDowry;
            set { if (value != _showDowry) { _showDowry = value; OnPropertyChangedWithValue(value, nameof(ShowDowry)); } }
        }

        [DataSourceProperty]
        public bool ShowCompatibility
        {
            get => _showCompatibility;
            set { if (value != _showCompatibility) { _showCompatibility = value; OnPropertyChangedWithValue(value, nameof(ShowCompatibility)); } }
        }

        [DataSourceProperty]
        public bool ShowRelation
        {
            get => _showRelation;
            set { if (value != _showRelation) { _showRelation = value; OnPropertyChangedWithValue(value, nameof(ShowRelation)); } }
        }

        [DataSourceProperty]
        public bool ShowSkills
        {
            get => _showSkills;
            set { if (value != _showSkills) { _showSkills = value; OnPropertyChangedWithValue(value, nameof(ShowSkills)); } }
        }

        [DataSourceProperty]
        public bool ShowLeadership
        {
            get => _showLeadership;
            set { if (value != _showLeadership) { _showLeadership = value; OnPropertyChangedWithValue(value, nameof(ShowLeadership)); } }
        }

        [DataSourceProperty]
        public bool ShowTrade
        {
            get => _showTrade;
            set { if (value != _showTrade) { _showTrade = value; OnPropertyChangedWithValue(value, nameof(ShowTrade)); } }
        }

        [DataSourceProperty]
        public bool ShowTraits
        {
            get => _showTraits;
            set { if (value != _showTraits) { _showTraits = value; OnPropertyChangedWithValue(value, nameof(ShowTraits)); } }
        }

        [DataSourceProperty]
        public bool ShowPropose
        {
            get => _showPropose;
            set { if (value != _showPropose) { _showPropose = value; OnPropertyChangedWithValue(value, nameof(ShowPropose)); } }
        }

        [DataSourceProperty]
        public bool ShowMeet
        {
            get => _showMeet;
            set { if (value != _showMeet) { _showMeet = value; OnPropertyChangedWithValue(value, nameof(ShowMeet)); } }
        }

        // ── Formatted text for display ──────────────────────────────────────

        [DataSourceProperty] public string DowryText => $"{DowryCost:N0}";
        [DataSourceProperty] public string DowryLabelText => $"{new TextObject("{=mm_col_dowry}Dowry")}: {DowryCost:N0}";
        [DataSourceProperty] public string CompatibilityText => $"{CompatibilityScore}%";
        [DataSourceProperty] public string RelationText => Relation >= 0 ? $"+{Relation}" : Relation.ToString();
        [DataSourceProperty] public string AgeText => Age.ToString();
        [DataSourceProperty] public string StewardshipText => Stewardship.ToString();
        [DataSourceProperty] public string MedicineText => Medicine.ToString();
        [DataSourceProperty] public string CharmText => Charm.ToString();
        [DataSourceProperty] public string EngineeringText => Engineering.ToString();
        [DataSourceProperty] public string LeadershipText => Leadership.ToString();
        [DataSourceProperty] public string TradeText => Trade.ToString();
        [DataSourceProperty] public string ClanTierText => _hero.Clan == null ? "-" : $"T{ClanTier}"; // a clanless wanderer has no tier, so the tile shows none
        // Skill label properties (bound in XML to avoid inline {=id} syntax)
        [DataSourceProperty] public string LabelStewardship => new TextObject("{=mm_sort_stewardship}Stewardship").ToString();
        [DataSourceProperty] public string LabelMedicine    => new TextObject("{=mm_sort_medicine}Medicine").ToString();
        [DataSourceProperty] public string LabelCharm       => new TextObject("{=mm_sort_charm}Charm").ToString();
        [DataSourceProperty] public string LabelEngineering => new TextObject("{=mm_sort_engineering}Engineering").ToString();
        [DataSourceProperty] public string LabelLeadership  => new TextObject("{=mm_sort_leadership}Leadership").ToString();
        [DataSourceProperty] public string LabelTrade       => new TextObject("{=mm_sort_trade}Trade").ToString();

        [DataSourceProperty] public string LabelCompatibility => new TextObject("{=mm_stat_compatibility}Compatibility").ToString();
        [DataSourceProperty] public string LabelRelation      => new TextObject("{=mm_stat_relation}Relation").ToString();
        [DataSourceProperty] public string LabelEstDowry      => new TextObject("{=mm_stat_dowry}Est. Dowry").ToString();
        [DataSourceProperty] public string LabelClanTier      => new TextObject("{=mm_stat_clan_tier}Clan Tier").ToString();

        private bool _isSelected;
        /// <summary>True while this candidate fills the detail pane; marks its row with the gold edge.</summary>
        [DataSourceProperty]
        public bool IsSelected
        {
            get => _isSelected;
            set { if (value != _isSelected) { _isSelected = value; OnPropertyChangedWithValue(value, nameof(IsSelected)); } }
        }
        [DataSourceProperty] public string ProposeText => new TextObject("{=mm_button_propose}Propose").ToString();
        [DataSourceProperty] public string MeetText => new TextObject("{=mm_button_meet}View Encyclopedia").ToString();
        [DataSourceProperty] public string SkillsSectionTitle => new TextObject("{=mm_detail_skills}SKILLS").ToString();
        [DataSourceProperty] public string TraitsSectionTitle => new TextObject("{=mm_detail_traits}PERSONALITY TRAITS").ToString();

        // Color-coded rich text
        [DataSourceProperty]
        public string RelationColoredText
        {
            get
            {
                string color = Relation switch
                {
                    >= 50  => AlkeariPalette.SuccessOliveGold,
                    >= 0   => AlkeariPalette.SoftChampagne,
                    _      => AlkeariPalette.AlertAmber
                };
                string text = Relation >= 0 ? $"+{Relation}" : Relation.ToString();
                return $"<a style=\"color:{color}\">{text}</a>";
            }
        }

        [DataSourceProperty]
        public string CompatibilityColoredText
        {
            get
            {
                string color = CompatibilityScore switch
                {
                    >= 75 => AlkeariPalette.SuccessOliveGold,
                    >= 50 => AlkeariPalette.SoftChampagne,
                    _     => AlkeariPalette.AlertAmber
                };
                return $"<a style=\"color:{color}\">{CompatibilityScore}%</a>";
            }
        }

        // ── Initialization ──────────────────────────────────────────────────

        private void SnapshotSettings()
        {
            var s = MatchmakerOptions.Current;
            ShowAge           = s?.ShowAge ?? true;
            ShowClanName      = s?.ShowClanName ?? true;
            ShowClanTier      = s?.ShowClanTier ?? true;
            ShowCulture       = s?.ShowCulture ?? true;
            ShowLocation      = s?.ShowLocation ?? true;
            ShowDowry         = s?.ShowDowryCost ?? true;
            ShowCompatibility = s?.ShowCompatibilityScore ?? true;
            ShowRelation      = s?.ShowRelation ?? true;
            ShowSkills        = s?.ShowSkills ?? true;
            ShowLeadership    = s?.ShowLeadership ?? true;
            ShowTrade         = s?.ShowTrade ?? false;
            ShowTraits        = s?.ShowTraits ?? true;
            ShowPropose       = s?.EnableQuickMarriage ?? false;
            ShowMeet          = s?.EnableMeetFeature ?? true;
        }

        private void CalculateAllValues()
        {
            Name        = _hero.Name?.ToString() ?? Loc("{=mm_label_unknown}Unknown");
            ClanName    = _hero.Clan?.Name?.ToString() ?? Loc("{=mm_label_no_clan}No Clan");
            CultureName = _hero.Culture?.Name?.ToString() ?? Loc("{=mm_label_unknown}Unknown");
            Age         = (int)_hero.Age;
            IsFemale    = _hero.IsFemale;
            GenderIcon  = _hero.IsFemale ? "♀" : "♂";
            ClanTier    = _hero.Clan?.Tier ?? 0;
            Location    = ResolveLocation();

            // Marriage status
            IsMarried = _hero.Spouse != null;
            if (IsMarried)
            {
                var statusText = new TextObject("{=mm_label_married_to}Married to {SPOUSE}");
                statusText.SetTextVariable("SPOUSE", _hero.Spouse!.Name?.ToString() ?? "?");
                MarriageStatusText = statusText.ToString();
            }
            else
            {
                MarriageStatusText = Loc("{=mm_label_unmarried}Unmarried");
            }

            // Compact list subtitle: "Culture · Age X · TY Clan"
            var parts = new List<string>();
            if (ShowCulture && !string.IsNullOrEmpty(CultureName)) parts.Add(CultureName);
            if (ShowAge) parts.Add($"{Loc("{=mm_col_age}Age")} {Age}");
            if (ShowClanTier) parts.Add(_hero.Clan == null ? Loc("{=mm_label_no_clan}No Clan") : $"T{ClanTier} {Loc("{=mm_label_clan}Clan")}");
            ListSubtitleText = string.Join(" · ", parts);

            // Detail subtitle: "Clan Name (Tier X)"
            DetailSubtitleText = ClanTier > 0
                ? $"{ClanName} ({Loc("{=mm_col_tier}Tier")} {ClanTier})"
                : ClanName;

            // Skills
            Stewardship = _hero.GetSkillValue(DefaultSkills.Steward);
            Medicine    = _hero.GetSkillValue(DefaultSkills.Medicine);
            Charm       = _hero.GetSkillValue(DefaultSkills.Charm);
            Engineering = _hero.GetSkillValue(DefaultSkills.Engineering);
            Leadership  = _hero.GetSkillValue(DefaultSkills.Leadership);
            Trade       = _hero.GetSkillValue(DefaultSkills.Trade);

            // Relation
            Relation = _mainHero.GetRelation(_hero);

            // Computed scores
            CompatibilityScore = CalculateCompatibility();
            DowryCost = EstimateDowry();

            // Traits display text
            BuildTraitsText();

            // Tooltips
            BuildHints();
        }

        // ── Location resolution ─────────────────────────────────────────────

        private string ResolveLocation()
        {
            try
            {
                if (_hero.CurrentSettlement != null)
                    return _hero.CurrentSettlement.Name?.ToString() ?? Loc("{=mm_label_unknown}Unknown");

                if (_hero.PartyBelongedTo != null)
                {
                    if (_hero.PartyBelongedTo.CurrentSettlement != null)
                        return _hero.PartyBelongedTo.CurrentSettlement.Name?.ToString() ?? Loc("{=mm_label_unknown}Unknown");
                    return Loc("{=mm_label_traveling}Traveling");
                }

                if (_hero.Clan?.HomeSettlement != null)
                {
                    var text = new TextObject("{=mm_label_home}Home ({SETTLEMENT})");
                    text.SetTextVariable("SETTLEMENT", _hero.Clan.HomeSettlement.Name?.ToString() ?? "");
                    return text.ToString();
                }
            }
            catch (Exception ex)
            {
                MmLog.Error("Reading the location of " + (_hero.Name?.ToString() ?? "?"), ex);
            }

            return Loc("{=mm_label_unknown}Unknown");
        }

        // ── Compatibility score ─────────────────────────────────────────────

        private int CalculateCompatibility()
        {
            int score = 50;

            foreach (var trait in DefaultTraits.Personality)
            {
                int mainLevel = _mainHero.GetTraitLevel(trait);
                int heroLevel = _hero.GetTraitLevel(trait);

                if (mainLevel > 0 && heroLevel > 0)       score += 10;
                else if (mainLevel < 0 && heroLevel < 0)   score += 5;
                else if ((mainLevel > 0 && heroLevel < 0)
                      || (mainLevel < 0 && heroLevel > 0)) score -= 10;
            }

            // Relation influence (up to +/- 15)
            score += Math.Min(Math.Max(Relation / 5, -15), 15);

            return Math.Min(Math.Max(score, 0), 100);
        }

        // ── Dowry estimation ────────────────────────────────────────────────

        private int EstimateDowry()
        {
            try
            {
                // A clan leader brings her clan with her and pays or takes no dowry.
                if (_hero.Clan != null && _hero.Clan.Leader == _hero) return 0;
                int baseDowry = (_hero.Clan?.Tier ?? 1) * 5000;
                int skillBonus = (Stewardship + Medicine + Charm) * 10;
                int traitBonus = 0;
                foreach (var trait in DefaultTraits.Personality)
                    traitBonus += Math.Abs(_hero.GetTraitLevel(trait)) * 500;

                return baseDowry + skillBonus + traitBonus;
            }
            catch (Exception ex)
            {
                MmLog.Error("Estimating the dowry of " + (_hero.Name?.ToString() ?? "?"), ex);
                return (_hero.Clan?.Tier ?? 1) * 10000;
            }
        }

        // ── Traits display text ─────────────────────────────────────────────

        private void BuildTraitsText()
        {
            var parts = new List<string>();
            foreach (var trait in DefaultTraits.Personality)
            {
                int level = _hero.GetTraitLevel(trait);
                if (level == 0) continue;
                string sign = level > 0 ? $"+{level}" : level.ToString();
                parts.Add($"{trait.Name}: {sign}");
            }
            TraitsDisplayText = parts.Count > 0
                ? string.Join("  |  ", parts)
                : Loc("{=mm_label_no_traits}No notable traits");
        }

        // ── Tooltip construction ────────────────────────────────────────────

        private void BuildHints()
        {
            var skillsText = new TextObject(
                "{=mm_skills_tooltip}Stewardship: {STEWARDSHIP}\nMedicine: {MEDICINE}\nCharm: {CHARM}\nEngineering: {ENGINEERING}\nLeadership: {LEADERSHIP}\nTrade: {TRADE}");
            skillsText.SetTextVariable("STEWARDSHIP", Stewardship);
            skillsText.SetTextVariable("MEDICINE", Medicine);
            skillsText.SetTextVariable("CHARM", Charm);
            skillsText.SetTextVariable("ENGINEERING", Engineering);
            skillsText.SetTextVariable("LEADERSHIP", Leadership);
            skillsText.SetTextVariable("TRADE", Trade);
            SkillsHint = new HintViewModel(skillsText);

            var sb = new System.Text.StringBuilder();
            sb.AppendLine(Loc("{=mm_traits_header}Personality Traits:"));
            foreach (var trait in DefaultTraits.Personality)
            {
                int level = _hero.GetTraitLevel(trait);
                if (level == 0) continue;
                string sign = level > 0 ? $"+{level}" : level.ToString();
                sb.AppendLine($"  {trait.Name}: {sign}");
            }
            TraitsHint = new HintViewModel(new TextObject("{=!}" + sb));

            var compText = new TextObject(
                "{=mm_compatibility_tooltip}Romance Compatibility: {SCORE}%\n\nBased on matching personality traits and relation. Higher is better.");
            compText.SetTextVariable("SCORE", CompatibilityScore);
            CompatibilityHint = new HintViewModel(compText);
        }

        // ── Actions ─────────────────────────────────────────────────────────

        public void ExecuteSelect() => _selectAction?.Invoke(this);

        public void ExecuteMeet()
        {
            if (!(MatchmakerOptions.Current?.EnableMeetFeature ?? true)) return;
            Campaign.Current?.EncyclopediaManager?.GoToLink(_hero.EncyclopediaLink);
        }

        public void ExecutePropose()
        {
            var settings = MatchmakerOptions.Current;
            if (settings == null || !settings.EnableQuickMarriage) return;
            MmLog.Info("Proposal opened for " + (_hero.Name?.ToString() ?? "?"));

            // The active marriage model is the rule book (vanilla, or a spouse mod such as Spouses Reforged).
            // MarriageAction does nothing for a couple it refuses, so Matchmaker never offers to wed one.
            var model = Campaign.Current?.Models?.MarriageModel;
            if (model != null && !model.IsCoupleSuitableForMarriage(_mainHero, _hero))
            {
                Msg(RefusalReason(), Color.ConvertStringToColor(AlkeariPalette.AlertAmber + "FF"));
                MmLog.Info("Proposal refused by the marriage rules for " + (_hero.Name?.ToString() ?? "?"));
                return;
            }

            int gold = _mainHero.Gold;
            int dowry = _hero.Clan?.Leader == _hero ? 0 : DowryCost;
            if (gold < dowry)
            {
                var text = new TextObject("{=mm_propose_cant_afford}You cannot afford the dowry of {DOWRY} gold. You only have {GOLD} gold.");
                text.SetTextVariable("DOWRY", dowry);
                text.SetTextVariable("GOLD", gold);
                Msg(text.ToString(), Color.ConvertStringToColor(AlkeariPalette.AlertAmber + "FF"));
                return;
            }

            var body = new TextObject("{=mm_propose_confirm}Do you wish to marry {CANDIDATE_NAME}?\n\nDowry Cost: {DOWRY} gold\nYour Gold: {GOLD} gold");
            body.SetTextVariable("CANDIDATE_NAME", _hero.Name?.ToString() ?? "?");
            body.SetTextVariable("DOWRY", dowry);
            body.SetTextVariable("GOLD", gold);
            string bodyStr = body.ToString();

            if (_hero.Clan != null && _hero.Clan.Leader == _hero)
            {
                var lead = new TextObject("{=mm_propose_warn_candidate_leads}\n\nNote: {CANDIDATE} leads {CLAN}. Your spouse mod decides what happens to that clan, and no dowry is paid.");
                lead.SetTextVariable("CANDIDATE", _hero.Name?.ToString() ?? "?");
                lead.SetTextVariable("CLAN", _hero.Clan.Name?.ToString() ?? "?");
                bodyStr += lead.ToString();
            }
            if (_mainHero.Spouse != null)
            {
                var warn = new TextObject("{=mm_propose_warn_player_married}\n\nNote: You are currently married to {SPOUSE}.");
                warn.SetTextVariable("SPOUSE", _mainHero.Spouse.Name?.ToString() ?? "?");
                bodyStr += warn.ToString();
            }
            if (_hero.Spouse != null)
            {
                var warn = new TextObject("{=mm_propose_warn_candidate_married}\n\nWarning: {CANDIDATE} is currently married to {SPOUSE}.");
                warn.SetTextVariable("CANDIDATE", _hero.Name?.ToString() ?? "?");
                warn.SetTextVariable("SPOUSE", _hero.Spouse.Name?.ToString() ?? "?");
                bodyStr += warn.ToString();
            }

            InformationManager.ShowInquiry(
                new InquiryData(
                    Loc("{=mm_propose_title}Marriage Proposal"),
                    bodyStr,
                    true, true,
                    Loc("{=mm_propose_yes}Propose"),
                    Loc("{=mm_propose_no}Cancel"),
                    OnMarriageConfirmed,
                    null),
                true);
        }

        private void OnMarriageConfirmed()
        {
            try
            {
                var recipient = _hero.Clan?.Leader ?? _hero;
                // A clan leader marrying in brings her own clan along (as the spouse mod decides), so no dowry is paid.
                bool candidateLeads = _hero.Clan?.Leader == _hero;
                // A romance left at Marriage by an earlier, ended marriage is not proof of this one.
                _wasMarriageLevel = SafeLevelIsMarriage();
                _wasInPlayerClan = _hero.Clan != null && _hero.Clan == _mainHero.Clan;
                MarriageAction.Apply(_mainHero, _hero, true);
                // The game (or a spouse mod) may still refuse the couple inside MarriageAction, which then
                // returns without a word. Only a marriage that really happened costs the dowry or says so.
                if (!IsMarriedNow())
                {
                    MmLog.Info("Marriage to " + (_hero.Name?.ToString() ?? "?") + " did not take place; no dowry taken");
                    Msg(RefusalReason(), Color.ConvertStringToColor(AlkeariPalette.AlertAmber + "FF"));
                    return;
                }
                if (!candidateLeads && recipient != _mainHero && DowryCost > 0)
                    GiveGoldAction.ApplyBetweenCharacters(_mainHero, recipient, DowryCost, true);
                MmLog.Info("Married " + (_hero.Name?.ToString() ?? "?") + " for a dowry of " + DowryCost + " gold");

                var success = new TextObject("{=mm_propose_success}You are now married to {SPOUSE_NAME}!");
                success.SetTextVariable("SPOUSE_NAME", _hero.Name?.ToString() ?? "?");
                Msg(success.ToString(), Color.ConvertStringToColor(AlkeariPalette.SuccessOliveGold + "FF"));

                _closeUIAction?.Invoke();
            }
            catch (Exception ex)
            {
                MmLog.Error("Marriage to " + (_hero.Name?.ToString() ?? "?"), ex);
                var err = new TextObject("{=mm_propose_error}Marriage failed: {ERROR}");
                err.SetTextVariable("ERROR", ex.Message);
                Msg(err.ToString(), Color.ConvertStringToColor(AlkeariPalette.AlertAmber + "FF"));
            }
        }

        // ── Marriage checks ─────────────────────────────────────────────────

        /// <summary>True once the game records the couple as married. A spouse mod may keep the new
        /// spouse out of Hero.Spouse (a secondary wife), so the romance level is the shared signal.</summary>
        private bool IsMarriedNow()
        {
            if (_hero.Spouse == _mainHero || _mainHero.Spouse == _hero) return true;
            if (!_wasMarriageLevel) return SafeLevelIsMarriage();
            // An old Marriage level proves nothing, but a held spouse a polygamy mod keeps out of Hero.Spouse
            // still joins the player's clan, which a refused marriage never does.
            return SafeLevelIsMarriage() && !_wasInPlayerClan && _hero.Clan == _mainHero.Clan;
        }

        private bool _wasMarriageLevel;
        private bool _wasInPlayerClan;

        private bool SafeLevelIsMarriage()
        {
            try { return Romance.GetRomanticLevel(_mainHero, _hero) == Romance.RomanceLevelEnum.Marriage; }
            catch (Exception ex) { MmLog.Error("Reading the romance level", ex); return false; }
        }

        private string RefusalReason()
        {
            TextObject text;
            if (_mainHero.Clan?.Leader == _mainHero && _hero.Clan != null && _hero.Clan.Leader == _hero)
                text = new TextObject("{=mm_propose_refused_leaders}You and {CANDIDATE} both lead a clan. The game does not let two clan leaders marry. A spouse mod that allows it, such as Spouses Reforged, is needed.");
            else
                text = new TextObject("{=mm_propose_refused}The marriage rules do not allow you to marry {CANDIDATE}. No dowry was paid.");
            text.SetTextVariable("CANDIDATE", _hero.Name?.ToString() ?? "?");
            return text.ToString();
        }

        // ── Cleanup ─────────────────────────────────────────────────────────

        public override void OnFinalize()
        {
            base.OnFinalize();
        }

        // ── Helpers ─────────────────────────────────────────────────────────

        private static string Loc(string idAndFallback) => new TextObject(idAndFallback).ToString();

        private static void Msg(string text, Color color)
            => InformationManager.DisplayMessage(new InformationMessage(text, color));
    }
}
