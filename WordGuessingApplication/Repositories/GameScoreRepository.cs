using WordGuessingApplication.Models;
using Npgsql;
using WordGuessingApplication.Interfaces;
namespace WordGuessingApplication.Repositories
{
    public class GameScoreRepository:IGameServiceRepository
    {
        private string _ConnectionString;
        public GameScoreRepository()
        {
            _ConnectionString ="Host=localhost;Port=5432;Database=wordGameDb;Username=nandhiraja;Password=";
        }
        /// <summary>
        /// This function is used to add new games Session in DB
        /// </summary>
        /// <param name="session"></param>
        /// <returns>bool -   based on insertion status</returns>
          public bool AddGameSession(GameSession session)
        {
            string insertString = "INSERT INTO scores (player_id,status,score) VALUES (@playerId,@status,@userScore)";
            using var connection =  new NpgsqlConnection(_ConnectionString);
            using var command = new NpgsqlCommand(insertString,connection);

            try
            {
                connection.Open();
                command.Parameters.AddWithValue("@playerId",session.playerId);
                command.Parameters.AddWithValue("@status",session.Status);
                command.Parameters.AddWithValue("@userScore",session.UserScore);

                int rowsAffected =  command.ExecuteNonQuery();
                return rowsAffected > 0;

            }
            catch(Exception)
            {   
                Console.WriteLine("Unable to game unable to save");
                throw;
            }

        }

        /// <summary>
        /// This function is used to get all the game session of particular user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>list of game session played by user</returns>
        public List<GameSession>? GetGameSession(int userId)
        {
            string getString = "SELECT * FROM scores WHERE player_id = @user_id";
            using var connection =  new NpgsqlConnection(_ConnectionString);
            using var command  =new NpgsqlCommand(getString,connection);

            try
            {
                connection.Open();
                command.Parameters.AddWithValue("@user_id",userId);
                NpgsqlDataReader reader = command.ExecuteReader();
                if (!reader.HasRows)
                {
                    return null;
                }
                List<GameSession> userGames = new List<GameSession>();
                while (reader.Read())
                {
                    GameSession userGame = new GameSession();

                    userGame.sessionId =  reader.GetInt32(0);
                    userGame.playerId = reader.GetInt32(1);
                    userGame.Status = reader.GetString(2);
                    userGame.UserScore = reader.GetInt32(3);
                    userGame.TimeStamp = reader.GetDateTime(4);

                    userGames.Add(userGame);
                }
                return userGames;
            }
            catch (Exception)
            {
                Console.WriteLine("Unable to get the  User game");
                throw;
            }     
        }

        /// <summary>
        /// update the game session  [ score and status ] only
        /// </summary>
        /// <param name="session"></param>
        /// <returns>Bool -  based on updation</returns>
        public bool UpdateGameSession(GameSession session)
        {
            string updateString = "UPDATE INTO scores SET score = @score ,status=@status WHERE session_id = @id";
            using var connection =  new NpgsqlConnection(_ConnectionString);
            using var command = new NpgsqlCommand(updateString,connection);

            try
            {
                connection.Open();
                command.Parameters.AddWithValue("@id",session.sessionId);
                command.Parameters.AddWithValue("@score",session.UserScore);
                command.Parameters.AddWithValue("@status",session.Status);

                int rowsAffected =  command.ExecuteNonQuery();
                return rowsAffected > 0;

            }
            catch(Exception)
            {   
                Console.WriteLine("Unable to update a score");
                throw;
            }

        }
        /// <summary>
        /// Delete the particular game session
        /// </summary>
        /// <param name="session"></param>
        /// <returns>Bool - based on deletion status</returns>
        public bool DeleteGameSession(GameSession session)
        {
            string insertString = "DELETE FROM scores WHERE session_id =@id";
            using var connection =  new NpgsqlConnection(_ConnectionString);
            using var command = new NpgsqlCommand(insertString,connection);

            try
            {
                connection.Open();
                command.Parameters.AddWithValue("@id",session.sessionId);
                int rowsAffected =  command.ExecuteNonQuery();
                return rowsAffected > 0;

            }
            catch(Exception)
            {   
                Console.WriteLine("Unable to delete a user");
                throw;
            }

        }
    }
}

    
