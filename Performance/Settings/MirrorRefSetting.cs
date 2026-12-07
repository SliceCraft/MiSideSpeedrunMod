using SpeedrunMod.Configs;

namespace SpeedrunMod.Performance.Settings;

// Mirrors row, MirrorRef part (Scene 8, Scene 11).
internal sealed class MirrorRefSetting : ComponentSetting<MirrorRef>
{
    protected override bool IsOff => PerformanceConfig.Mirrors.Value == GameOrOff.Off;
}
