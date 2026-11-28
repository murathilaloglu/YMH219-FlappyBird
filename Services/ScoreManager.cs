using System;
using System.IO;

namespace YMH219_FlappyBird.Services
{
    /// <summary>
    /// Skor ve en yüksek skor (High Score) yönetimini sağlar.
    /// Skor bilgisini yerel metin dosyasında kalıcı olarak saklar.
    /// </summary>
    public class ScoreManager
    {
        public int CurrentScore { get; private set; }
        public int HighScore { get; private set; }
        public int Level => (CurrentScore / 5) + 1;

        private readonly string _scoreFilePath;

        public event Action<int>? OnScoreChanged;
        public event Action<int>? OnHighScoreUpdated;

        public ScoreManager(string? customPath = null)
        {
            _scoreFilePath = customPath ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "highscore.txt");
            CurrentScore = 0;
            LoadHighScore();
        }

        public void IncrementScore()
        {
            CurrentScore++;
            OnScoreChanged?.Invoke(CurrentScore);

            if (CurrentScore > HighScore)
            {
                HighScore = CurrentScore;
                SaveHighScore();
                OnHighScoreUpdated?.Invoke(HighScore);
            }
        }

        public void Reset()
        {
            CurrentScore = 0;
            OnScoreChanged?.Invoke(CurrentScore);
        }

        private void LoadHighScore()
        {
            try
            {
                if (File.Exists(_scoreFilePath))
                {
                    string content = File.ReadAllText(_scoreFilePath).Trim();
                    if (int.TryParse(content, out int savedScore))
                    {
                        HighScore = Math.Max(0, savedScore);
                        return;
                    }
                }
            }
            catch
            {
                // Dosya okuma hatası durumunda varsayılan 0 olarak kalsın
            }

            HighScore = 0;
        }

        private void SaveHighScore()
        {
            try
            {
                File.WriteAllText(_scoreFilePath, HighScore.ToString());
            }
            catch
            {
                // Dosya yazma hatasını sessizce ele alalım
            }
        }
    }
}
