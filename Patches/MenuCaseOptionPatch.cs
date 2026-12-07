using HarmonyLib;
using SpeedrunMod.Performance;

namespace SpeedrunMod.Patches;

[HarmonyPatch(typeof(MenuCaseOption))]
internal class MenuCaseOptionPatch
{
    // The player picked a new resolution in the game's settings: scale from the new size.
    [HarmonyPostfix]
    [HarmonyPatch(nameof(MenuCaseOption.ChangeResoulution))]
    private static void ChangeResoulutionPostfix()
    {
        PerformanceProcessor.Refresh();
    }
}
