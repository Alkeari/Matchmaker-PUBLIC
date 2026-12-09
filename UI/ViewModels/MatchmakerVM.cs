using System;
using System.Collections.Generic;
using System.Linq;
using Matchmaker.Helpers;
using Matchmaker.Models;
using Matchmaker.Settings;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace Matchmaker.UI.ViewModels
{
    public class MatchmakerVM : ViewModel
    {
        private readonly Action _closeAction;
        private MBBindingList<SpouseCandidateVM> _candidates;
        private MBBindingList<SpouseCandidateVM> _filteredCandidates;
        private SpouseCandidateVM? _selectedCandidate;
        private string _searchText = string.Empty;
        private string _titleText = string.Empty;
        private string _candidateCountText = string.Empty;
        private int _selectedSortIndex;
        private bool _sortAscending = true;
        private bool _isLoading;
        private string _playerName = string.Empty;
        private int _playerAge;
        private string _playerClanName = string.Empty;

        // In-panel filters
        // 0 = Unmarried Only, 1 = All, 2 = Married Only
        private int _filterMarriedMode;
        // 0 = Any, 1 = Positive (>0), 2 = Friendly (50+)
        private int _filterRelationMode;

        public MatchmakerVM(Action closeAction)
        {
            _closeAction = closeAction;
            _candidates = new MBBindingList<SpouseCandidateVM>();
            _filteredCandidates = new MBBindingList<SpouseCandidateVM>();
            _titleText = new TextObject("{=mm_title}Matchmaker").ToString();

            var s = MatchmakerOptions.Current;
            _filterMarriedMode = (s?.ExcludeMarriedHeroes ?? true) ? 0 : 1;
            _filterRelationMode = 0;

            LoadPlayerInfo();
            RefreshCandidates();
        }

        // ── Selected candidate (drives right pane) ──────────────────────────

        [DataSourceProperty]
        public SpouseCandidateVM? SelectedCandidate
        {
            get => _selectedCandidate;
            set
            {
                if (value != _selectedCandidate)
                {
                    if (_selectedCandidate != null) _selectedCandidate.IsSelected = false;
                    _selectedCandidate = value;
                    if (value != null) value.IsSelected = true;
                    OnPropertyChangedWithValue(value, nameof(SelectedCandidate));
                    OnPropertyChanged(nameof(HasSelectedCandidate));
                    OnPropertyChanged(nameof(HasNoSelectedCandidate));
                }
            }
        }

        [DataSourceProperty] public bool HasSelectedCandidate => _selectedCandidate != null;
        [DataSourceProperty] public bool HasNoSelectedCandidate => _selectedCandidate == null;

        // ── Bound collections ───────────────────────────────────────────────

        [DataSourceProperty]
        public MBBindingList<SpouseCandidateVM> Candidates
        {
            get => _candidates;
            set { if (value != _candidates) { _candidates = value; OnPropertyChangedWithValue(value, nameof(Candidates)); } }
        }

        [DataSourceProperty]
        public MBBindingList<SpouseCandidateVM> FilteredCandidates
        {
            get => _filteredCandidates;
            set { if (value != _filteredCandidates) { _filteredCandidates = value; OnPropertyChangedWithValue(value, nameof(FilteredCandidates)); } }
        }

        // ── Search & sort state ─────────────────────────────────────────────

        [DataSourceProperty]
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (value != _searchText)
                {
                    _searchText = value;
                    OnPropertyChangedWithValue(value, nameof(SearchText));
                    ApplyFilters();
                }
            }
        }

        [DataSourceProperty]
        public int SelectedSortIndex
        {
            get => _selectedSortIndex;
            set
            {
                if (value != _selectedSortIndex)
                {
                    _selectedSortIndex = value;
                    OnPropertyChangedWithValue(value, nameof(SelectedSortIndex));
                    OnPropertyChanged(nameof(SortSkillText));
                    ApplyFilters();
                }
            }
        }

        [DataSourceProperty]
        public bool SortAscending
        {
            get => _sortAscending;
            set
            {
                if (value != _sortAscending)
                {
                    _sortAscending = value;
                    OnPropertyChangedWithValue(value, nameof(SortAscending));
                    OnPropertyChanged(nameof(SortDirectionText));
                    ApplyFilters();
                }
            }
        }

        [DataSourceProperty] public string SortDirectionText => SortAscending ? "▲" : "▼";

        [DataSourceProperty]
        public bool IsLoading
        {
            get => _isLoading;
            set { if (value != _isLoading) { _isLoading = value; OnPropertyChangedWithValue(value, nameof(IsLoading)); } }
        }

        // ── In-panel filter state ───────────────────────────────────────────

        [DataSourceProperty]
        public string FilterMarriedModeText => _filterMarriedMode switch
        {
            0 => new TextObject("{=mm_filter_unmarried_only}Unmarried Only").ToString(),
            1 => new TextObject("{=mm_filter_all}Show All").ToString(),
            2 => new TextObject("{=mm_filter_married_only}Married Only").ToString(),
            _ => new TextObject("{=mm_filter_unmarried_only}Unmarried Only").ToString()
        };

        [DataSourceProperty]
        public string FilterRelationModeText => _filterRelationMode switch
        {
            0 => new TextObject("{=mm_filter_any_relation}Any Relation").ToString(),
            1 => new TextObject("{=mm_filter_positive_relation}Positive Only").ToString(),
            2 => new TextObject("{=mm_filter_friendly_relation}Friendly (50+)").ToString(),
            _ => new TextObject("{=mm_filter_any_relation}Any Relation").ToString()
        };

        // ── Header info ─────────────────────────────────────────────────────

        [DataSourceProperty]
        public string TitleText
        {
            get => _titleText;
            set { if (value != _titleText) { _titleText = value; OnPropertyChangedWithValue(value, nameof(TitleText)); } }
        }

        [DataSourceProperty]
        public string CandidateCountText
        {
            get => _candidateCountText;
            set { if (value != _candidateCountText) { _candidateCountText = value; OnPropertyChangedWithValue(value, nameof(CandidateCountText)); } }
        }

        [DataSourceProperty]
        public string PlayerName
        {
            get => _playerName;
            set { if (value != _playerName) { _playerName = value; OnPropertyChangedWithValue(value, nameof(PlayerName)); } }
        }

        [DataSourceProperty]
        public int PlayerAge
        {
            get => _playerAge;
            set { if (value != _playerAge) { _playerAge = value; OnPropertyChangedWithValue(value, nameof(PlayerAge)); } }
        }

        [DataSourceProperty]
        public string PlayerClanName
        {
            get => _playerClanName;
            set { if (value != _playerClanName) { _playerClanName = value; OnPropertyChangedWithValue(value, nameof(PlayerClanName)); } }
        }

        // ── Localized button/UI text ────────────────────────────────────────

        [DataSourceProperty] public string SortNameText          => new TextObject("{=mm_sort_name}Name").ToString();
        [DataSourceProperty] public string SortAgeText           => new TextObject("{=mm_sort_age}Age").ToString();
        [DataSourceProperty] public string SortRelationText      => new TextObject("{=mm_sort_relation}Rel").ToString();
        [DataSourceProperty] public string SortCompatibilityText => new TextObject("{=mm_sort_compatibility}Cmp").ToString();
        [DataSourceProperty] public string SortDowryText         => new TextObject("{=mm_sort_dowry}Dowry").ToString();
        [DataSourceProperty] public string SortClanTierText      => new TextObject("{=mm_sort_clan_tier}Tier").ToString();
        [DataSourceProperty] public string SortStewardshipText   => new TextObject("{=mm_sort_stewardship}Stew").ToString();
        [DataSourceProperty] public string SortMedicineText      => new TextObject("{=mm_sort_medicine}Med").ToString();
        [DataSourceProperty] public string SortCharmText         => new TextObject("{=mm_sort_charm}Charm").ToString();
        [DataSourceProperty] public string SortLeadershipText    => new TextObject("{=mm_sort_leadership}Lead").ToString();
        [DataSourceProperty] public string SortTradeText         => new TextObject("{=mm_sort_trade}Trade").ToString();

        private static readonly SortOption[] SkillSorts =
            { SortOption.Stewardship, SortOption.Medicine, SortOption.Charm, SortOption.Leadership, SortOption.Trade };

        [DataSourceProperty]
        public string SortSkillText => (SortOption)SelectedSortIndex switch
        {
            SortOption.Stewardship => SortStewardshipText,
            SortOption.Medicine    => SortMedicineText,
            SortOption.Charm       => SortCharmText,
            SortOption.Leadership  => SortLeadershipText,
            SortOption.Trade       => SortTradeText,
            _                      => new TextObject("{=mm_sort_skill}Skill").ToString()
        };
        [DataSourceProperty] public string RefreshText           => new TextObject("{=mm_button_refresh}Refresh").ToString();
        [DataSourceProperty] public string EmptyDetailText       => new TextObject("{=mm_detail_empty}Select a candidate from the list to view their profile.").ToString();

        // ── Data loading ────────────────────────────────────────────────────

        private void LoadPlayerInfo()
        {
            var main = Hero.MainHero;
            if (main == null) return;

            PlayerName = main.Name?.ToString() ?? new TextObject("{=mm_label_player_default}Player").ToString();
            PlayerAge = (int)main.Age;
            PlayerClanName = main.Clan?.Name?.ToString() ?? new TextObject("{=mm_label_no_clan}No Clan").ToString();
        }

        public void RefreshCandidates()
        {
            IsLoading = true;
            try
            {
                SelectedCandidate = null;
                foreach (var c in _candidates)
                    c.OnFinalize();
                _candidates.Clear();

                var settings = MatchmakerOptions.Current;
                var main = Hero.MainHero;
                if (main == null || settings == null)
                    return;

                foreach (var hero in GetEligibleCandidates(main, settings))
                    _candidates.Add(new SpouseCandidateVM(hero, _closeAction, vm => SelectedCandidate = vm));

                ApplyFilters();
                MmLog.Info("Candidate list built: " + _candidates.Count + " eligible");
            }
            finally
            {
                IsLoading = false;
            }
        }

        // ── Eligibility filtering (MCM settings as hard filters) ────────────

        private static bool RulesAllow(Hero main, Hero hero)
        {
            try { return Campaign.Current?.Models?.MarriageModel?.IsCoupleSuitableForMarriage(main, hero) ?? false; }
            catch (Exception ex) { MmLog.Error("Marriage rule check for " + (hero.Name?.ToString() ?? "?"), ex); return false; }
        }

        private static IEnumerable<Hero> GetEligibleCandidates(Hero main, IMatchmakerOptions settings)
        {
            int minAge = Math.Min(settings.MinimumAge, settings.MaximumAge);
            int maxAge = Math.Max(settings.MinimumAge, settings.MaximumAge);

            foreach (var hero in Hero.AllAliveHeroes.ToList())
            {
                if (hero == main)                               continue;
                if (hero.IsDead || hero.IsDisabled)             continue;
                if (hero.IsChild)                               continue;
                if (hero.IsFugitive)                            continue;

                int age = (int)hero.Age;
                if (age < minAge || age > maxAge)               continue;

                // A mod whose marriage model allows same-sex couples (Marry Anyone, Bannerlord Cheats) is followed here too.
                if (!settings.AllowSameSexCandidates && hero.IsFemale == main.IsFemale
                    && !(Campaign.Current?.Models?.MarriageModel?.IsCoupleSuitableForMarriage(main, hero) ?? false))
                    continue;

                // A spouse mod that lets clan leaders or wanderers marry (Spouses Reforged, Marry Anyone)
                // is followed: these filters hide only heroes the active marriage rules refuse.
                if (settings.ExcludeClanLeaders && hero.Clan?.Leader == hero && !RulesAllow(main, hero))
                    continue;

                if (settings.ExcludeWanderers && hero.IsWanderer && !RulesAllow(main, hero))
                    continue;

                if (settings.ExcludePlayerFaction && (hero.Clan == main.Clan || IsCloseFamily(hero, main)))
                    continue;

                if (settings.ExcludePrisoners && hero.IsPrisoner)
                    continue;

                if (!settings.ShowAllHeroes && !hero.IsKnownToPlayer)
                    continue;

                // Skill minimum hard filters
                if (settings.MinStewardship > 0 && hero.GetSkillValue(DefaultSkills.Steward) < settings.MinStewardship)
                    continue;
                if (settings.MinMedicine > 0 && hero.GetSkillValue(DefaultSkills.Medicine) < settings.MinMedicine)
                    continue;
                if (settings.MinCharm > 0 && hero.GetSkillValue(DefaultSkills.Charm) < settings.MinCharm)
                    continue;
                if (settings.MinLeadership > 0 && hero.GetSkillValue(DefaultSkills.Leadership) < settings.MinLeadership)
                    continue;

                // Relation minimum hard filter
                if (settings.MinimumRelation > -100 && main.GetRelation(hero) < settings.MinimumRelation)
                    continue;

                yield return hero;
            }
        }

        private static bool IsCloseFamily(Hero a, Hero b)
        {
            if (a.Father == b || a.Mother == b || b.Father == a || b.Mother == a) return true;
            if (a.Children?.Contains(b) == true || b.Children?.Contains(a) == true) return true;
            if (a.Father != null && a.Father == b.Father) return true;
            if (a.Mother != null && a.Mother == b.Mother) return true;
            return false;
        }

        // ── Search / sort / in-panel filter pipeline ─────────────────────────

        private void ApplyFilters()
        {
            _filteredCandidates.Clear();

            var result = _candidates.AsEnumerable();

            // Text search
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var q = SearchText.ToLowerInvariant();
                result = result.Where(c =>
                    c.Name.ToLowerInvariant().Contains(q) ||
                    c.ClanName.ToLowerInvariant().Contains(q) ||
                    c.CultureName.ToLowerInvariant().Contains(q) ||
                    c.Location.ToLowerInvariant().Contains(q));
            }

            // Married mode filter
            result = _filterMarriedMode switch
            {
                0 => result.Where(c => !c.IsMarried),
                2 => result.Where(c => c.IsMarried),
                _ => result
            };

            // Relation mode filter
            result = _filterRelationMode switch
            {
                1 => result.Where(c => c.Relation > 0),
                2 => result.Where(c => c.Relation >= 50),
                _ => result
            };

            result = ApplySorting(result, (SortOption)SelectedSortIndex, SortAscending);

            foreach (var c in result)
                _filteredCandidates.Add(c);

            var countKey = _filteredCandidates.Count == 1
                ? "{=mm_candidate_count_singular}{COUNT} candidate found"
                : "{=mm_candidate_count_plural}{COUNT} candidates found";
            var countText = new TextObject(countKey);
            countText.SetTextVariable("COUNT", _filteredCandidates.Count);
            CandidateCountText = countText.ToString();

            // Clear selected if it's no longer in the filtered list
            if (_selectedCandidate != null && !_filteredCandidates.Contains(_selectedCandidate))
                SelectedCandidate = null;
        }

        private static IEnumerable<SpouseCandidateVM> ApplySorting(
            IEnumerable<SpouseCandidateVM> src, SortOption option, bool asc)
        {
            return option switch
            {
                SortOption.Name          => asc ? src.OrderBy(c => c.Name)               : src.OrderByDescending(c => c.Name),
                SortOption.Age           => asc ? src.OrderBy(c => c.Age)                : src.OrderByDescending(c => c.Age),
                SortOption.Relation      => asc ? src.OrderBy(c => c.Relation)           : src.OrderByDescending(c => c.Relation),
                SortOption.Compatibility => asc ? src.OrderBy(c => c.CompatibilityScore) : src.OrderByDescending(c => c.CompatibilityScore),
                SortOption.Dowry         => asc ? src.OrderBy(c => c.DowryCost)          : src.OrderByDescending(c => c.DowryCost),
                SortOption.ClanTier      => asc ? src.OrderBy(c => c.ClanTier)           : src.OrderByDescending(c => c.ClanTier),
                SortOption.Stewardship   => asc ? src.OrderBy(c => c.Stewardship)        : src.OrderByDescending(c => c.Stewardship),
                SortOption.Medicine      => asc ? src.OrderBy(c => c.Medicine)            : src.OrderByDescending(c => c.Medicine),
                SortOption.Charm         => asc ? src.OrderBy(c => c.Charm)              : src.OrderByDescending(c => c.Charm),
                SortOption.Leadership    => asc ? src.OrderBy(c => c.Leadership)          : src.OrderByDescending(c => c.Leadership),
                SortOption.Trade         => asc ? src.OrderBy(c => c.Trade)              : src.OrderByDescending(c => c.Trade),
                _                        => src
            };
        }

        // ── Commands bound from XML ─────────────────────────────────────────

        public void ExecuteClose()   => _closeAction?.Invoke();
        public void ExecuteRefresh() => RefreshCandidates();
        public void ExecuteToggleSortDirection() => SortAscending = !SortAscending;

        public void ExecuteCycleMarriedFilter()
        {
            _filterMarriedMode = (_filterMarriedMode + 1) % 3;
            OnPropertyChanged(nameof(FilterMarriedModeText));
            ApplyFilters();
        }

        public void ExecuteCycleRelationFilter()
        {
            _filterRelationMode = (_filterRelationMode + 1) % 3;
            OnPropertyChanged(nameof(FilterRelationModeText));
            ApplyFilters();
        }

        public void ExecuteSortByName()          => SetSort(SortOption.Name);
        public void ExecuteSortByAge()           => SetSort(SortOption.Age);
        public void ExecuteSortByRelation()      => SetSort(SortOption.Relation);
        public void ExecuteSortByCompatibility() => SetSort(SortOption.Compatibility);
        public void ExecuteSortByDowry()         => SetSort(SortOption.Dowry);
        public void ExecuteSortByClanTier()      => SetSort(SortOption.ClanTier);
        public void ExecuteSortByStewardship()   => SetSort(SortOption.Stewardship);
        public void ExecuteSortByMedicine()      => SetSort(SortOption.Medicine);
        public void ExecuteSortByCharm()         => SetSort(SortOption.Charm);
        public void ExecuteSortByLeadership()    => SetSort(SortOption.Leadership);
        public void ExecuteSortByTrade()         => SetSort(SortOption.Trade);

        // One header button reaches all five skill sorts, since the 410-wide sort bar has room for one more button, not five.
        public void ExecuteCycleSkillSort()
        {
            int at = Array.IndexOf(SkillSorts, (SortOption)SelectedSortIndex);
            SelectedSortIndex = (int)SkillSorts[(at + 1) % SkillSorts.Length];
        }

        private void SetSort(SortOption option)
        {
            if (SelectedSortIndex == (int)option)
                SortAscending = !SortAscending;
            else
                SelectedSortIndex = (int)option;
        }

        // ── Cleanup ─────────────────────────────────────────────────────────

        public override void OnFinalize()
        {
            base.OnFinalize();
            foreach (var c in _candidates)
                c.OnFinalize();
            _candidates.Clear();
            _filteredCandidates.Clear();
        }
    }
}
