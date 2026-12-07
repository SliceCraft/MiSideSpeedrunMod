using SpeedrunMod.Configs;
using UnityEngine;

namespace SpeedrunMod.Performance.Settings;

internal sealed class LiveReflectionSetting : QualitySetting<bool>
{
    protected override bool Read() => QualitySettings.realtimeReflectionProbes;

    protected override void Write(bool value) => QualitySettings.realtimeReflectionProbes = value;

    // Off writes false; Game leaves the game's value.
    protected override bool? Target(bool gameValue) =>
        PerformanceConfig.LiveReflections.Value == GameOrOff.Off ? false : null;
}
