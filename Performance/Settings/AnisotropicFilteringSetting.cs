using SpeedrunMod.Configs;
using UnityEngine;

namespace SpeedrunMod.Performance.Settings;

internal sealed class AnisotropicFilteringSetting : QualitySetting<AnisotropicFiltering>
{
    protected override AnisotropicFiltering Read() => QualitySettings.anisotropicFiltering;

    protected override void Write(AnisotropicFiltering value) => QualitySettings.anisotropicFiltering = value;

    protected override AnisotropicFiltering? Target(AnisotropicFiltering gameValue) =>
        PerformanceConfig.AnisotropicFiltering.Value == GameOrOff.Off ? AnisotropicFiltering.Disable : null;
}
