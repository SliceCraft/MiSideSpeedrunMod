using SpeedrunMod.Chapters;

namespace SpeedrunMod.Chapters.Minigames;

internal interface IMinigameRun
{
    void Begin();
    void Tick();

    void OnChapterResolved(GameChapter chapter) { }
}
