using System;
using UnityEngine.SceneManagement;
using SpeedrunMod.Chapters.Minigames;
using SpeedrunMod.Events;
using SpeedrunMod.Utils;

namespace SpeedrunMod.Chapters;

public static class ChapterSelector
{
    private enum LoadPhase
    {
        None,
        WaitingForMenu,
        WaitingForScene,
    }

    private static LoadPhase _phase = LoadPhase.None;
    private static ChapterKey _chapter = ChapterKey.None;
    private static MinigameKey _minigame = MinigameKey.None;

    internal static event Action<MinigameKey> MinigameLoaded;

    internal static event Action<GameChapter> ChapterResolved;

    internal static event Action MinigameCleared;

    internal static bool IsLoading => _phase != LoadPhase.None;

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

        _chapter = chapter.Key;
        _minigame = minigameId;
        _phase = LoadPhase.WaitingForMenu;
        controller.ExitGame();
    }

    private static void OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        switch (_phase)
        {
            case LoadPhase.WaitingForMenu when IsMainMenu(scene):
                Enter(ChapterResolver.Get(_chapter), _minigame);
                return;

            case LoadPhase.WaitingForScene when IsLoadingScene(scene):
                return;

            case LoadPhase.WaitingForScene when scene.name == SceneName(_chapter):
                FinishEnter(mode);
                return;

            case LoadPhase.WaitingForMenu:
            case LoadPhase.WaitingForScene:
                return;
        }

        var loaded = ChapterResolver.ResolveChapter(scene.name);
        if (loaded.Key == ChapterKey.None)
        {
            return;
        }

        ChangeChapter(loaded, MinigameKey.None, mode);
    }

    private static void Enter(GameChapter chapter, MinigameKey minigame)
    {
        _chapter = chapter.Key;
        _minigame = minigame;
        _phase = LoadPhase.WaitingForScene;
        Plugin.Log.LogInfo(
            $"ChapterSelector.Enter: {chapter} scene={chapter.SceneName} levelLoad={chapter.LevelLoad} minigame={minigame}");

        GlobalGame.LoadingLevel = chapter.SceneName;
        GlobalGame.nameLoadedScene = chapter.SceneName;
        GlobalGame.levelLoad = chapter.LevelLoad;
        GlobalGame.playWorld = false;
        GlobalGame.timeGameplay = false;
        Location4ChangeSide.ResetData();
        SceneManager.LoadScene(SceneName(ChapterKey.Loading));
    }

    private static void FinishEnter(LoadSceneMode mode)
    {
        var chapter = ChapterResolver.Get(_chapter);
        var minigame = _minigame;
        ClearChapter();
        ChangeChapter(chapter, minigame, mode);
    }

    private static void ChangeChapter(GameChapter chapter, MinigameKey minigame, LoadSceneMode mode)
    {
        ChapterResolved?.Invoke(chapter);
        if (IsLoading)
        {
            return;
        }

        CurrentChapter = chapter;
        CurrentMinigame = MinigameResolver.Get(minigame);
        Plugin.Log.LogInfo(
            $"ChapterSelector.OnSceneLoad: chapter {chapter} minigame={CurrentMinigame} mode={mode}");
        if (minigame != MinigameKey.None)
        {
            MinigameLoaded?.Invoke(minigame);
            return;
        }

        MinigameCleared?.Invoke();
    }

    private static void ClearChapter()
    {
        _phase = LoadPhase.None;
        _chapter = ChapterKey.None;
        _minigame = MinigameKey.None;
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

    private static bool OnMainMenu() => IsMainMenu(SceneManager.GetActiveScene());

    private static bool IsMainMenu(Scene scene) => scene.name == SceneName(ChapterKey.MainMenu);

    private static bool IsLoadingScene(Scene scene) => scene.name == SceneName(ChapterKey.Loading);

    private static string SceneName(ChapterKey key) => ChapterResolver.Get(key).SceneName;
}
