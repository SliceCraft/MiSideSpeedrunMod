using SpeedrunMod.Chapters.Minigames;
using UnityEngine;

namespace SpeedrunMod.Chapters.Practice.TheBasement;

internal class FullTheBasement : IMinigameRun
{
    private bool _cleanupQueued;

    public void Begin() => _cleanupQueued = true;

    public void OnChapterResolved(GameChapter chapter)
    {
        if (chapter.Key == ChapterKey.BeyondTheWorld || chapter.Key == ChapterKey.Cappie)
        {
            // Use the full chapter reload to clear the player state before looping,
            // rather than the upstream detour through the real room.
            ChapterSelector.Load(ChapterKey.TheBasement, MinigameKey.FullTheBasement);
        }
    }

    public void Tick()
    {
        // We try to turn the door back on so everything looks normal but this door won't be available in the first few frames
        // so we just continually try until it does show up.
        if (_cleanupQueued)
        {
            Location6 location6 = Object.FindObjectOfType<Location6>();
            GameObject basementDoorFrame = location6?.gameObject.transform.Find("House/HouseGameNormal Tamagotchi/HouseGame Tamagotchi/House/General/BasementDoorFrame")?.gameObject;

            if (basementDoorFrame == null)
            {
                return;
            }

            basementDoorFrame.active = true;
            _cleanupQueued = false;
        }
    }
}