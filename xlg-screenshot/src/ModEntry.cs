using System.IO;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using xlg_screenshot.Config;
using xlg_screenshot.Screenshot;

namespace xlg_screenshot
{
    public class ModEntry : Mod
    {
        private static IModEvents? events;
        private Config.Config? config;
        private ScreenshotService? screenshotService;

        public static IModEvents Events => events!;

        public override void Entry(IModHelper helper)
        {
            events = helper.Events;

            config = helper.ReadConfig<Config.Config>();

            string saveDir = Path.Combine(helper.DirectoryPath, config?.SaveDirectory ?? "Screenshots");
            screenshotService = new ScreenshotService(config, Monitor, saveDir);

            helper.Events.Input.ButtonPressed += OnButtonPressed;

            Monitor.Log("xlg-screenshot mod loaded!", LogLevel.Info);
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (e.Button == SButton.F12)
            {
                screenshotService?.RequestCapture();
            }
        }
    }
}