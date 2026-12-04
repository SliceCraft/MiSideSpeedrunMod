using SpeedrunMod.Chapters.Minigames;
using SpeedrunMod.Chapters.Practice.DummiesPuzzles;
using SpeedrunMod.Chapters.Practice.MakeMannequin;
using SpeedrunMod.Chapters.Practice.ReadingBooks;
using SpeedrunMod.Chapters.Practice.StartOfGame;
using SpeedrunMod.Chapters.Practice.TheBasement;

namespace SpeedrunMod.Chapters.Practice;

public static class PracticeManager
{
    private static IMinigameRun _run;

    internal static void Initialize()
    {
        ChapterSelector.MinigameLoaded += Begin;
        ChapterSelector.ChapterResolved += OnChapterResolved;
        ChapterSelector.MinigameCleared += End;
    }

    internal static void Update()
    {
        if (ChapterSelector.IsLoading || _run == null)
        {
            return;
        }

        _run.Tick();
    }

    private static void Begin(MinigameKey minigame)
    {
        _run = RunFor(minigame);
        _run?.Begin();
    }

    private static void End()
    {
        _run = null;
    }

    private static void OnChapterResolved(GameChapter chapter)
    {
        _run?.OnChapterResolved(chapter);
    }

    private static IMinigameRun RunFor(MinigameKey key) => key switch
    {
        MinigameKey.TamagotchiCutting => new TamagotchiCuttingMinigame(),
        MinigameKey.TamagotchiFull => new TamagotchiFullMinigame(),
        MinigameKey.MakeMannequin => new MannequinMinigame(),
        MinigameKey.ConnectTheDots => new ConnectTheDotsMinigame(),
        MinigameKey.MilaMinigames => new MilaMinigames(),
        MinigameKey.FullTheBasement => new FullTheBasement(),
        _ => null,
    };
}
