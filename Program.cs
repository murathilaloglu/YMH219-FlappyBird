using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using YMH219_FlappyBird.Engine;

namespace YMH219_FlappyBird
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--screenshot")
            {
                GenerateScreenshots();
                return;
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }

        private static void GenerateScreenshots()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            // Proje kök dizini (bin/Debug/... seviyesinden yukarı çık)
            string projectRoot = Path.GetFullPath(Path.Combine(baseDir, @"..\..\.."));
            string screenDir = Path.Combine(projectRoot, "screenshots");
            Directory.CreateDirectory(screenDir);

            int width = 464;
            int height = 601;

            // 1. Ekran Görüntüsü: Oynanış (Gameplay)
            var engine = new GameEngine(width, height);
            engine.HandleInput(); // Başlat
            for (int i = 0; i < 45; i++)
            {
                engine.Update();
            }

            using (var bmp = new Bitmap(width, height))
            using (var g = Graphics.FromImage(bmp))
            {
                engine.Draw(g);
                string path1 = Path.Combine(screenDir, "screenshot1_gameplay.png");
                bmp.Save(path1, ImageFormat.Png);
                Console.WriteLine($"Screenshot saved: {path1}");
            }

            // 2. Ekran Görüntüsü: Game Over
            engine.ResetGame();
            engine.HandleInput();
            // Yere düşürüp game over tetikleyelim
            for (int i = 0; i < 150; i++)
            {
                engine.Update();
            }

            using (var bmp = new Bitmap(width, height))
            using (var g = Graphics.FromImage(bmp))
            {
                engine.Draw(g);
                string path2 = Path.Combine(screenDir, "screenshot2_gameover.png");
                bmp.Save(path2, ImageFormat.Png);
                Console.WriteLine($"Screenshot saved: {path2}");
            }
        }
    }
}
