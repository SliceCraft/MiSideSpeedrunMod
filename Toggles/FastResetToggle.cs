using SpeedrunMod.Configs;
using SpeedrunMod.Menus.Keybinds;
using SpeedrunMod.Notifications;
using SpeedrunMod.Practice.Chapters;
using SpeedrunMod.Practice.Minigames;
using SpeedrunMod.Utils;
using UnityEngine;

namespace SpeedrunMod.Toggles;

internal static class FastResetToggle
{
    private enum FastResetAction
    {
        RestartChapter,
        NewGame,
        PreviousChapter,
        NextChapter,
    }

    private const float PreviewIntervalSeconds = 1f;
    private static float? _holdStartRealtime;
    private static float? _lastPreviewRealtime;

    internal static void Update()
    {
        if (!FastResetConfig.EnableFastReset.Value) return;
        if (KeybindCapture.IsCapturing()) return;
        if (ChapterSelector.IsLoading)
        {
            _holdStartRealtime = null;
            _lastPreviewRealtime = null;
            return;
        }
        if (!GameUtil.IsInGame()) return;

        var chapterKey = FastResetConfig.ResetChapterKey.Value;

        if (Input.GetKeyDown(chapterKey))
        {
            _holdStartRealtime = Time.realtimeSinceStartup;
            _lastPreviewRealtime = null;
        }

        if (!_holdStartRealtime.HasValue || !Input.GetKey(chapterKey))
        {
            _holdStartRealtime = null;
            _lastPreviewRealtime = null;
            return;
        }

        var elapsed = Time.realtimeSinceStartup - _holdStartRealtime.Value;
        var holdNeeded = FastResetConfig.HoldSeconds.Value;
        var action = ResolveAction();
        var target = ChapterFor(action);

        if (elapsed < holdNeeded)
        {
            var now = Time.realtimeSinceStartup;
            var intervalElapsed = !_lastPreviewRealtime.HasValue || now - _lastPreviewRealtime.Value >= PreviewIntervalSeconds;
            if (!intervalElapsed) return;

            _lastPreviewRealtime = now;
            var remaining = Mathf.Max(0f, holdNeeded - elapsed);
            var preview = Preview(target, remaining);
            if (!string.IsNullOrEmpty(preview))
            {
                NotificationManager.Show(new NotificationMessage(preview));
            }

            return;
        }

        _holdStartRealtime = null;
        _lastPreviewRealtime = null;

        if (target == null || !target.IsPlayable)
        {
            Plugin.Log.LogWarning($"FastResetToggle.Update: {action} has no playable chapter");
            return;
        }

        var minigame = action == FastResetAction.RestartChapter && ChapterSelector.CurrentMinigame != null
            ? ChapterSelector.CurrentMinigame.Key
            : MinigameKey.None;
        ChapterSelector.Load(target.Key, minigame);
    }

    private static FastResetAction ResolveAction()
    {
        if (Input.GetKey(FastResetConfig.NewGameKey.Value))
            return FastResetAction.NewGame;
        if (Input.GetKey(FastResetConfig.PreviousChapterKey.Value))
            return FastResetAction.PreviousChapter;
        if (Input.GetKey(FastResetConfig.NextChapterKey.Value))
            return FastResetAction.NextChapter;

        return FastResetAction.RestartChapter;
    }

    private static GameChapter ChapterFor(FastResetAction action)
    {
        switch (action)
        {
            case FastResetAction.NewGame:
                return ChapterResolver.Get(ChapterKey.StartOfTheGame);
            case FastResetAction.PreviousChapter:
                return ChapterResolver.ResolvePreviousChapter(ChapterSelector.CurrentChapter);
            case FastResetAction.NextChapter:
                return ChapterResolver.ResolveNextChapter(ChapterSelector.CurrentChapter);
            default:
                return ChapterSelector.CurrentChapter;
        }
    }

    private static string Preview(GameChapter target, float secondsRemaining)
    {
        var prefix = $"Fast reset in {secondsRemaining:F0} s";
        if (target != null && target.IsPlayable)
        {
            return $"{prefix}: {target.DisplayName}";
        }

#if DEBUG
        return $"{prefix}: chapter '{target?.DisplayName ?? "null"}' is not valid";
#else
        return string.Empty;
#endif
    }
}
