using System;
using Matchmaker.Helpers;
using Matchmaker.UI.ViewModels;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ScreenSystem;

namespace Matchmaker.UI
{
    public static class MatchmakerUIManager
    {
        private static GauntletLayer? _layer;
        private static MatchmakerVM? _dataSource;
        private static GauntletMovieIdentifier? _movie;
        private static ScreenBase? _parentScreen;
        private static bool _isOpen;

        public static bool IsOpen => _isOpen;

        public static void Open()
        {
            if (_isOpen)
                return;

            var topScreen = ScreenManager.TopScreen;
            if (topScreen == null)
            {
                MmLog.Info("Open refused: no active screen");
                ShowError(new TextObject("{=mm_error_no_screen}Matchmaker: No active screen found.").ToString());
                return;
            }

            try
            {
                _dataSource = new MatchmakerVM(Close);
                _layer = new GauntletLayer("MatchmakerLayer", 250); // above the map bar (202), so the bar never covers the action row
                _movie = _layer.LoadMovie("MatchmakerScreen", _dataSource);

                if (_movie == null)
                {
                    MmLog.Error("The MatchmakerScreen prefab did not load");
                    ShowError(new TextObject("{=mm_error_load_ui}Matchmaker: Failed to load UI prefab.").ToString());
                    Cleanup();
                    return;
                }

                _layer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.All);
                _layer.InputRestrictions.SetMouseVisibility(true);
                _layer.IsFocusLayer = true;

                topScreen.AddLayer(_layer);
                ScreenManager.TrySetFocus(_layer);

                _parentScreen = topScreen;
                _isOpen = true;
                MmLog.Info("Overlay opened");
            }
            catch (Exception ex)
            {
                MmLog.Error("Opening the overlay", ex);
                var errorText = new TextObject("{=mm_error_generic}Matchmaker: {ERROR}");
                errorText.SetTextVariable("ERROR", ex.Message);
                ShowError(errorText.ToString());
                Cleanup();
            }
        }

        public static void Close()
        {
            if (!_isOpen)
                return;

            if (_layer != null)
            {
                _layer.IsFocusLayer = false;
                ScreenManager.TryLoseFocus(_layer);

                if (_movie != null)
                {
                    _layer.ReleaseMovie(_movie);
                    _movie = null;
                }

                _parentScreen?.RemoveLayer(_layer);
            }

            Cleanup();
            MmLog.Info("Overlay closed");
        }

        public static void OnTick()
        {
            if (!_isOpen || _layer == null)
                return;

            // Auto-close if the screen we attached to is no longer on top
            if (_parentScreen != null && ScreenManager.TopScreen != _parentScreen)
            {
                Close();
                return;
            }

            if (_layer.Input.IsKeyPressed(InputKey.Escape))
                Close();
        }

        private static void Cleanup()
        {
            _dataSource?.OnFinalize();
            _dataSource = null;
            _layer = null;
            _movie = null;
            _parentScreen = null;
            _isOpen = false;
        }

        private static void ShowError(string message)
        {
            InformationManager.DisplayMessage(new InformationMessage(message, Color.ConvertStringToColor(Matchmaker.Helpers.AlkeariPalette.AlertAmber + "FF")));
        }
    }
}
