using MenuLib.API;
using MenuLib.API.Factories;
using SpeedrunMod.Menus.FastReset;
using SpeedrunMod.Menus.Frames;
using SpeedrunMod.Menus.Hitboxes;
using SpeedrunMod.Menus.Overlay;
using SpeedrunMod.Menus.Practice;
using SpeedrunMod.Utils;
using UnityEngine;

namespace SpeedrunMod.Menus;

public static class ModMenu
{
    private static bool Outdated => VersionChecker.UpdateAvailable;

    public static void CreateMenu(GameMenu menu)
    {
        GameMenu generalMenu = GeneralMenu.CreateMenu(menu);

        new MenuOptionFactory()
            .SetName("GENERAL")
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(generalMenu)
            .Build();

        GameMenu practiceMenu = PracticeMenu.CreateMenu(menu);

        new MenuOptionFactory()
            .SetName("PRACTICE")
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(practiceMenu)
            .Build();

        GameMenu fpsSettingsMenu = FpsSettingsMenu.CreateMenu(menu);

        new MenuOptionFactory()
            .SetName("FPS SETTINGS")
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(fpsSettingsMenu)
            .Build();

        GameMenu refreshRateSettingsMenu = RefreshRateSettingsMenu.CreateMenu(menu);

        new MenuOptionFactory()
            .SetName("REFRESH RATE")
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(refreshRateSettingsMenu)
            .Build();

        GameMenu debugSettingsMenu = OverlaySettingsMenu.CreateMenu(menu);

        new MenuOptionFactory()
            .SetName("OVERLAY")
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(debugSettingsMenu)
            .Build();

        GameMenu fastResetSettingsMenu = FastResetSettingsMenu.CreateMenu(menu);

        new MenuOptionFactory()
            .SetName("FAST RESET")
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(fastResetSettingsMenu)
            .Build();

        GameMenu hitboxesSettingsMenu = HitboxesSettingsMenu.CreateMenu(menu);

        new MenuOptionFactory()
            .SetName("HITBOXES")
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(hitboxesSettingsMenu)
            .Build();

        GameMenu skipsSettingsMenu = SkipsSettingsMenu.CreateMenu(menu);

        new MenuOptionFactory()
            .SetName("SKIPS")
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(skipsSettingsMenu)
            .Build();

        GameMenu softlocksSettingsMenu = SoftlocksSettingsMenu.CreateMenu(menu);

        new MenuOptionFactory()
            .SetName("SOFTLOCKS")
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(softlocksSettingsMenu)
            .Build();

        new MenuOptionFactory()
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .BuildMenuDivider();

        new MenuOptionFactory()
            .SetName(name: Outdated ? "INSTALL LATEST VERSION FROM GITHUB" : "GITHUB PAGE")
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(menu)
            .SetOnClick(OpenGithub)
            .Build();
    }

    private static void OpenGithub()
    {
        Application.OpenURL(
            url: VersionChecker.UpdateAvailable ? VersionChecker.DownloadUrl : VersionChecker.RepoUrl);
    }
}
