using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace YMH219_FlappyBird.Models
{
    /// <summary>
    /// Oyundaki kuş nesnesini temsil eder.
    /// Konum, yerçekimi, zıplama mekaniği ve görsel çizimden sorumludur.
    /// </summary>
    public class Bird
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float VelocityY { get; private set; }
        public float Gravity { get; set; } = 0.55f;
        public float JumpStrength { get; set; } = -8.5f;
        public float Width { get; set; } = 38f;
        public float Height { get; set; } = 28f;
        public bool IsAlive { get; set; } = true;

        private float _rotation = 0f;

        public Bird(float startX, float startY)
        {
            X = startX;
            Y = startY;
            VelocityY = 0f;
            IsAlive = true;
        }

        public void Jump()
        {
            if (!IsAlive) return;
            VelocityY = JumpStrength;
        }

        public void Update(float groundY)
        {
            VelocityY += Gravity;
            Y += VelocityY;

            // Yukarı sınır kontrolü
            if (Y < 0)
            {
                Y = 0;
                VelocityY = 0;
            }

            // Zemine çarpma kontrolü
            if (Y + Height >= groundY)
            {
                Y = groundY - Height;
                VelocityY = 0;
                IsAlive = false;
            }

            // Dönme açısını hıza göre ayarla
            _rotation = Math.Clamp(VelocityY * 3.5f, -30f, 75f);
        }

        public RectangleF GetBounds()
        {
            // Çarpışma kutusunu biraz daraltarak daha adil bir oynanış sunalım
            return new RectangleF(X + 4, Y + 4, Width - 8, Height - 8);
        }

        public void Draw(Graphics g)
        {
            GraphicsState state = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Kuşun merkezinde döndür
            float centerX = X + Width / 2f;
            float centerY = Y + Height / 2f;
            g.TranslateTransform(centerX, centerY);
            g.RotateTransform(_rotation);
            g.TranslateTransform(-centerX, -centerY);

            // 1. Gövde (Sarı Kuş)
            using (var bodyBrush = new SolidBrush(Color.FromArgb(255, 215, 0)))
            using (var borderPen = new Pen(Color.FromArgb(180, 130, 0), 2f))
            {
                g.FillEllipse(bodyBrush, X, Y, Width, Height);
                g.DrawEllipse(borderPen, X, Y, Width, Height);
            }

            // 2. Kanat (Açık sarı / turuncu)
            using (var wingBrush = new SolidBrush(Color.FromArgb(255, 170, 0)))
            using (var borderPen = new Pen(Color.FromArgb(160, 90, 0), 1.5f))
            {
                float wingY = (VelocityY < 0) ? Y + 8 : Y + 12;
                g.FillEllipse(wingBrush, X + 6, wingY, Width * 0.45f, Height * 0.4f);
                g.DrawEllipse(borderPen, X + 6, wingY, Width * 0.45f, Height * 0.4f);
            }

            // 3. Göz
            using (var whiteBrush = new SolidBrush(Color.White))
            using (var pupilBrush = new SolidBrush(Color.Black))
            using (var eyePen = new Pen(Color.Black, 1.2f))
            {
                float eyeX = X + Width - 14f;
                float eyeY = Y + 4f;
                g.FillEllipse(whiteBrush, eyeX, eyeY, 11f, 11f);
                g.DrawEllipse(eyePen, eyeX, eyeY, 11f, 11f);
                g.FillEllipse(pupilBrush, eyeX + 5f, eyeY + 3f, 5f, 5f);
            }

            // 4. Gaga
            using (var beakBrush = new SolidBrush(Color.FromArgb(255, 87, 34)))
            using (var beakPen = new Pen(Color.FromArgb(191, 54, 12), 1.5f))
            {
                PointF[] beakPoints = new PointF[]
                {
                    new PointF(X + Width - 4, Y + Height * 0.45f),
                    new PointF(X + Width + 10, Y + Height * 0.6f),
                    new PointF(X + Width - 4, Y + Height * 0.75f)
                };
                g.FillPolygon(beakBrush, beakPoints);
                g.DrawPolygon(beakPen, beakPoints);
            }

            g.Restore(state);
        }
    }
}
