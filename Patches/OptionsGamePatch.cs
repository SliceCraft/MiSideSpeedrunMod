using HarmonyLib;
using SpeedrunMod.Performance;

namespace SpeedrunMod.Patches;

[HarmonyPatch(typeof(OptionsGame))]
internal class OptionsGamePatch
{
    // The game rewrites its graphics options here (full texture detail, AA, VSync, shadow resolution):
    // on start (OptionsGame.Start) and when its settings menu or GameController calls it.
    [HarmonyPostfix]
    [HarmonyPatch(nameof(OptionsGame.ReloadOptions))]
    private static void ReloadOptionsPostfix()
    {
        PerformanceProcessor.Refresh();
    }
}
