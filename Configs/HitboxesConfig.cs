using BepInEx.Configuration;
using UnityEngine;

namespace SpeedrunMod.Configs;

internal static class HitboxesConfig
{
    internal static ConfigEntry<KeyCode> TriggerRevealKey;
    internal static ConfigEntry<KeyCode> ColliderRevealKey;
    internal static ConfigEntry<KeyCode> InteractableRevealKey;
    internal static ConfigEntry<KeyCode> TextureHideRevealKey;

    internal static void Initialize(ConfigFile configFile)
    {
        TriggerRevealKey = configFile.Bind("Hitboxes", "TriggerRevealKey", KeyCode.O,
            "Key to press with Left Alt for trigger reveal.");
        ColliderRevealKey = configFile.Bind("Hitboxes", "ColliderRevealKey", KeyCode.H,
            "Key to press with Left Alt for collider reveal.");
        InteractableRevealKey = configFile.Bind("Hitboxes", "InteractableRevealKey", KeyCode.I,
            "Key to press with Left Alt for interactable reveal.");
        TextureHideRevealKey = configFile.Bind("Hitboxes", "TextureHideRevealKey", KeyCode.T,
            "Key to press with Left Alt for texture-hide reveal.");
    }
}
