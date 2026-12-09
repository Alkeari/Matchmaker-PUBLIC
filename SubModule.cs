using System;
using Matchmaker.Helpers;
using Matchmaker.Services;
using Matchmaker.Settings;
using Matchmaker.UI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;
using SandBox.View.Map;
using TaleWorlds.Core;

namespace Matchmaker
{
    public class SubModule : MBSubModuleBase
    {
        private readonly UpdateNoticeService _updateNotice = new UpdateNoticeService(typeof(SubModule).Assembly.GetName().Version ?? new Version(1, 0, 0));

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            MmLog.Info("Loaded, version " + (typeof(SubModule).Assembly.GetName().Version?.ToString() ?? "unknown"));
            // Before MCM or our settings instance reads anything: move old settings into the mod's own folder of the game's real Configs.
            try { SettingsMigration.Move(GameConfigs.Root, GameConfigs.StrayRoots(), MmLog.Error); }
            catch (Exception e) { MmLog.Error("Settings move", e); }
            // Harmony is touched only when MCM (which brings it) is loaded; MCM stays optional.
            if (MatchmakerOptions.McmLoaded) ApplyPresetPatch();
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        private static void ApplyPresetPatch()
        {
            try { new HarmonyLib.Harmony("com.alkeari.matchmaker").CreateClassProcessor(typeof(Patches.McmPresetFolderPatch)).Patch(); }
            catch (Exception e) { MmLog.Error("Preset folder patch failed", e); }
        }

        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            base.OnBeforeInitialModuleScreenSetAsRoot();

            var options = MatchmakerOptions.Current;
            MmLog.Info("Settings: mod " + (options.EnableMod ? "on" : "off") + ", hotkey " + options.GetSelectedKey() + ", update notice " + (options.UpdateNotice ? "on" : "off"));
            if (options.UpdateNotice)
                _updateNotice.Start();
        }

        protected override void OnApplicationTick(float dt)
        {
            base.OnApplicationTick(dt);
            _updateNotice.ShowIfReady();

            // Always tick the UI manager so Escape and auto-close work
            // even when the campaign map is no longer active.
            MatchmakerUIManager.OnTick();

            if (!IsOnCampaignMap())
                return;

            var settings = MatchmakerOptions.Current;
            if (settings == null || !settings.EnableMod)
                return;

            if (IsHotkeyPressed(settings))
            {
                MmLog.Info("Hotkey pressed, opening the overlay");
                MatchmakerUIManager.Open();
            }
        }

        private static bool IsOnCampaignMap()
        {
            return Campaign.Current != null
                && GameStateManager.Current?.ActiveState is MapState
                && ScreenManager.TopScreen is MapScreen;
        }

        private static bool IsHotkeyPressed(IMatchmakerOptions settings)
        {
            var key = settings.GetSelectedKey();
            if (!Input.IsKeyPressed(key))
                return false;

            bool shiftHeld = Input.IsKeyDown(InputKey.LeftShift) || Input.IsKeyDown(InputKey.RightShift);
            bool ctrlHeld = Input.IsKeyDown(InputKey.LeftControl) || Input.IsKeyDown(InputKey.RightControl);
            bool altHeld = Input.IsKeyDown(InputKey.LeftAlt) || Input.IsKeyDown(InputKey.RightAlt);

            return (!settings.HotkeyRequireShift || shiftHeld)
                && (!settings.HotkeyRequireCtrl || ctrlHeld)
                && (!settings.HotkeyRequireAlt || altHeld);
        }
    }
}
