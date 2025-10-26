using System.Drawing.Imaging;
using System.IO;
using FreeMote.WebP;

namespace WebPTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var wp = new WebP();
            var bmp = wp.Decode(File.ReadAllBytes("lossless1.webp"));
            bmp.Save("lossless1.png", ImageFormat.Png);
        }
    }
}
