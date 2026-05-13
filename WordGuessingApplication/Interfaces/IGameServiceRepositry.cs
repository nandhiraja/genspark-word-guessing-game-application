using WordGuessingApplication.Models;

namespace WordGuessingApplication.Interfaces
{
    public interface IGameServiceRepository
    {
        public bool AddGameSession(GameSession session);
        public List<GameSession>? GetGameSession(int userId);
        public bool UpdateGameSession(GameSession session);
        public bool DeleteGameSession(GameSession session);

    }
}