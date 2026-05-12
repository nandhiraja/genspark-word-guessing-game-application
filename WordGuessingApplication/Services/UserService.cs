using System.Text.RegularExpressions;
using WordGuessingApplication.Exceptions;
using WordGuessingApplication.Models;
using WordGuessingApplication.Repositories;

namespace WordGuessingApplication.Services
{
    public class UserService
    {   
        UserRepository _userRepository;
        public UserService()
        {
            _userRepository = new UserRepository();
        }

        public bool AddUser(string name, string email,string password)
        {
            if (!_validateEmail(email))
                throw new InvalidUserInputException("Mismatch Email format example : example@sample.com");

            User user = new User();
            user.Name = name;
            user.Email = email;
            user.Password =password;

            try
            {
                _userRepository.Add(user);
            }
            catch (Exception)
            {
                throw;
            }
            return true;
            
        }

        public User LoginUser(string email,string password)
        {
            if (!_validateEmail(email))
                throw new InvalidUserInputException("Mismatch Email format example : example@sample.com");

            try
            {
                User? user = _userRepository.GetUser(email);
                if (user == null)
                {
                    throw new Exception("User not found");
                }
                if(user.Password != password) // user password is match to orginal password
                {
                    throw new Exception("Wrong Password");
                }
                return user;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool DeleteUser(User user)
        {   
            try
            {
                if (_userRepository.DeleteUser(user))//check the user has deleted or not
                {
                     return true;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return false;

        }

        public bool UpdateUser(User user,string value, string field)
        {
            if (field == "name") // identify the field to change..
            {
                user.Name = value;
                return _userRepository.UpdateUser(user);
            }
            else if (field == "password")
            {
                user.Password = value;
                return _userRepository.UpdateUser(user);
            }
            else
            {
                throw new Exception($"{field} Field not found");
            }
        }

        private bool _validateEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email,pattern);
        }
    }
}