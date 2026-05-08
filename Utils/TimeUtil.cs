using UnityEngine;

namespace SpeedrunMod.Utils;

internal static class TimeUtil
{
    private const float TimescaleThreshold = 3000f;

    internal static void StopTimeEvents(string name) =>
        ComponentUtil.FindIncludingInactive<Time_Events>(name)?.StopAllTime();

    public static void ResetTimeScale()
    {
        Time.timeScale = 1f;
    }

    public static void MultiplyTimeScale(float multiplier)
    {
        var hz = Screen.currentResolution.refreshRate;
        if (hz <= 0f)
            hz = 60;

        // On high refresh rate displays, the time scale can get too high and cause FPS to 
        // drop dramatically. This is a hack to prevent that.
        var candidate = Time.timeScale * multiplier;
        var maxScale = TimescaleThreshold / hz;
        Time.timeScale = Mathf.Min(candidate, maxScale);
    }
}
