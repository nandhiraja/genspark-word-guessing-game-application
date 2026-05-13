using WordGuessingApplication.Models;

namespace WordGuessingApplication.Interfaces
{
    public interface IUserRepository
    {
        public bool Add(User user);
        public User? GetUser(string email) ;
        public bool UpdateUser(User user);
        public bool DeleteUser(User user);


    }
}


        
        


