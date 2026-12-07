using SpeedrunMod.Configs;

namespace SpeedrunMod.Performance.Settings;

// Resolution scale row. Remembers whether it scaled, so Restore only resets a size it changed.
internal sealed class ResolutionSetting : IPerformanceSetting
{
    private bool _scaled;

    public void Apply()
    {
        if (PerformanceConfig.ResolutionScale.Value >= 100)
        {
            Restore();
            return;
        }

        ResolutionUtils.Scale(PerformanceConfig.ResolutionScale.Value);
        _scaled = true;
    }

    public void Restore()
    {
        if (!_scaled) return;

        ResolutionUtils.Restore();
        _scaled = false;
    }
}
