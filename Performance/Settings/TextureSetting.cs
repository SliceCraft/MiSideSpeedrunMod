using SpeedrunMod.Configs;
using UnityEngine;

namespace SpeedrunMod.Performance.Settings;

internal sealed class TextureSetting : QualitySetting<int>
{
    protected override int Read() => QualitySettings.masterTextureLimit;

    protected override void Write(int value) => QualitySettings.masterTextureLimit = value;

    // Unity masterTextureLimit: 1 = half size, 2 = quarter size.
    protected override int? Target(int gameValue) => PerformanceConfig.Textures.Value switch
    {
        TextureLevel.Half => 1,
        TextureLevel.Quarter => 2,
        _ => null,
    };
}
