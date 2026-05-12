// using WordGuessingApplication.Repositories;
// using WordGuessingApplication.Exceptions;

// namespace WordGuessingApplication.Utils
// {
//     internal class Game
//     {     
//         static GuessValidator _guessValidator = new GuessValidator();
//         static WordProvider _wordProvider = new WordProvider();
//         static FeedbackGenerator _feedbackGenerator = new FeedbackGenerator();
//         UserWordRepository _userWordRepository = new UserWordRepository();

//         public int StartGame(int maxAttempts = 6)
//         {
//             List<string> _victoryMessage = new List<string> {"Genius!","Excellent!","Great job!","Good work!","Nice try!","That was close!"};
//             List<string> _currentGuesses = new List<string>();

//             Console.WriteLine("\n==================== Welcome to Word Guessing Game ========================\n");
//             Console.WriteLine($"\nLet's start game: \nI have chosen one 5 letter word. You have {maxAttempts} attempts");
//             string systemChoice = _wordProvider.GetNewWord();
            
//             for (int chance = 0; chance < maxAttempts; chance++)
//             {
//                 Console.Write($"\n Chance[{chance+1}] Guess Word : ");
//                 string userInput = Console.ReadLine() ?? "";
//                 string playerGuess = userInput.ToUpper();

//                 try
//                 {
//                     _guessValidator.Validate(playerGuess);

//                     if (_currentGuesses.Contains(playerGuess))      // Prevent duplicates in this words

//                     {
//                         throw new InvalidGuessException("You have already guessed this word!");
//                     }
//                 }
//                 catch (InvalidGuessException ex)
//                 {
//                     Console.ForegroundColor = ConsoleColor.Red;
//                     Console.WriteLine($"Error: {ex.Message} Please try again.");
//                     Console.ResetColor();
//                     chance--;     // Don't count invalid attempts
//                     continue;
//                 }

//                 _currentGuesses.Add(playerGuess);

//                 if(systemChoice == playerGuess)
//                 {   
//                     // Use the appropriate victory message 
//                     string victoryNote = chance < _victoryMessage.Count ? _victoryMessage[chance] : " You did it!";
//                     _userWordRepository.AddWord(playerGuess);

//                     Console.ForegroundColor = ConsoleColor.Green;
//                     Console.WriteLine($"\n_______________________________ Win : {victoryNote} ______________________________\n");
//                     Console.WriteLine($"My word          : {systemChoice}");
//                     Console.WriteLine($"Your Guess Word  : {playerGuess}");
//                     Console.WriteLine($"\n_______________________________ __________________ ______________________________\n");
//                     Console.ResetColor();

//                     return maxAttempts - chance;
//                 }
                
//                 string feedback = _feedbackGenerator.GenerateFeedback(systemChoice, playerGuess);
//                 Console.ForegroundColor = ConsoleColor.Blue;

//                 Console.WriteLine("----------------------------------------- Feedback --------------------------------------------------\n");
//                 Console.WriteLine("[G,Y,X] Denotes letter position : G- correctly placed  | Y- wrongly placed | X- letter not present\n");
//                 Console.ResetColor();

//                 Console.WriteLine($"Yours Word   : {playerGuess}");
//                 Console.Write("Feedback     : ");
                
//                 // Color output for Feedback
//                 for(int i = 0; i < feedback.Length; i++)
//                 {
//                     char c = feedback[i];
//                     if (c == 'G') Console.ForegroundColor = ConsoleColor.Green;
//                     else if (c == 'Y') Console.ForegroundColor = ConsoleColor.Yellow;
//                     else if (c == 'X') Console.ForegroundColor = ConsoleColor.White;
                    
//                     Console.Write(c);
//                     Console.ResetColor();
//                 }
//                 Console.WriteLine();
//                 Console.WriteLine("\n----------------------------------------------------------------------------------------------------");
//             }

//             Console.ForegroundColor = ConsoleColor.Red;
//             Console.WriteLine($"\nGame Over  You used all {maxAttempts} attempts. Correct word : {systemChoice}");
//             Console.ResetColor();
//             return 0;
//         }
//     }
// }