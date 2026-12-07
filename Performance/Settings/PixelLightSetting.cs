using SpeedrunMod.Configs;
using UnityEngine;

namespace SpeedrunMod.Performance.Settings;

internal sealed class PixelLightSetting : QualitySetting<int>
{
    protected override int Read() => QualitySettings.pixelLightCount;

    protected override void Write(int value) => QualitySettings.pixelLightCount = value;

    // A cap: never raises a game value that is already lower.
    protected override int? Target(int gameValue) => Limit(PerformanceConfig.PixelLights.Value) is int limit
        ? Mathf.Min(gameValue, limit)
        : null;

    private static int? Limit(PixelLightLimit limit) => limit switch
    {
        PixelLightLimit.Four => 4,
        PixelLightLimit.Two => 2,
        PixelLightLimit.One => 1,
        _ => null,
    };
}
