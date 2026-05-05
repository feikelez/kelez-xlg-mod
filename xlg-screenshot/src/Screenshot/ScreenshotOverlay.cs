using System.Globalization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using xlg_screenshot.Config;

namespace xlg_screenshot.Screenshot
{
    public class ScreenshotOverlay
    {
        private readonly Config.Config config;

        public ScreenshotOverlay(Config.Config config)
        {
            this.config = config;
        }

        public void DrawOverlayOnTexture(GraphicsDevice graphicsDevice, Texture2D texture,
            string dateTimeText, string locationText)
        {
            Color textColor = ParseHexColor(config.TextColor);
            float bgOpacity = (float)config.BackgroundOpacity;

            string fullText = dateTimeText;
            if (config.ShowLocation && !string.IsNullOrEmpty(locationText))
            {
                fullText += " | " + locationText;
            }

            using var renderTarget = new RenderTarget2D(
                graphicsDevice,
                texture.Width,
                texture.Height);

            var oldRenderTargets = graphicsDevice.GetRenderTargets();
            graphicsDevice.SetRenderTarget(renderTarget);
            graphicsDevice.Clear(Color.Black);

            var spriteBatch = new SpriteBatch(graphicsDevice);
            spriteBatch.Begin();

            spriteBatch.Draw(texture, new Vector2(0, 0), Color.White);

            Vector2 textSize = Game1.dialogueFont.MeasureString(fullText);

            int baseX = 10;
            int baseY = texture.Height - (int)textSize.Y - 10;

            Rectangle bgRect = new Rectangle(
                baseX - 10,
                baseY - 5,
                (int)textSize.X + 20,
                (int)textSize.Y + 10
            );

            spriteBatch.Draw(Game1.staminaRect, bgRect, new Color(0, 0, 0, bgOpacity));

            spriteBatch.DrawString(
                Game1.dialogueFont,
                fullText,
                new Vector2(baseX, baseY),
                textColor
            );

            spriteBatch.End();

            graphicsDevice.SetRenderTargets(oldRenderTargets);

            var finalPixels = new Color[texture.Width * texture.Height];
            renderTarget.GetData(finalPixels);
            texture.SetData(finalPixels);
        }

        private Color ParseHexColor(string hex)
        {
            try
            {
                hex = hex.TrimStart('#');
                if (hex.Length == 6)
                {
                    int r = int.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
                    int g = int.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
                    int b = int.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
                    return new Color(r, g, b);
                }
            }
            catch
            {
            }
            return Color.White;
        }
    }
}