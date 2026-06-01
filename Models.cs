using SixLabors.ImageSharp;

namespace ImageWatermark
{
    public enum WatermarkPosition
    {
        TopLeft, TopCenter, TopRight,
        MiddleLeft, MiddleCenter, MiddleRight,
        BottomLeft, BottomCenter, BottomRight,
        Custom
    }

    public class TextWatermarkOptions
    {
        public string FontFamily { get; set; } = "Arial";
        public float FontSize { get; set; } = 24;
        public Color Color { get; set; } = Color.White;
        public float Opacity { get; set; } = 0.5f;
        public WatermarkPosition Position { get; set; } = WatermarkPosition.BottomRight;
        public float XOffset { get; set; } = 10;
        public float YOffset { get; set; } = 10;
    }

    public class ImageWatermarkOptions
    {
        public float Opacity { get; set; } = 0.5f;
        public WatermarkPosition Position { get; set; } = WatermarkPosition.BottomRight;
        public float Scale { get; set; } = 0.2f;
        public float XOffset { get; set; } = 10;
        public float YOffset { get; set; } = 10;
    }
}
