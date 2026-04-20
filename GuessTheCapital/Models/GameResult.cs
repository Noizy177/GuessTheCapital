using GuessTheCapital.Enums;

using GuessTheCapital.Enums;

namespace GuessTheCapital.Models
{
    public class GameResult
    {
        public RegionType Region { get; set; }
        public QuestionMode QuestionMode { get; set; }
        public GameType GameType { get; set; }

        public int CorrectAnswers { get; set; }
        public int WrongAnswers { get; set; }
        public int TotalClicks { get; set; }

        public double Accuracy { get; set; }

        public int RemainingLives { get; set; }
        public int TimeSpentSeconds { get; set; }

        public bool IsNewRecord { get; set; }
    }
}
