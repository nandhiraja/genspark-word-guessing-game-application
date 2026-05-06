using WordGuessingApplication.Repositories;

namespace WordGuessingApplication.Services
{
    internal class Game
    {     
        static GuessValidator _guessValidator = new GuessValidator();
        static RandomWordRepository _randomWordRepository = new RandomWordRepository();
        static WordProvider _wordProvider = new WordProvider();
        static FeedbackGenerator _feedbackGenerator = new FeedbackGenerator();
        UserWordRepository _userWordRepository = new UserWordRepository();

        public int StartGame()
        {
            const int _MaxChance = 6;
            List<string> _victoryMessage = new List<string> {"Genius!","Excellent!","Great job!","Good work!","Nice try!","That was close!"};

            Console.WriteLine("\n==================== Welcom to Word Guessing Game ========================\n");
            Console.WriteLine("\nLet's start game: \nI have choose one 5 letter word..");
            string systemChoice = _wordProvider.GetNewWord();
            for (int chance =0; chance<_MaxChance; chance++)
            {
                Console.Write($"\n Chance[{chance+1}] Guess Word : ");
                string userInput = Console.ReadLine()??"";
                string playerGuess = userInput.ToUpper();

                if(playerGuess!="" && !_guessValidator.IsValid(playerGuess))
                {
                    Console.WriteLine("Enter a valid input of 5 character.. No Numbers and special character are accepted..");
                    chance--;
                    continue;
                }
                if(systemChoice == playerGuess)
                {   
                    string victoryNote = _victoryMessage[chance];
                    _userWordRepository.AddWord(playerGuess);

                    Console.WriteLine($"\n_______________________________ Win : {victoryNote} ______________________________\n");
                    Console.WriteLine($"My word          : {systemChoice}");
                    Console.WriteLine($"Your Guess Word  : {playerGuess}");
                    Console.WriteLine($"\n_______________________________ __________________ ______________________________\n");

                    return 6-chance;
                }
                
                string feedback = _feedbackGenerator.GenerateFeedback(systemChoice,playerGuess);
                Console.WriteLine("----------------------------------------- Feedback --------------------------------------------------\n");
                Console.WriteLine("[G,Y,X] Denotes letter position : G- correctly placed  | Y- wrongly placed | X- letter not present\n");

                Console.WriteLine($"Yours Word   : {playerGuess}");
                Console.WriteLine($"Feedback     : {feedback}");
                Console.WriteLine("\n----------------------------------------------------------------------------------------------------");

                
            }
            return 0;
        }
    }
}