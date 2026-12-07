using SpeedrunMod.Configs;
using UnityEngine.Rendering.PostProcessing;

namespace SpeedrunMod.Performance.Settings;

internal sealed class PostProcessingSetting : ComponentSetting<PostProcessLayer>
{
    protected override bool IsOff => PerformanceConfig.PostProcessing.Value == GameOrOff.Off;
}
