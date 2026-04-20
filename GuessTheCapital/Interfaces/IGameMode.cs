using GuessTheCapital.Models;
using GuessTheCapital.Services;

namespace GuessTheCapital.Interfaces
{
    public interface IGameMode
    {
        void Initialize(GameSession session);
        void ApplyWrongAnswer(GameSession session);
        bool IsGameOver(GameSession session);
        string GetStatusText(GameSession session);
    }
}
