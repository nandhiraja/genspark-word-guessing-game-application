using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace WordGuessingApplication.Services
{
    internal class GuessValidator
    {
        public bool IsValid(string userInput)
        {   

            if(userInput.Length != 5 &&  !Regex.IsMatch(userInput, @"^[a-zA-Z]+$")) // less than 5 letter and with special charactor 
            {
                return false;
            }
            return true;
        }
    }
}