using GuessTheCapital.Interfaces;

namespace GuessTheCapital.Services
{
    public class LivesGameMode : IGameMode
    {
        public void Initialize(GameSession session)
        {
            session.RemainingLives = 3;
        }

        public void ApplyWrongAnswer(GameSession session)
        {
            session.RemainingLives = session.RemainingLives - 1;
        }

        public bool IsGameOver(GameSession session)
        {
            return session.RemainingLives <= 0;
        }

        public string GetStatusText(GameSession session)
        {
            return "Жизни: " + session.RemainingLives;
        }
    }
}