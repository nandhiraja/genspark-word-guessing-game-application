using System;

namespace WordGuessingApplication.Exceptions
{
    // Custom exception for invalid user guesses
    internal class InvalidGuessException : Exception
    {
        public InvalidGuessException(string message) : base(message)
        {
        }
    }
}
