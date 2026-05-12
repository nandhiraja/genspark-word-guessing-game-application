namespace WordGuessingApplication.Exceptions
{
    [System.Serializable]
    public class InvalidUserInputException : System.Exception
    {
        public InvalidUserInputException() { }
        public InvalidUserInputException(string message) : base(message) { }
       
    }
}