using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System.Reflection;

namespace ImageWatermark
{
    public class WatermarkProcessor
    {
        public void AddImageWatermark(string inputPath, string outputPath)
        {
            var assembly = Assembly.GetExecutingAssembly();
            string resourceName = "ImageWatermark.Assets.logo.png";
            using Stream? resourceStream = assembly.GetManifestResourceStream(resourceName);
            if (resourceStream == null)
                throw new Exception("The logo was not found in the library.");

            using var image = Image.Load(inputPath);
            using var watermark = Image.Load(resourceStream);
            float opacity = 0.7f;
            int newWidth = image.Width / 5;
            int newHeight = (int)(watermark.Height * ((float)newWidth / watermark.Width));
            watermark.Mutate(x => x.Resize(newWidth, newHeight));
            int marginX = (int)(image.Width * 0.01);
            int marginY = (int)(image.Height * 0.01);
            int xPos = marginX;
            int yPos = image.Height - watermark.Height - marginY;
            image.Mutate(ctx => ctx.DrawImage(watermark, new Point(xPos, yPos), opacity));
            image.Save(outputPath);
        }

    }
}
