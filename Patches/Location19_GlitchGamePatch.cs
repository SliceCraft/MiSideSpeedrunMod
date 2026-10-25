using HarmonyLib;
using SpeedrunMod.Practice.Chapters;
using SpeedrunMod.Practice.Minigames;

namespace SpeedrunMod.Patches;

[HarmonyPatch(typeof(Location19_GlitchGame))]
public class Location19_GlitchGamePatch
{
    [HarmonyPatch(nameof(Location19_GlitchGame.StopGame))]
    [HarmonyPrefix]
    public static void StopGamePatch(Location19_GlitchGame __instance)
    {
        if (ChapterSelector.CurrentMinigame != null && ChapterSelector.CurrentMinigame.Key == MinigameKey.MilaMinigames)
        {
            MilaMinigames.GameEnded(__instance);
        }
    }
}