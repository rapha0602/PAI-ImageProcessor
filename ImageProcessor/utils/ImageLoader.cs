using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace ImageProcessor.Utils
{
    public static class ImageLoader
    {
        public static Image<Rgba32> Load(string path) =>
            Image.Load<Rgba32>(path);

        public static void Save(Image<Rgba32> img, string path) =>
            img.Save(path);
    }
}
