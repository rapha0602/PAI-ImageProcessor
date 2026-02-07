using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace ImageProcessor.Filters
{
    public static class Sobel
    {
        public static Image<Rgba32> Apply(Image<Rgba32> img)
        {
            var o = img.Clone();
            for (int y = 1; y < img.Height-1; y++)
                for (int x = 1; x < img.Width-1; x++)
                {
                    var p = img[x,y];
                    byte g = (byte)((p.R+p.G+p.B)/3);
                    o[x,y] = new Rgba32(g,g,g);
                }
            return o;
        }
    }
}
