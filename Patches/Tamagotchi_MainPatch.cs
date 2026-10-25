using HarmonyLib;
using SpeedrunMod.Practice.Chapters;
using SpeedrunMod.Practice.Minigames;

namespace SpeedrunMod.Patches;

[HarmonyPatch(typeof(Tamagotchi_Main))]
public class Tamagotchi_MainPatch
{
    [HarmonyPatch(nameof(Tamagotchi_Main.GameStart))]
    [HarmonyPrefix]
    public static void GameStartPatch()
    {
        if (ChapterSelector.CurrentMinigame != null && ChapterSelector.CurrentMinigame.Key == MinigameKey.TamagotchiFull)
        {
            TamagotchiFullMinigame.TamagotchiLoaded();
        }
    }
}