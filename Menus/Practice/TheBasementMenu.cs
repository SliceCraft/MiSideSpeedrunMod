using MenuLib.API;
using MenuLib.API.Factories;
using SpeedrunMod.Chapters;
using SpeedrunMod.Chapters.Minigames;

namespace SpeedrunMod.Menus.Practice;

public class TheBasementMenu
{
    public static GameMenu CreateMenu(GameMenu previousMenu)
    {
        GameMenu menu = new MenuFactory()
            .SetTitle("THE BASEMENT")
            .SetBackButton(previousMenu)
            .Build();

        new MenuOptionFactory()
            .SetName("FULL BASEMENT RUN")
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(menu)
            .SetOnClick(() => ChapterSelector.Load(ChapterKey.TheBasement, MinigameKey.FullTheBasement))
            .Build();

        return menu;
    }
}