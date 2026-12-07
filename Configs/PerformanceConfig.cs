using System;
using BepInEx.Configuration;

namespace SpeedrunMod.Configs;

// The PERFORMANCE rows: the one place that holds the chosen values. PerformanceProcessor reads them.
// Game keeps the game's value.
internal static class PerformanceConfig
{
    private const string Section = "Performance";

    private static readonly int[] ResolutionScales = { 100, 75, 66, 50 };
    private static readonly int[] ShadowDistances = { 100, 50, 25 };

    internal static ConfigEntry<bool> Enabled;
    internal static ConfigEntry<int> ResolutionScale;
    internal static ConfigEntry<TextureLevel> Textures;
    internal static ConfigEntry<GameOrOff> AnisotropicFiltering;
    internal static ConfigEntry<ShadowLevel> Shadows;
    internal static ConfigEntry<int> ShadowDistance;
    internal static ConfigEntry<PixelLightLimit> PixelLights;
    internal static ConfigEntry<GameOrOff> PostProcessing;
    internal static ConfigEntry<GameOrOff> LiveReflections;
    internal static ConfigEntry<GameOrOff> Mirrors;
    internal static ConfigEntry<GameOrOff> SoftParticles;

    internal static void Initialize(ConfigFile configFile)
    {
        Enabled = configFile.Bind(
            Section,
            "Enabled",
            false,
            "Turn performance mode on. When off, the mod changes no graphics setting (menu: PERFORMANCE).");

        ResolutionScale = configFile.Bind(
            Section,
            "ResolutionScale",
            100,
            new ConfigDescription(
                "Render size as a percent of the resolution chosen in the game's settings. Full screen only.",
                new AcceptableValueList<int>(ResolutionScales)));

        Textures = configFile.Bind(
            Section,
            "Textures",
            TextureLevel.Game,
            "Texture detail. Game = no change. Half = half size. Quarter = quarter size.");

        AnisotropicFiltering = configFile.Bind(
            Section,
            "AnisotropicFiltering",
            GameOrOff.Game,
            "Sharp textures at grazing angles. Game = no change. Off = blurrier floors and walls seen at a slant (advantage not yet checked).");

        Shadows = configFile.Bind(
            Section,
            "Shadows",
            ShadowLevel.Game,
            "Realtime shadows. Game = no change. Hard = sharp edges. Off = no realtime shadows (advantage not yet checked).");

        ShadowDistance = configFile.Bind(
            Section,
            "ShadowDistance",
            100,
            new ConfigDescription(
                "How far away shadows are drawn, as a percent of the game's distance. 100 = no change (advantage not yet checked).",
                new AcceptableValueList<int>(ShadowDistances)));

        PixelLights = configFile.Bind(
            Section,
            "PixelLights",
            PixelLightLimit.Game,
            "Most lights lit per pixel; the rest are lit more coarsely. A cap: never raises a lower game value. Game = no change (advantage not yet checked).");

        PostProcessing = configFile.Bind(
            Section,
            "PostProcessing",
            GameOrOff.Game,
            "Game = no change. Off = every post-processing effect off, also the black outline the game's own options keep (advantage not yet checked).");

        LiveReflections = configFile.Bind(
            Section,
            "LiveReflections",
            GameOrOff.Game,
            "Live reflections on shiny surfaces. Game = no change. Off = fixed reflections. Mirrors are a separate row.");

        Mirrors = configFile.Bind(
            Section,
            "Mirrors",
            GameOrOff.Game,
            "Planar mirrors. Game = no change. Off = mirrors stop reflecting (advantage not yet checked).");

        SoftParticles = configFile.Bind(
            Section,
            "SoftParticles",
            GameOrOff.Game,
            "Soft edges where smoke and dust touch walls. Game = no change. Off = hard edges (advantage not yet checked).");
    }

    internal static void NextResolutionScale() => Next(ResolutionScale, ResolutionScales);

    internal static void NextShadowDistance() => Next(ShadowDistance, ShadowDistances);

    internal static void NextTextures() =>
        Next(Textures, new[] { TextureLevel.Game, TextureLevel.Half, TextureLevel.Quarter });

    internal static void NextShadows() =>
        Next(Shadows, new[] { ShadowLevel.Game, ShadowLevel.Hard, ShadowLevel.Off });

    internal static void NextPixelLights() =>
        Next(PixelLights, new[] { PixelLightLimit.Game, PixelLightLimit.Four, PixelLightLimit.Two, PixelLightLimit.One });

    internal static void Toggle(ConfigEntry<GameOrOff> entry) =>
        entry.Value = entry.Value == GameOrOff.Game ? GameOrOff.Off : GameOrOff.Game;

    private static void Next<T>(ConfigEntry<T> entry, T[] values)
    {
        int index = Array.IndexOf(values, entry.Value);
        entry.Value = values[(index + 1) % values.Length];
    }
}

internal enum TextureLevel
{
    Game,
    Half,
    Quarter,
}

internal enum ShadowLevel
{
    Game,
    Hard,
    Off,
}

internal enum PixelLightLimit
{
    Game,
    Four,
    Two,
    One,
}

internal enum GameOrOff
{
    Game,
    Off,
}
