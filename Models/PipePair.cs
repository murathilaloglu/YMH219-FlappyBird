using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace YMH219_FlappyBird.Models
{
    /// <summary>
    /// Oyundaki engel çiftini (üst ve alt borular) temsil eder.
    /// Konum güncelleme, ekran dışı kontrolü ve çarpışma tespitini yönetir.
    /// </summary>
    public class PipePair
    {
        public float X { get; set; }
        public float Width { get; set; } = 64f;
        public float Gap { get; set; } = 150f;
        public float TopHeight { get; set; }
        public float BottomY => TopHeight + Gap;
        public float Speed { get; set; } = 3.2f;
        public bool Passed { get; set; } = false;

        private const float CapHeight = 24f;
        private const float CapOverhang = 5f;

        public PipePair(float startX, float topHeight, float gap = 150f, float speed = 3.2f)
        {
            X = startX;
            TopHeight = topHeight;
            Gap = gap;
            Speed = speed;
            Passed = false;
        }

        public void Update()
        {
            X -= Speed;
        }

        public bool IsOffScreen()
        {
            return X + Width + CapOverhang < 0;
        }

        public bool CheckCollision(RectangleF birdBounds, float groundY)
        {
            // Üst boru sınırları
            RectangleF topPipeBounds = new RectangleF(X, 0, Width, TopHeight);
            // Alt boru sınırları
            float bottomPipeHeight = Math.Max(0, groundY - BottomY);
            RectangleF bottomPipeBounds = new RectangleF(X, BottomY, Width, bottomPipeHeight);

            return birdBounds.IntersectsWith(topPipeBounds) || birdBounds.IntersectsWith(bottomPipeBounds);
        }

        public void Draw(Graphics g, float groundY)
        {
            g.SmoothingMode = SmoothingMode.None; // Piksel/Retro görünüm borularda daha net durur

            Color pipeBodyColor = Color.FromArgb(115, 191, 46);
            Color pipeDarkColor = Color.FromArgb(83, 140, 31);
            Color pipeHighlight = Color.FromArgb(160, 230, 80);
            Color pipeBorder = Color.FromArgb(40, 70, 15);

            using (var bodyBrush = new SolidBrush(pipeBodyColor))
            using (var darkBrush = new SolidBrush(pipeDarkColor))
            using (var highlightBrush = new SolidBrush(pipeHighlight))
            using (var borderPen = new Pen(pipeBorder, 2f))
            {
                // 1. Üst Boru Gövdesi
                g.FillRectangle(bodyBrush, X, 0, Width, TopHeight - CapHeight);
                // Vurgu ve gölge
                g.FillRectangle(highlightBrush, X + 4, 0, 8, TopHeight - CapHeight);
                g.FillRectangle(darkBrush, X + Width - 12, 0, 8, TopHeight - CapHeight);
                g.DrawRectangle(borderPen, X, -2, Width, TopHeight - CapHeight + 2);

                // Üst Boru Başlığı (Cap)
                float topCapX = X - CapOverhang;
                float topCapY = TopHeight - CapHeight;
                float capWidth = Width + CapOverhang * 2;
                g.FillRectangle(bodyBrush, topCapX, topCapY, capWidth, CapHeight);
                g.FillRectangle(highlightBrush, topCapX + 5, topCapY, 9, CapHeight);
                g.FillRectangle(darkBrush, topCapX + capWidth - 14, topCapY, 9, CapHeight);
                g.DrawRectangle(borderPen, topCapX, topCapY, capWidth, CapHeight);

                // 2. Alt Boru
                float bottomCapY = BottomY;
                g.FillRectangle(bodyBrush, topCapX, bottomCapY, capWidth, CapHeight);
                g.FillRectangle(highlightBrush, topCapX + 5, bottomCapY, 9, CapHeight);
                g.FillRectangle(darkBrush, topCapX + capWidth - 14, bottomCapY, 9, CapHeight);
                g.DrawRectangle(borderPen, topCapX, bottomCapY, capWidth, CapHeight);

                // Alt Boru Gövdesi
                float bottomBodyY = bottomCapY + CapHeight;
                float bottomBodyHeight = Math.Max(0, groundY - bottomBodyY);
                g.FillRectangle(bodyBrush, X, bottomBodyY, Width, bottomBodyHeight);
                g.FillRectangle(highlightBrush, X + 4, bottomBodyY, 8, bottomBodyHeight);
                g.FillRectangle(darkBrush, X + Width - 12, bottomBodyY, 8, bottomBodyHeight);
                g.DrawRectangle(borderPen, X, bottomBodyY, Width, bottomBodyHeight + 2);
            }
        }
    }
}
