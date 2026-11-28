using System;
using System.Windows.Forms;
using YMH219_FlappyBird.Engine;

namespace YMH219_FlappyBird
{
    public partial class Form1 : Form
    {
        private readonly GameEngine _engine;

        public Form1()
        {
            InitializeComponent();
            _engine = new GameEngine(ClientSize.Width, ClientSize.Height);
            _engine.GameOverEvent += OnGameOver;
            gameTimer.Start();
        }

        private void OnGameOver()
        {
            // İsteğe bağlı sistem sesi veya bildirim
            try
            {
                System.Media.SystemSounds.Exclamation.Play();
            }
            catch
            {
                // Ses aygıtı yoksa sessizce geç
            }
        }

        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            _engine.Update();
            Invalidate(); // Formu yeniden çiz
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            _engine.Draw(e.Graphics);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                _engine.HandleInput();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.R)
            {
                _engine.ResetGame();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.P)
            {
                _engine.TogglePause();
                e.Handled = true;
            }
        }
    }
}
