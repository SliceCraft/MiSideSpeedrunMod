using BepInEx.Configuration;
using MenuLib.API;
using MenuLib.API.Factories;
using SpeedrunMod.Configs;
using SpeedrunMod.Menus.Keybinds;
using UnityEngine;

namespace SpeedrunMod.Menus.Hitboxes;

internal static class HitboxesSettingsMenu
{
    private const string CaptureContext = nameof(HitboxesSettingsMenu);
    private static GameObject _captureMenu;

    internal static GameMenu CreateMenu(GameMenu previousMenu)
    {
        GameMenu menu = new MenuFactory()
            .SetTitle("HITBOXES")
            .SetBackButton(previousMenu)
            .Build();

        AddKeyOption(menu, "Trigger reveal key", HitboxesConfig.TriggerRevealKey);
        AddKeyOption(menu, "Collider reveal key", HitboxesConfig.ColliderRevealKey);
        AddKeyOption(menu, "Interactable reveal key", HitboxesConfig.InteractableRevealKey);
        AddKeyOption(menu, "Texture-hide reveal key", HitboxesConfig.TextureHideRevealKey);
        return menu;
    }

    internal static void CancelCaptureIfHidden()
    {
        if (KeybindCapture.IsCapturing(CaptureContext) && !IsCaptureMenuVisible())
            KeybindCapture.CancelCapture(CaptureContext);
    }

    private static bool IsCaptureMenuVisible() => _captureMenu != null && _captureMenu.activeInHierarchy;

    private static void AddKeyOption(GameMenu menu, string label, ConfigEntry<KeyCode> binding)
    {
        MenuOption option = null;
        option = new MenuOptionFactory()
            .SetName($"{label}: {binding.Value}")
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(menu)
            .SetOnClick(() =>
            {
                KeybindCapture.CancelCapture();
                _captureMenu = menu.MenuObject;
                var text = option.TextComponent;
                text.text = $"{label}: <press key... Esc to cancel>";
                KeybindCapture.BeginCapture(CaptureContext, (success, keyCode) =>
                {
                    if (success && keyCode != KeyCode.LeftAlt && IsCaptureMenuVisible())
                        binding.Value = keyCode;

                    if (text != null)
                        text.text = $"{label}: {binding.Value}";
                    _captureMenu = null;
                });
            })
            .Build();
    }
}
