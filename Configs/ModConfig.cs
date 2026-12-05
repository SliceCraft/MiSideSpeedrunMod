using BepInEx.Configuration;

namespace SpeedrunMod.Configs;

internal static class ModConfig
{
    internal static ConfigEntry<bool> EnableDialogueSkip;
    internal static ConfigEntry<bool> LockMouseToScreen;
    internal static ConfigEntry<bool> EnableCappieRingSkip;

    internal static void Initialize(ConfigFile configFile)
    {
        EnableDialogueSkip = configFile.Bind(
            "Automatic",
            "EnableDialogueSkip",
            false,
            "Enable the dialogue skip on game startup (NOTE: This value is automatically controlled by the mod)");

        LockMouseToScreen = configFile.Bind(
            "Automatic",
            "LockMouseToScreen",
            false,
            "Lock the mouse to screen instead of letting it leave your screen to go to a different monitor");

        EnableCappieRingSkip = configFile.Bind(
            "Skips",
            "EnableCappieRingSkip",
            true,
            "Skip the Cappie chapter ring wait.");

        FpsConfig.Initialize(configFile);
        RefreshRateConfig.Initialize(configFile);
        OverlayConfig.Initialize(configFile);
        SoftlockConfig.Initialize(configFile);
        FastResetConfig.Initialize(configFile);
        HitboxesConfig.Initialize(configFile);
    }
}
