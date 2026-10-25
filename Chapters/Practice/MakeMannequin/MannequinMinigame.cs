using SpeedrunMod.Chapters.Minigames;
using SpeedrunMod.Chapters;
using UnityEngine;

namespace SpeedrunMod.Chapters.Practice.MakeMannequin;

public class MannequinMinigame : IMinigameRun
{
    private static bool _loadQueued;
    private static bool _automateLoadQueued;
    private static MinigamesAutomate _minigamesAutomate;

    public static void QueueLoad()
    {
        _loadQueued = true;
    }

    public void Begin() => QueueLoad();

    public void Tick() => Update();

    internal static void Update()
    {
        if (_loadQueued)
        {
            _loadQueued = false;
            Load();
        }

        if (_automateLoadQueued)
        {
            _automateLoadQueued = false;
            _minigamesAutomate.StartLoading();
        }

        if (_minigamesAutomate == null) return;
        if (!_minigamesAutomate.asyncLoading.isDone || !_minigamesAutomate.loading) return;
        _minigamesAutomate.loading = false;
        _minigamesAutomate.StartGame();
    }

    private static void Load()
    {
        _minigamesAutomate = Object.FindObjectOfType<MinigamesAutomate>(true);
        if (_minigamesAutomate == null)
        {
            Plugin.Log.LogInfo("No minigamesAutomate found while loading MakeMannequin");
            return;
        }

        EnsureParentsLoaded(_minigamesAutomate.gameObject);
        _automateLoadQueued = true;
    }

    private static void EnsureParentsLoaded(GameObject go)
    {
        while (go != null)
        {
            go.active = true;
            if (go.transform.parent != null)
            {
                go = go.transform.parent.gameObject;
                continue;
            }

            break;
        }
    }
}
