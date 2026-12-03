using UnityEngine;
using UnityEngine.SceneManagement;

namespace SpeedrunMod.Practice.TheBasement;

public class FullTheBasement
{
    private static bool _cleanupQueued;

    public static void StartRun()
    {
        _cleanupQueued = true;
        PracticeManager.SelectedGame = PracticeGames.FullTheBasement;
        GlobalGame.LoadingLevel = "Scene 6 - BasementFirst";
        SceneManager.LoadScene("SceneLoading");
    }

    public static void Update()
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