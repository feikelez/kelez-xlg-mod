using System;
using System.IO;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using xlg_screenshot.Config;

namespace xlg_screenshot.Screenshot
{
    public class ScreenshotService
    {
        private readonly Config.Config config;
        private readonly IMonitor monitor;
        private readonly string saveDirectory;
        private readonly ScreenshotHelper helper;
        private readonly ScreenshotOverlay overlay;

        private RenderTarget2D? renderTarget;
        private bool isCapturing;

        public ScreenshotService(Config.Config config, IMonitor monitor, string saveDirectory)
        {
            this.config = config;
            this.monitor = monitor;
            this.saveDirectory = saveDirectory;
            this.helper = new ScreenshotHelper();
            this.overlay = new ScreenshotOverlay(config);
            this.isCapturing = false;
        }

        public void RequestCapture()
        {
            if (!isCapturing)
            {
                isCapturing = true;
                ModEntry.Events.Display.Rendering += OnRendering;
            }
        }

        private void OnRendering(object? sender, RenderingEventArgs e)
        {
            if (!isCapturing) return;

            var graphicsDevice = Game1.graphics.GraphicsDevice;
            int width = graphicsDevice.Viewport.Width;
            int height = graphicsDevice.Viewport.Height;

            // 创建渲染目标
            renderTarget = new RenderTarget2D(graphicsDevice, width, height);
            graphicsDevice.SetRenderTarget(renderTarget);

            ModEntry.Events.Display.Rendering -= OnRendering;
            ModEntry.Events.Display.RenderedWorld += OnRenderedWorld;
        }

        private void OnRenderedWorld(object? sender, RenderedWorldEventArgs e)
        {
            if (!isCapturing || renderTarget == null) return;

            isCapturing = false;
            ModEntry.Events.Display.RenderedWorld -= OnRenderedWorld;

            try
            {
                var graphicsDevice = Game1.graphics.GraphicsDevice;
                graphicsDevice.SetRenderTarget(null);

                int width = renderTarget.Width;
                int height = renderTarget.Height;

                using var resultTexture = new Texture2D(graphicsDevice, width, height, false, SurfaceFormat.Color);
                var pixels = new Color[width * height];
                renderTarget.GetData(pixels);
                resultTexture.SetData(pixels);

                string dateTimeText = helper.GetFullInfoString();
                string locationText = config.ShowLocation ? helper.GetLocationName() : "";

                overlay.DrawOverlayOnTexture(graphicsDevice, resultTexture, dateTimeText, locationText);

                if (!Directory.Exists(saveDirectory))
                {
                    Directory.CreateDirectory(saveDirectory);
                }

                string fileName = $"screenshot_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                string filePath = Path.Combine(saveDirectory, fileName);

                using var stream = File.OpenWrite(filePath);
                resultTexture.SaveAsPng(stream, width, height);

                monitor.Log($"截图已保存: {filePath}", LogLevel.Info);
            }
            catch (Exception ex)
            {
                monitor.Log($"截图失败: {ex.Message}\n{ex.StackTrace}", LogLevel.Error);
            }
            finally
            {
                renderTarget?.Dispose();
                renderTarget = null;
            }
        }
    }
}