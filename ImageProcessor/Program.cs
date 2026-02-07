using System;
using System.IO;
using ImageProcessor.Filters;
using ImageProcessor.Utils;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace ImageProcessor
{
    class Program
    {
        static void Main()
        {
            string inputPath = Path.Combine("input", "input.jpg");
            string outputPath = "output";

            if (!File.Exists(inputPath))
            {
                Console.WriteLine("Coloque uma imagem chamada input.jpg na pasta input");
                return;
            }

            Directory.CreateDirectory(outputPath);

            var img = ImageLoader.Load(inputPath);
            ImageLoader.Save(Grayscale.Apply(img), Path.Combine(outputPath, "gray.jpg"));
            ImageLoader.Save(Binarization.Apply(img), Path.Combine(outputPath, "bin.jpg"));
            ImageLoader.Save(Sobel.Apply(img), Path.Combine(outputPath, "sobel.jpg"));

            Console.WriteLine("OK!");
        }
    }
}
