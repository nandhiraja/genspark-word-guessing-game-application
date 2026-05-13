using Npgsql;
using WordGuessingApplication.Exceptions;
using WordGuessingApplication.Models;

namespace WordGuessingApplication

{
    internal class RandomWordRepository
    {
        private string _ConnectionString;

        public RandomWordRepository()
        {
            _ConnectionString ="Host=localhost;Port=5432;Database=wordGameDb;Username=nandhiraja;Password=";

        }

        /// <summary>
        /// This function is used to add new Word to Database
        /// </summary>
        /// <param name="word"></param>
        public void AddWord(Word word)
        {
            
            string insertWordString = "INSERT INTO random_words VALUE (@word) ";
            using var connection  =  new NpgsqlConnection(_ConnectionString);
            NpgsqlCommand command  =  new NpgsqlCommand(insertWordString,connection);
            try
            {
                connection.Open();
                command.Parameters.AddWithValue("@word",word);
                int rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    Console.WriteLine("DB message : Word insert successfully");
                }
                
            }
            catch(Exception)
            {
                throw;
            }

        }

        /// <summary>
        /// This function is helps to retrive all the Words available in DB
        /// </summary>
        /// <returns>List of Word</returns>
        /// <exception cref="DataNotFoundException"></exception>
        public List<Word> GetWords()
        {   
            string getWordString = "SELECT * FROM  random_words ";
            using var connection  =  new NpgsqlConnection(_ConnectionString);
            NpgsqlCommand command  =  new NpgsqlCommand(getWordString,connection);
            try
            {
                connection.Open();
                NpgsqlDataReader reader = command.ExecuteReader();
                if (!reader.HasRows)
                {
                    throw new DataNotFoundException("No data get form database");
                }
                List<Word> wordList =new List<Word>();
                while (reader.Read())
                {
                    Word word =new Word();
                    word.Id = reader.GetInt32(0);
                    word.Content = reader.GetString(1);
                    wordList.Add(word);
                }
                return wordList;
                
            }
            catch(Exception)
            {
                throw;
            }

        }
        /// <summary>
        /// This function update the existing word in DB
        /// </summary>
        /// <param name="word"></param>
        /// <returns>True or False</returns>
        public bool UpdateWord(Word word)
        {
            string updateWordString = "UPDATE random_words SET word=@word WHERE id =@id ";
            using var connection  =  new NpgsqlConnection(_ConnectionString);
            NpgsqlCommand command  =  new NpgsqlCommand(updateWordString,connection);
            try
            {
                connection.Open();
                command.Parameters.AddWithValue("@id",word.Id);
                command.Parameters.AddWithValue("@word",word.Content);
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected>0;
                
            }
            catch(Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// This function help to delete a word in DB
        /// </summary>
        /// <param name="word"></param>
        /// <returns>True or False</returns>
        public bool DeleteWord(Word word)
        {
            string updateWordString = "DELETE random_words WHERE id =@id ";
            using var connection  =  new NpgsqlConnection(_ConnectionString);
            NpgsqlCommand command  =  new NpgsqlCommand(updateWordString,connection);
            try
            {
                connection.Open();
                command.Parameters.AddWithValue("@id",word.Id);
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected>0;
            }
            catch(Exception)
            {
                throw;
            }
        }

    }
}