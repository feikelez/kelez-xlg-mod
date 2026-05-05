namespace xlg_screenshot.Config
{
    public class Config
    {
        // 文字颜色 (十六进制)
        public string TextColor { get; set; } = "#FFFFFF";

        // 标注背景透明度 (0-1)
        public double BackgroundOpacity { get; set; } = 0.5;

        // 截图保存目录 (相对于游戏目录)
        public string SaveDirectory { get; set; } = "Screenshots";

        // 是否显示日期时间
        public bool ShowDateTime { get; set; } = true;

        // 是否显示位置
        public bool ShowLocation { get; set; } = true;
    }
}