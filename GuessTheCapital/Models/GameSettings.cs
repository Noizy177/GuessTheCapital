using GuessTheCapital.Enums;

namespace GuessTheCapital.Models
{
    public class GameSettings
    {
        public RegionType Region { get; set; }
        public QuestionMode QuestionMode { get; set; }
        public GameType GameType { get; set; }

        public int QuestionCount { get; set; }
    }
}