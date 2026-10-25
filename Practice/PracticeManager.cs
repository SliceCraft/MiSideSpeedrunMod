using SpeedrunMod.Practice.Chapters;
using SpeedrunMod.Practice.Minigames;

namespace SpeedrunMod.Practice;

public static class PracticeManager
{
    internal static void Begin(MinigameKey minigame)
    {
        Run(minigame, begin: true);
    }

    internal static void Update()
    {
        if (ChapterSelector.IsLoading)
        {
            return;
        }

        var key = ChapterSelector.CurrentMinigame != null
            ? ChapterSelector.CurrentMinigame.Key
            : MinigameKey.None;
        if (key == MinigameKey.None)
        {
            return;
        }

        Run(key, begin: false);
    }

    internal static bool Continue(GameChapter arrived)
    {
        if (arrived == null || arrived.Key != ChapterKey.InsideTheGame)
        {
            return false;
        }

        if (ChapterSelector.CurrentMinigame == null
            || ChapterSelector.CurrentMinigame.Key != MinigameKey.TamagotchiFull)
        {
            return false;
        }

        ChapterSelector.Load(ChapterKey.StartOfTheGame, MinigameKey.TamagotchiFull);
        return true;
    }

    private static void Run(MinigameKey minigame, bool begin)
    {
        switch (minigame)
        {
            case MinigameKey.TamagotchiCutting:
                if (begin) TamagotchiCuttingMinigame.QueueLoad();
                else TamagotchiCuttingMinigame.Update();
                break;
            case MinigameKey.TamagotchiFull:
                if (begin) TamagotchiFullMinigame.QueueLoad();
                else TamagotchiFullMinigame.Update();
                break;
            case MinigameKey.MakeMannequin:
                if (begin) MannequinMinigame.QueueLoad();
                else MannequinMinigame.Update();
                break;
            case MinigameKey.ConnectTheDots:
                if (begin) ConnectTheDotsMinigame.QueueLoad();
                else ConnectTheDotsMinigame.Update();
                break;
            case MinigameKey.MilaMinigames:
                if (begin) MilaMinigames.QueueLoad();
                else MilaMinigames.Update();
                break;
        }
    }
}
