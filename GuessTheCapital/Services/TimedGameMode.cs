using GuessTheCapital.Interfaces;

namespace GuessTheCapital.Services
{
    public class TimedGameMode : IGameMode
    {
        public void Initialize(GameSession session)
        {
            session.RemainingTimeSeconds = 60;
        }

        public void ApplyWrongAnswer(GameSession session)
        {
            session.RemainingTimeSeconds = session.RemainingTimeSeconds - 5;

            if (session.RemainingTimeSeconds < 0)
            {
                session.RemainingTimeSeconds = 0;
            }
        }

        public bool IsGameOver(GameSession session)
        {
            return session.RemainingTimeSeconds <= 0;
        }

        public string GetStatusText(GameSession session)
        {
            return "Время: " + session.RemainingTimeSeconds + " сек.";
        }
    }
}