using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using YMH219_FlappyBird.Models;
using YMH219_FlappyBird.Services;

namespace YMH219_FlappyBird.Engine
{
    public enum GameState
    {
        Ready,
        Running,
        GameOver,
        Paused
    }

    /// <summary>
    /// Oyun döngüsü, çarpışma testleri, nesnelerin koordinasyonu ve çizim mantığını yöneten ana motor.
    /// </summary>
    public class GameEngine
    {
        public GameState State { get; private set; } = GameState.Ready;
        public Bird PlayerBird { get; private set; }
        public List<PipePair> Pipes { get; private set; }
        public ScoreManager Score { get; private set; }

        public float ScreenWidth { get; private set; }
        public float ScreenHeight { get; private set; }
        public float GroundY => ScreenHeight - GroundHeight;
        public float GroundHeight { get; set; } = 90f;

        private readonly Random _random = new Random();
        private float _pipeSpawnDistance = 240f;
        private float _groundScrollX = 0f;

        public event Action? GameOverEvent;

        public GameEngine(float screenWidth, float screenHeight)
        {
            ScreenWidth = screenWidth;
            ScreenHeight = screenHeight;
            Score = new ScoreManager();
            PlayerBird = new Bird(80, ScreenHeight / 2 - 30);
            Pipes = new List<PipePair>();
            ResetGame();
        }

        public void Resize(float newWidth, float newHeight)
        {
            ScreenWidth = newWidth;
            ScreenHeight = newHeight;
        }

        public void ResetGame()
        {
            PlayerBird = new Bird(80, ScreenHeight / 2 - 30);
            Pipes.Clear();
            Score.Reset();
            State = GameState.Ready;

            // İlk 3 boru çiftini oluştur
            float startX = ScreenWidth + 100;
            for (int i = 0; i < 3; i++)
            {
                Pipes.Add(CreateRandomPipe(startX + (i * _pipeSpawnDistance)));
            }
        }

        private PipePair CreateRandomPipe(float x)
        {
            float minTop = 60f;
            float maxTop = GroundY - 220f;
            float topHeight = (float)_random.NextDouble() * (maxTop - minTop) + minTop;
            
            // Skor arttıkça aralık biraz daralabilir (isteğe bağlı zorluk artışı)
            float gap = Math.Max(120f, 160f - (Score.CurrentScore * 1.5f));
            float speed = 3.2f + (Score.CurrentScore * 0.1f);

            return new PipePair(x, topHeight, gap, speed);
        }

        public void HandleInput()
        {
            switch (State)
            {
                case GameState.Ready:
                    State = GameState.Running;
                    PlayerBird.Jump();
                    break;

                case GameState.Running:
                    PlayerBird.Jump();
                    break;

                case GameState.GameOver:
                    ResetGame();
                    break;
            }
        }

        public void TogglePause()
        {
            if (State == GameState.Running)
                State = GameState.Paused;
            else if (State == GameState.Paused)
                State = GameState.Running;
        }

        public void Update()
        {
            if (State != GameState.Running) return;

            // 1. Zemin kaydırma
            _groundScrollX = (_groundScrollX - 3.2f) % 24f;

            // 2. Kuş güncelleme
            PlayerBird.Update(GroundY);

            // Zemin çarpışma kontrolü
            if (!PlayerBird.IsAlive)
            {
                TriggerGameOver();
                return;
            }

            // 3. Boruları güncelle ve çarpışma kontrolü
            RectangleF birdBounds = PlayerBird.GetBounds();

            for (int i = Pipes.Count - 1; i >= 0; i--)
            {
                var pipe = Pipes[i];
                pipe.Update();

                // Çarpışma kontrolü
                if (pipe.CheckCollision(birdBounds, GroundY))
                {
                    PlayerBird.IsAlive = false;
                    TriggerGameOver();
                    return;
                }

                // Skor kontrolü (kuş borunun merkezini geçtiğinde)
                if (!pipe.Passed && pipe.X + (pipe.Width / 2) < PlayerBird.X)
                {
                    pipe.Passed = true;
                    Score.IncrementScore();
                }

                // Ekran dışına çıkan boruyu kaldır ve arkaya yeni boru ekle
                if (pipe.IsOffScreen())
                {
                    Pipes.RemoveAt(i);
                    float furthestX = GetFurthestPipeX();
                    Pipes.Add(CreateRandomPipe(furthestX + _pipeSpawnDistance));
                }
            }
        }

        private float GetFurthestPipeX()
        {
            float max = ScreenWidth;
            foreach (var p in Pipes)
            {
                if (p.X > max) max = p.X;
            }
            return max;
        }

        private void TriggerGameOver()
        {
            State = GameState.GameOver;
            GameOverEvent?.Invoke();
        }

        public void Draw(Graphics g)
        {
            // Gökyüzü arka planı (Gradient)
            using (var skyBrush = new LinearGradientBrush(
                new Point(0, 0),
                new Point(0, (int)GroundY),
                Color.FromArgb(112, 197, 206),
                Color.FromArgb(215, 240, 245)))
            {
                g.FillRectangle(skyBrush, 0, 0, ScreenWidth, GroundY);
            }

            // Arka plan bulut ve binaları
            DrawBackgroundDetails(g);

            // Boruları çiz
            foreach (var pipe in Pipes)
            {
                pipe.Draw(g, GroundY);
            }

            // Zemin çiz
            DrawGround(g);

            // Kuşu çiz
            PlayerBird.Draw(g);

            // Arayüz (HUD) ve Durum Mesajları
            DrawOverlay(g);
        }

        private void DrawBackgroundDetails(Graphics g)
        {
            // Uzak siluet binaları/ağaçları
            using (var hillBrush = new SolidBrush(Color.FromArgb(180, 220, 195)))
            {
                g.FillPie(hillBrush, -60, GroundY - 110, 320, 180, 180, 180);
                g.FillPie(hillBrush, 180, GroundY - 90, 260, 140, 180, 180);
                g.FillPie(hillBrush, 360, GroundY - 120, 300, 190, 180, 180);
            }

            // Bulutlar
            using (var cloudBrush = new SolidBrush(Color.FromArgb(235, 255, 255, 255)))
            {
                g.FillEllipse(cloudBrush, 40, 60, 70, 35);
                g.FillEllipse(cloudBrush, 80, 50, 80, 45);
                g.FillEllipse(cloudBrush, 130, 65, 60, 30);

                g.FillEllipse(cloudBrush, 320, 90, 65, 30);
                g.FillEllipse(cloudBrush, 360, 80, 75, 40);
            }
        }

        private void DrawGround(Graphics g)
        {
            // Zemin tabanı (Toprak)
            using (var groundBrush = new SolidBrush(Color.FromArgb(222, 215, 150)))
            using (var grassBrush = new SolidBrush(Color.FromArgb(115, 191, 46)))
            using (var borderPen = new Pen(Color.FromArgb(80, 140, 30), 2f))
            {
                g.FillRectangle(groundBrush, 0, GroundY, ScreenWidth, GroundHeight);
                g.FillRectangle(grassBrush, 0, GroundY, ScreenWidth, 14f);
                g.DrawLine(borderPen, 0, GroundY, ScreenWidth, GroundY);

                // Zemin çizgileri / doku deseni
                using (var linePen = new Pen(Color.FromArgb(190, 180, 120), 2f))
                {
                    for (float x = _groundScrollX; x < ScreenWidth + 24; x += 24)
                    {
                        g.DrawLine(linePen, x, GroundY + 14, x - 10, GroundY + GroundHeight);
                    }
                }
            }
        }

        private void DrawOverlay(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 1. Canlı Skor Göstergesi (Ortalanmış büyük font)
            if (State == GameState.Running || State == GameState.Ready)
            {
                string scoreText = Score.CurrentScore.ToString();
                using (var font = new Font("Impact", 36, FontStyle.Regular))
                using (var brush = new SolidBrush(Color.White))
                using (var outlinePen = new Pen(Color.Black, 4f))
                {
                    var size = g.MeasureString(scoreText, font);
                    float x = (ScreenWidth - size.Width) / 2f;
                    float y = 30f;

                    using (var path = new GraphicsPath())
                    {
                        path.AddString(scoreText, font.FontFamily, (int)font.Style, 48f, new PointF(x, y), StringFormat.GenericDefault);
                        g.DrawPath(outlinePen, path);
                        g.FillPath(brush, path);
                    }
                }
            }

            // 2. Başlangıç / Hazır Ekranı
            if (State == GameState.Ready)
            {
                using (var font = new Font("Segoe UI", 13, FontStyle.Bold))
                using (var titleFont = new Font("Segoe UI Black", 20, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.FromArgb(240, 255, 255, 255)))
                using (var bgBrush = new SolidBrush(Color.FromArgb(140, 0, 0, 0)))
                {
                    float boxWidth = 320;
                    float boxHeight = 130;
                    float boxX = (ScreenWidth - boxWidth) / 2;
                    float boxY = (GroundY - boxHeight) / 2 - 20;

                    g.FillRectangle(bgBrush, boxX, boxY, boxWidth, boxHeight);

                    g.DrawString("FLAPPY BIRD", titleFont, Brushes.Gold, boxX + 65, boxY + 15);
                    g.DrawString("Zıplamak ve Başlamak İçin", font, Brushes.White, boxX + 45, boxY + 55);
                    g.DrawString("[BOŞLUK] veya [YUKARI] Basın", font, Brushes.Yellow, boxX + 35, boxY + 85);
                }
            }

            // 3. Game Over Ekranı
            if (State == GameState.GameOver)
            {
                float panelW = 340;
                float panelH = 220;
                float panelX = (ScreenWidth - panelW) / 2;
                float panelY = (GroundY - panelH) / 2;

                using (var cardBrush = new SolidBrush(Color.FromArgb(245, 222, 179)))
                using (var borderPen = new Pen(Color.FromArgb(139, 69, 19), 3f))
                using (var headerBrush = new SolidBrush(Color.FromArgb(217, 83, 79)))
                using (var textBrush = new SolidBrush(Color.FromArgb(50, 50, 50)))
                using (var h1Font = new Font("Impact", 28, FontStyle.Regular))
                using (var textFont = new Font("Segoe UI", 12, FontStyle.Bold))
                using (var scoreFont = new Font("Impact", 22, FontStyle.Regular))
                {
                    // Kart paneli
                    g.FillRectangle(cardBrush, panelX, panelY, panelW, panelH);
                    g.DrawRectangle(borderPen, panelX, panelY, panelW, panelH);

                    // Başlık
                    g.DrawString("OYUN BİTTİ", h1Font, headerBrush, panelX + 75, panelY + 15);

                    // Skor Tablosu
                    g.DrawString($"Mevcut Skor:  {Score.CurrentScore}", scoreFont, textBrush, panelX + 70, panelY + 75);
                    g.DrawString($"En Yüksek:    {Score.HighScore}", scoreFont, Brushes.DarkOrange, panelX + 70, panelY + 115);

                    // Yeniden başlat ipucu
                    g.DrawString("Yeniden başlamak için [R] veya [BOŞLUK] tuşuna basın", new Font("Segoe UI", 9.5f, FontStyle.Regular), Brushes.Black, panelX + 15, panelY + 175);
                }
            }

            // 4. Duraklatıldı (Paused) Ekranı
            if (State == GameState.Paused)
            {
                using (var font = new Font("Impact", 32, FontStyle.Regular))
                using (var brush = new SolidBrush(Color.White))
                {
                    string paused = "DURAKLATILDI [P]";
                    var sz = g.MeasureString(paused, font);
                    g.DrawString(paused, font, brush, (ScreenWidth - sz.Width) / 2, GroundY / 2 - 30);
                }
            }

            // Sol üst bilgi köşesi
            using (var infoFont = new Font("Segoe UI", 9, FontStyle.Bold))
            {
                g.DrawString($"En Yüksek: {Score.HighScore} | Seviye: {Score.Level}", infoFont, Brushes.White, 10, 10);
            }
        }
    }
}
