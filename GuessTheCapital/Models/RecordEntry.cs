using GuessTheCapital.Enums;

namespace GuessTheCapital.Models
{
    public class RecordEntry
    {
        public RegionType Region { get; set; }
        public QuestionMode QuestionMode { get; set; }
        public GameType GameType { get; set; }

        public int BestCorrectAnswers { get; set; }
        public double BestAccuracy { get; set; }
        public int BestTimeSpentSeconds { get; set; }

        public string RecordDate { get; set; } = "";
    }
}