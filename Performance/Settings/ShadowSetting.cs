using SpeedrunMod.Configs;
using UnityEngine;

namespace SpeedrunMod.Performance.Settings;

internal sealed class ShadowSetting : QualitySetting<ShadowQuality>
{
    protected override ShadowQuality Read() => QualitySettings.shadows;

    protected override void Write(ShadowQuality value) => QualitySettings.shadows = value;

    protected override ShadowQuality? Target(ShadowQuality gameValue) => PerformanceConfig.Shadows.Value switch
    {
        ShadowLevel.Hard => ShadowQuality.HardOnly,
        ShadowLevel.Off => ShadowQuality.Disable,
        _ => null,
    };
}
