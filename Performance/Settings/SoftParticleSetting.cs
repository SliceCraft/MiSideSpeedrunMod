using SpeedrunMod.Configs;
using UnityEngine;

namespace SpeedrunMod.Performance.Settings;

internal sealed class SoftParticleSetting : QualitySetting<bool>
{
    protected override bool Read() => QualitySettings.softParticles;

    protected override void Write(bool value) => QualitySettings.softParticles = value;

    // Off writes false; Game leaves the game's value.
    protected override bool? Target(bool gameValue) =>
        PerformanceConfig.SoftParticles.Value == GameOrOff.Off ? false : null;
}
