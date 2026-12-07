using SpeedrunMod.Configs;
using UnityEngine;

namespace SpeedrunMod.Performance.Settings;

internal sealed class ShadowDistanceSetting : QualitySetting<float>
{
    protected override float Read() => QualitySettings.shadowDistance;

    protected override void Write(float value) => QualitySettings.shadowDistance = value;

    // A percent of the game's distance, so a minigame's own distance (MinigamesController) is lowered too.
    protected override float? Target(float gameValue) => PerformanceConfig.ShadowDistance.Value < 100
        ? gameValue * PerformanceConfig.ShadowDistance.Value / 100f
        : null;
}
