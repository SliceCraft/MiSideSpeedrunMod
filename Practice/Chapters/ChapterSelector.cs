using UnityEngine.SceneManagement;
using SpeedrunMod.Events;
using SpeedrunMod.Practice.Minigames;
using SpeedrunMod.Utils;

namespace SpeedrunMod.Practice.Chapters;

public static class ChapterSelector
{
    private static ChapterKey _pendingChapter = ChapterKey.None;
    private static MinigameKey _pendingMinigame = MinigameKey.None;
    private static ChapterKey _loadingChapter = ChapterKey.None;
    private static MinigameKey _loadingMinigame = MinigameKey.None;

    internal static bool IsLoading =>
        _pendingChapter != ChapterKey.None || _loadingChapter != ChapterKey.None;

    internal static GameChapter CurrentChapter { get; private set; } = ChapterResolver.None;

    internal static ChapterMinigame CurrentMinigame { get; private set; } = MinigameResolver.None;

    internal static void Initialize()
    {
        CurrentChapter = ChapterResolver.None;
        CurrentMinigame = MinigameResolver.None;
        SceneLoadedEvent.SceneLoaded += OnSceneLoad;
    }

    internal static void Load(ChapterKey chapterId, MinigameKey minigameId = MinigameKey.None)
    {
        var chapter = ChapterResolver.Get(chapterId);
        if (chapter == null || !chapter.IsPlayable)
        {
            Plugin.Log.LogWarning($"ChapterSelector.Load: {chapterId} is not playable");
            return;
        }

        var minigame = MinigameResolver.Get(minigameId);
        if (minigameId != MinigameKey.None && (minigame.Key != minigameId || !chapter.SupportsMinigame(minigame)))
        {
            Plugin.Log.LogWarning($"ChapterSelector.Load: {chapter.DisplayName} does not support {minigameId}");
            return;
        }

        if (OnMainMenu() || CanFastReload(chapter, minigameId))
        {
            Enter(chapter, minigameId);
            return;
        }

        var controller = GameUtil.GetGameController();
        if (controller == null)
        {
            Plugin.Log.LogWarning($"ChapterSelector.Load: no game controller, {chapter.DisplayName} was not loaded");
            return;
        }

        _pendingChapter = chapter.Key;
        _pendingMinigame = minigameId;
        controller.ExitGame();
    }

    private static void OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        if (_pendingChapter != ChapterKey.None && scene.name == MainMenuScene())
        {
            var chapter = ChapterResolver.Get(_pendingChapter);
            var minigame = _pendingMinigame;
            _pendingChapter = ChapterKey.None;
            _pendingMinigame = MinigameKey.None;
            Plugin.Log.LogInfo($"ChapterSelector.OnSceneLoad: menu arrived, entering {chapter} minigame={minigame}");
            Enter(chapter, minigame);
            return;
        }

        if (scene.name == ChapterResolver.Get(ChapterKey.Loading).SceneName)
        {
            return;
        }

        if (_loadingChapter != ChapterKey.None && scene.name == ChapterResolver.Get(_loadingChapter).SceneName)
        {
            CurrentChapter = ChapterResolver.Get(_loadingChapter);
            CurrentMinigame = MinigameResolver.Get(_loadingMinigame);
            var minigame = _loadingMinigame;
            _loadingChapter = ChapterKey.None;
            _loadingMinigame = MinigameKey.None;
            Plugin.Log.LogInfo(
                $"ChapterSelector.OnSceneLoad: arrived {CurrentChapter} minigame={CurrentMinigame} mode={mode}");
            if (minigame != MinigameKey.None)
            {
                PracticeManager.Begin(minigame);
            }

            return;
        }

        _loadingChapter = ChapterKey.None;
        _loadingMinigame = MinigameKey.None;
        var arrived = ChapterResolver.ResolveChapter(scene.name);
        if (PracticeManager.Continue(arrived))
        {
            return;
        }

        CurrentChapter = arrived;
        CurrentMinigame = MinigameResolver.None;
    }

    private static void Enter(GameChapter chapter, MinigameKey minigame)
    {
        _loadingChapter = chapter.Key;
        _loadingMinigame = minigame;
        Plugin.Log.LogInfo(
            $"ChapterSelector.Enter: {chapter} scene={chapter.SceneName} levelLoad={chapter.LevelLoad} minigame={minigame}");

        GlobalGame.LoadingLevel = chapter.SceneName;
        GlobalGame.nameLoadedScene = chapter.SceneName;
        GlobalGame.levelLoad = chapter.LevelLoad;
        GlobalGame.playWorld = false;
        GlobalGame.timeGameplay = false;
        Location4ChangeSide.ResetData();
        SceneManager.LoadScene(ChapterResolver.Get(ChapterKey.Loading).SceneName);
    }

    private static bool CanFastReload(GameChapter target, MinigameKey minigameId)
    {
        if (CurrentChapter == null || target == null)
        {
            return false;
        }

        if (CurrentChapter.Key == ChapterKey.Novels && target.Key != ChapterKey.Novels)
        {
            return false;
        }

        var minigame = minigameId == MinigameKey.None ? null : MinigameResolver.Get(minigameId);
        return target.CanFastReload(minigame);
    }

    private static bool OnMainMenu() => SceneManager.GetActiveScene().name == MainMenuScene();

    private static string MainMenuScene() => ChapterResolver.Get(ChapterKey.MainMenu).SceneName;
}
