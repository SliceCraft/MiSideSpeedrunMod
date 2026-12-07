using UnityEngine;

namespace SpeedrunMod.Performance;

// Resolution scale. The base size is the one the player picked in the game's settings (PlayerPrefs XScreen/YScreen),
// never Screen.width/height, so a scaled size saved by Unity is not scaled again on the next launch.
internal static class ResolutionUtils
{
    // The game's own resolution menu (MenuCaseOption.ChangeResoulution) calls SetResolution with 60 as the
    // preferred refresh rate. Unity ignores it in the game's borderless full screen (ProjectSettings fullscreenMode: 1).
    private const int GameRefreshRate = 60;

    internal static bool IsScalable => Screen.fullScreen;

    internal static void Scale(int percent)
    {
        // Windowed: keep the window at the size from the game's settings (design review t_4a238b31, finding 2).
        if (!IsScalable) return;

        GetGameSize(out int width, out int height);

        // Windowed: a smaller size would only make the window smaller, so keep the game's size.
        if (IsScalable)
        {
            width = width * percent / 100;
            height = height * percent / 100;
        }

        SetIfDifferent(width, height);
    }

    internal static void Restore()
    {
        GetGameSize(out int width, out int height);
        SetIfDifferent(width, height);
    }

    private static void GetGameSize(out int width, out int height)
    {
        width = PlayerPrefs.GetInt("XScreen", 0);
        height = PlayerPrefs.GetInt("YScreen", 0);

        if (width > 0 && height > 0) return;

        // The player never picked a resolution in the game's settings: use the desktop size.
        width = Screen.currentResolution.width;
        height = Screen.currentResolution.height;
    }

    // Only when the size changes, so a scene load does not switch the screen mode again.
    private static void SetIfDifferent(int width, int height)
    {
        if (Screen.width == width && Screen.height == height) return;

        Screen.SetResolution(width, height, Screen.fullScreen, GameRefreshRate);
        Plugin.Log.LogInfo($"Performance: resolution set to {width}x{height}.");
    }
}
