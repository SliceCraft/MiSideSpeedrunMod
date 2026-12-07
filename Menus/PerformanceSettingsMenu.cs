using BepInEx.Configuration;
using MenuLib.API;
using MenuLib.API.Factories;
using SpeedrunMod.Configs;
using SpeedrunMod.Performance;

namespace SpeedrunMod.Menus;

internal static class PerformanceSettingsMenu
{
    private static MenuOption _performanceModeOption;
    private static MenuOption _resolutionScaleOption;
    private static MenuOption _texturesOption;
    private static MenuOption _anisotropicFilteringOption;
    private static MenuOption _shadowsOption;
    private static MenuOption _shadowDistanceOption;
    private static MenuOption _pixelLightsOption;
    private static MenuOption _postProcessingOption;
    private static MenuOption _liveReflectionsOption;
    private static MenuOption _mirrorsOption;
    private static MenuOption _softParticlesOption;

    private static string PerformanceModeMenuLabel =>
        PerformanceConfig.Enabled.Value
            ? "Performance mode: On"
            : "Performance mode: Off";

    private static string ResolutionScaleMenuLabel =>
        ResolutionUtils.IsScalable
            ? $"Resolution scale: {PerformanceConfig.ResolutionScale.Value}%"
            : $"Resolution scale: {PerformanceConfig.ResolutionScale.Value}% (full screen only)";

    private static string TexturesMenuLabel => $"Textures: {TextureName(PerformanceConfig.Textures.Value)}";

    private static string AnisotropicFilteringMenuLabel => GameOrOffLabel(PerformanceConfig.AnisotropicFiltering, "Anisotropic filtering");

    private static string ShadowsMenuLabel => $"Shadows: {ShadowName(PerformanceConfig.Shadows.Value)}";

    private static string ShadowDistanceMenuLabel => $"Shadow distance: {PerformanceConfig.ShadowDistance.Value}%";

    private static string PixelLightsMenuLabel => $"Pixel lights: {PixelLightName(PerformanceConfig.PixelLights.Value)}";

    private static string PostProcessingMenuLabel => GameOrOffLabel(PerformanceConfig.PostProcessing, "Post-processing");

    private static string LiveReflectionsMenuLabel => GameOrOffLabel(PerformanceConfig.LiveReflections, "Live reflections");

    private static string MirrorsMenuLabel => GameOrOffLabel(PerformanceConfig.Mirrors, "Mirrors");

    private static string SoftParticlesMenuLabel => GameOrOffLabel(PerformanceConfig.SoftParticles, "Soft particles");

    internal static GameMenu CreateMenu(GameMenu previousMenu)
    {
        GameMenu menu = new MenuFactory()
            .SetTitle("PERFORMANCE")
            .SetBackButton(previousMenu)
            .Build();

        _performanceModeOption = new MenuOptionFactory()
            .SetName(PerformanceModeMenuLabel)
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(menu)
            .SetOnClick(TogglePerformanceMode)
            .Build();

        new MenuOptionFactory()
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .BuildMenuDivider();

        _resolutionScaleOption = new MenuOptionFactory()
            .SetName(ResolutionScaleMenuLabel)
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(menu)
            .SetOnClick(NextResolutionScale)
            .Build();

        _texturesOption = new MenuOptionFactory()
            .SetName(TexturesMenuLabel)
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(menu)
            .SetOnClick(NextTextures)
            .Build();

        _anisotropicFilteringOption = new MenuOptionFactory()
            .SetName(AnisotropicFilteringMenuLabel)
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(menu)
            .SetOnClick(ToggleAnisotropicFiltering)
            .Build();

        _shadowsOption = new MenuOptionFactory()
            .SetName(ShadowsMenuLabel)
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(menu)
            .SetOnClick(NextShadows)
            .Build();

        _shadowDistanceOption = new MenuOptionFactory()
            .SetName(ShadowDistanceMenuLabel)
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(menu)
            .SetOnClick(NextShadowDistance)
            .Build();

        _pixelLightsOption = new MenuOptionFactory()
            .SetName(PixelLightsMenuLabel)
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(menu)
            .SetOnClick(NextPixelLights)
            .Build();

        _postProcessingOption = new MenuOptionFactory()
            .SetName(PostProcessingMenuLabel)
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(menu)
            .SetOnClick(TogglePostProcessing)
            .Build();

        _liveReflectionsOption = new MenuOptionFactory()
            .SetName(LiveReflectionsMenuLabel)
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(menu)
            .SetOnClick(ToggleLiveReflections)
            .Build();

        _mirrorsOption = new MenuOptionFactory()
            .SetName(MirrorsMenuLabel)
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(menu)
            .SetOnClick(ToggleMirrors)
            .Build();

        _softParticlesOption = new MenuOptionFactory()
            .SetName(SoftParticlesMenuLabel)
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(menu)
            .SetOnClick(ToggleSoftParticles)
            .Build();

        return menu;
    }

    private static void TogglePerformanceMode()
    {
        PerformanceConfig.Enabled.Value = !PerformanceConfig.Enabled.Value;
        PerformanceProcessor.Refresh();
        SetMenuOptionText(_performanceModeOption, PerformanceModeMenuLabel);
        Plugin.Log.LogInfo(PerformanceModeMenuLabel);
    }

    private static void NextResolutionScale()
    {
        PerformanceConfig.NextResolutionScale();
        PerformanceProcessor.Refresh();
        SetMenuOptionText(_resolutionScaleOption, ResolutionScaleMenuLabel);
        Plugin.Log.LogInfo(ResolutionScaleMenuLabel);
    }

    private static void NextTextures()
    {
        PerformanceConfig.NextTextures();
        PerformanceProcessor.Refresh();
        SetMenuOptionText(_texturesOption, TexturesMenuLabel);
        Plugin.Log.LogInfo(TexturesMenuLabel);
    }

    private static void ToggleAnisotropicFiltering()
    {
        PerformanceConfig.Toggle(PerformanceConfig.AnisotropicFiltering);
        PerformanceProcessor.Refresh();
        SetMenuOptionText(_anisotropicFilteringOption, AnisotropicFilteringMenuLabel);
        Plugin.Log.LogInfo(AnisotropicFilteringMenuLabel);
    }

    private static void NextShadows()
    {
        PerformanceConfig.NextShadows();
        PerformanceProcessor.Refresh();
        SetMenuOptionText(_shadowsOption, ShadowsMenuLabel);
        Plugin.Log.LogInfo(ShadowsMenuLabel);
    }

    private static void NextShadowDistance()
    {
        PerformanceConfig.NextShadowDistance();
        PerformanceProcessor.Refresh();
        SetMenuOptionText(_shadowDistanceOption, ShadowDistanceMenuLabel);
        Plugin.Log.LogInfo(ShadowDistanceMenuLabel);
    }

    private static void NextPixelLights()
    {
        PerformanceConfig.NextPixelLights();
        PerformanceProcessor.Refresh();
        SetMenuOptionText(_pixelLightsOption, PixelLightsMenuLabel);
        Plugin.Log.LogInfo(PixelLightsMenuLabel);
    }

    private static void TogglePostProcessing()
    {
        PerformanceConfig.Toggle(PerformanceConfig.PostProcessing);
        PerformanceProcessor.Refresh();
        SetMenuOptionText(_postProcessingOption, PostProcessingMenuLabel);
        Plugin.Log.LogInfo(PostProcessingMenuLabel);
    }

    private static void ToggleLiveReflections()
    {
        PerformanceConfig.Toggle(PerformanceConfig.LiveReflections);
        PerformanceProcessor.Refresh();
        SetMenuOptionText(_liveReflectionsOption, LiveReflectionsMenuLabel);
        Plugin.Log.LogInfo(LiveReflectionsMenuLabel);
    }

    private static void ToggleMirrors()
    {
        PerformanceConfig.Toggle(PerformanceConfig.Mirrors);
        PerformanceProcessor.Refresh();
        SetMenuOptionText(_mirrorsOption, MirrorsMenuLabel);
        Plugin.Log.LogInfo(MirrorsMenuLabel);
    }

    private static void ToggleSoftParticles()
    {
        PerformanceConfig.Toggle(PerformanceConfig.SoftParticles);
        PerformanceProcessor.Refresh();
        SetMenuOptionText(_softParticlesOption, SoftParticlesMenuLabel);
        Plugin.Log.LogInfo(SoftParticlesMenuLabel);
    }

    private static string GameOrOffLabel(ConfigEntry<GameOrOff> entry, string label) =>
        entry.Value == GameOrOff.Off ? $"{label}: OFF" : $"{label}: GAME";

    private static string TextureName(TextureLevel level) => level switch
    {
        TextureLevel.Half => "HALF",
        TextureLevel.Quarter => "QUARTER",
        _ => "GAME",
    };

    private static string ShadowName(ShadowLevel level) => level switch
    {
        ShadowLevel.Hard => "HARD",
        ShadowLevel.Off => "OFF",
        _ => "GAME",
    };

    private static string PixelLightName(PixelLightLimit limit) => limit switch
    {
        PixelLightLimit.Four => "4",
        PixelLightLimit.Two => "2",
        PixelLightLimit.One => "1",
        _ => "GAME",
    };

    private static void SetMenuOptionText(MenuOption menuOption, string text)
    {
        if (menuOption == null) return;

        menuOption.Text = text;

        if (menuOption.TextComponent != null)
        {
            menuOption.TextComponent.text = text;
        }
    }
}
