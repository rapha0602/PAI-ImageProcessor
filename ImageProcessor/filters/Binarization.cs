using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace ImageProcessor.Filters
{
    public static class Binarization
    {
        public static Image<Rgba32> Apply(Image<Rgba32> img)
        {
            var o = img.Clone();
            for (int y = 0; y < o.Height; y++)
                for (int x = 0; x < o.Width; x++)
                {
                    var p = o[x,y];
                    byte g = (byte)((p.R+p.G+p.B)/3);
                    byte v = g > 128 ? (byte)255 : (byte)0;
                    o[x,y] = new Rgba32(v,v,v);
                }
            return o;
        }
    }
}
