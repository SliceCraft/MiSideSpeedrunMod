using HarmonyLib;
using SpeedrunMod.Performance;

namespace SpeedrunMod.Patches;

[HarmonyPatch(typeof(MinigamesController))]
internal class MinigamesControllerPatch
{
    [HarmonyPrefix]
    [HarmonyPatch(nameof(MinigamesController.ExitGame))]
    private static void ExitGamePatch()
    {
        // Plugin.Log.LogInfo("Exiting game?");
        // if (PracticeManager.SelectedGame == PracticeGames.MakeMannequin)
        // {
        //     Plugin.Log.LogInfo("Exiting game");
        //     // MannequinMinigame.Reload();
        // }
    }

    // A minigame sets its own shadow distance on start (15, or 100 in MinigameShooter): lower it again.
    [HarmonyPostfix]
    [HarmonyPatch(nameof(MinigamesController.Start))]
    private static void StartPostfix()
    {
        PerformanceProcessor.Refresh();
    }
}