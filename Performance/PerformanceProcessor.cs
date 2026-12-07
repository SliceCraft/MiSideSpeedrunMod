using SpeedrunMod.Configs;
using SpeedrunMod.Events;
using SpeedrunMod.Performance.Settings;

namespace SpeedrunMod.Performance;

// Writes the PERFORMANCE rows to Unity and puts the game's values back. Never writes the frame rate or VSync.
// Safe to call often: on scene load, after the game reloads its options, after a menu change.
internal static class PerformanceProcessor
{
    private static readonly IPerformanceSetting[] Settings =
    {
        new TextureSetting(),
        new AnisotropicFilteringSetting(),
        new ShadowSetting(),
        new ShadowDistanceSetting(),
        new PixelLightSetting(),
        new LiveReflectionSetting(),
        new SoftParticleSetting(),
        new ResolutionSetting(),
        new PostProcessingSetting(),
        new PlanarMirrorSetting(),
        new MirrorRefSetting(),
    };

    internal static void Initialize()
    {
        SceneLoadedEvent.SceneLoaded += (_, _) => Refresh();
    }

    internal static void Refresh()
    {
        bool enabled = PerformanceConfig.Enabled.Value;

        foreach (IPerformanceSetting setting in Settings)
        {
            if (enabled)
            {
                setting.Apply();
            }
            else
            {
                setting.Restore();
            }
        }
    }
}
