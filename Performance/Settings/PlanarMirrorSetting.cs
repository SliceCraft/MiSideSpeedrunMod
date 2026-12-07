using SpeedrunMod.Configs;

namespace SpeedrunMod.Performance.Settings;

// Mirrors row, PIDI_PlanarReflection part (9 chapter scenes).
internal sealed class PlanarMirrorSetting : ComponentSetting<PIDI_PlanarReflection>
{
    protected override bool IsOff => PerformanceConfig.Mirrors.Value == GameOrOff.Off;
}
