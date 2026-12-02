using MenuLib.API;
using MenuLib.API.Factories;
using SpeedrunMod.Configs;
using SpeedrunMod.Menus.Practice;

namespace SpeedrunMod.Menus;

public class GeneralMenu
{
    private static MenuOption _lockMouseToScreenOption;

    private static string LockMouseToScreenMenuLabel =>
        ModConfig.LockMouseToScreen.Value
            ? "LOCK MOUSE TO SCREEN ENABLED"
            : "LOCK MOUSE TO SCREEN DISABLED";

    public static GameMenu CreateMenu(GameMenu previousMenu)
    {
        GameMenu menu = new MenuFactory()
            .SetTitle("GENERAL")
            .SetBackButton(previousMenu)
            .Build();

        _lockMouseToScreenOption = new MenuOptionFactory()
            .SetName(ModConfig.LockMouseToScreen.Value ? "LOCK MOUSE TO SCREEN ENABLED" : "LOCK MOUSE TO SCREEN DISABLED")
            .SetParent(menu)
            .PlaceOptionBefore(menu.MenuOptions.Count - 1)
            .SetNextLocation(menu)
            .SetOnClick(ToggleLockMouseToScreen)
            .Build();

        return menu;
    }

    private static void ToggleLockMouseToScreen()
    {
        ModConfig.LockMouseToScreen.Value = !ModConfig.LockMouseToScreen.Value;
        SetMenuOptionText(_lockMouseToScreenOption, LockMouseToScreenMenuLabel);
    }

    private static void SetMenuOptionText(MenuOption menuOption, string text)
    {
        if (menuOption == null) return;

        menuOption.Text = text;

        if (menuOption.TextComponent != null)
        {
            menuOption.TextComponent.text = text;
        }
    }
}