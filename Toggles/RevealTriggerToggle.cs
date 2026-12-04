using SpeedrunMod.Notifications;
using SpeedrunMod.Configs;
using SpeedrunMod.Menus.Hitboxes;
using SpeedrunMod.RevealSystems.Triggers;

namespace SpeedrunMod.Toggles;

internal static class RevealTriggerToggle
{
    internal static void Update()
    {
        // Use the existing hitboxes update path to clear a capture when the menu closes.
        HitboxesSettingsMenu.CancelCaptureIfHidden();
        if (!UnityEngine.Input.GetKey(UnityEngine.KeyCode.LeftAlt) ||
            !UnityEngine.Input.GetKeyDown(HitboxesConfig.TriggerRevealKey.Value))
        {
            return;
        }
        
        if (Triggers.IsRevealing())
        {
            NotificationManager.Show(new NotificationMessage("Trigger colliders turned off"));
            Plugin.Log.LogInfo("Trigger colliders turned off");
            Triggers.Hide();
        }
        else
        {
            NotificationManager.Show(new NotificationMessage("Trigger colliders turned on"));
            Plugin.Log.LogInfo("Trigger colliders turned on");
            Triggers.Reveal();
        }
    }
}