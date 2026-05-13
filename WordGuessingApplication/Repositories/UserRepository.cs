using WordGuessingApplication.Models;
using Npgsql;
using WordGuessingApplication.Interfaces;
namespace WordGuessingApplication.Repositories
{
    public class UserRepository:IUserRepository
    {
        private string _ConnectionString;
        public UserRepository()
        {
            _ConnectionString ="Host=localhost;Port=5432;Database=wordGameDb;Username=nandhiraja;Password=";
        }
        /// <summary>
        /// Add new user to DataBase
        /// </summary>
        /// <param name="user"></param>
        /// <returns>(True or False) based on insertion</returns>
        public bool Add(User user)
        {
            string insertString = "INSERT INTO users (name,email,password) VALUES (@name,@email,@password)";
            using var connection =  new NpgsqlConnection(_ConnectionString);
            using var command = new NpgsqlCommand(insertString,connection);

            try
            {
                connection.Open();
                command.Parameters.AddWithValue("@name",user.Name);
                command.Parameters.AddWithValue("@email",user.Email);
                command.Parameters.AddWithValue("@password",user.Password);

                int rowsAffected =  command.ExecuteNonQuery();
                return rowsAffected > 0;

            }
            catch(Exception)
            {   
                Console.WriteLine("Unable to register a user");
                throw;
            }

        }

        /// <summary>
        /// This function help to get the user from DB based on user email id
        /// </summary>
        /// <param name="email">registerd email id</param>
        /// <returns>Null or User</returns>
        public User? GetUser(string email) 
        {
            string getString = "SELECT * FROM users WHERE email = @email";
            using var connection =  new NpgsqlConnection(_ConnectionString);
            using var command  =new NpgsqlCommand(getString,connection);

            try
            {
                connection.Open();
                command.Parameters.AddWithValue("@email",email);
                NpgsqlDataReader reader = command.ExecuteReader();
                if (!reader.HasRows)
                {
                    return null;
                }
                User user = new User();
                while (reader.Read())
                {
                    user.Id =  reader.GetInt32(0);
                    user.Name = reader.GetString(1);
                    user.Email = reader.GetString(2);
                    user.Password = reader.GetString(3);
                }
                return user;
            }
            catch (Exception)
            {
                Console.WriteLine("Unable to get the user");
                throw;
            }     
        }

        /// <summary>
        /// This function used to update the existing user in DB
        /// </summary>
        /// <param name="user"></param>
        /// <returns>(true or false) based on update status</returns>
        public bool UpdateUser(User user)
        {
            string updateString = "UPDATE INTO users SET name = @name ,password=@password";
            using var connection =  new NpgsqlConnection(_ConnectionString);
            using var command = new NpgsqlCommand(updateString,connection);

            try
            {
                connection.Open();
                command.Parameters.AddWithValue("@name",user.Name);
                command.Parameters.AddWithValue("@password",user.Password);

                int rowsAffected =  command.ExecuteNonQuery();
                return rowsAffected > 0;

            }
            catch(Exception)
            {   
                Console.WriteLine("Unable to update a user");
                throw;
            }

        }
        /// <summary>
        /// This function help to delete the existing user in DB
        /// </summary>
        /// <param name="user"></param>
        /// <returns>(True or False) based on deletion status</returns>

        public bool DeleteUser(User user)
        {
            string insertString = "DELETE FROM users WHERE id =@id";
            using var connection =  new NpgsqlConnection(_ConnectionString);
            using var command = new NpgsqlCommand(insertString,connection);

            try
            {
                connection.Open();
                command.Parameters.AddWithValue("@id",user.Id);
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