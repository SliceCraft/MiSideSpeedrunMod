using HarmonyLib;
using SpeedrunMod.Chapters;
using SpeedrunMod.Chapters.Minigames;
using SpeedrunMod.Chapters.Practice.StartOfGame;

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