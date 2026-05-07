using System.Text.RegularExpressions;
using WordGuessingApplication.Exceptions;

namespace WordGuessingApplication.Services
{
    // Validates user input to ensure it meets game requirements
    internal class GuessValidator
    {
        public void Validate(string userInput)
        {   
            if (string.IsNullOrWhiteSpace(userInput))
                throw new InvalidGuessException("Input cannot be empty");

            if (userInput.Length < 5)
                
                throw new InvalidGuessException("Input is less than 5 letters");

            if (userInput.Length > 5)
                
                throw new InvalidGuessException("Input is greater than 5 letters");

            if (!Regex.IsMatch(userInput, @"^[a-zA-Z]+$"))
            {
                
                if (Regex.IsMatch(userInput, @"\d"))
                    throw new InvalidGuessException("Input cannot contain numbers");
                else
                    throw new InvalidGuessException("Input cannot contain special characters");
            }
        }
    }
}