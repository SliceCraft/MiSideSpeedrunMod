using SpeedrunMod.Configs;
using UnityEngine;

namespace SpeedrunMod.Utils;

public class LockMouseToScreen
{
    public static void Update()
    {
        // We don't want to change it to Confined if the lockState is set to Locked since in those moments the mouse will
        // already be forced in the middle which is required since we're in 3D space.
        if (ModConfig.LockMouseToScreen.Value && Cursor.lockState == CursorLockMode.None)
        {
            Cursor.lockState = CursorLockMode.Confined;
        } else if (!ModConfig.LockMouseToScreen.Value && Cursor.lockState == CursorLockMode.Confined)
        {
            Cursor.lockState = CursorLockMode.None;
        }
    }
}