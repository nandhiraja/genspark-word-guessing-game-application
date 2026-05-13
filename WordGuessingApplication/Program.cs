
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using Npgsql.Replication.PgOutput.Messages;
using WordGuessingApplication.Models;
using WordGuessingApplication.Repositories;
using WordGuessingApplication.Services;
namespace WordGuessingApplication
{
    internal class Program
    { 
        UserService _userService;
        GameService _gameService;

        public Program()
        {
            _userService= new UserService();
            _gameService =new GameService();
        }

        void Run()
        {
            Console.WriteLine("\n====================== Welcome to Word Guessing Game ==========================\n");
            User? currentUser =null;

            while(true){
                Console.WriteLine("Select option:\n    1.Login\n    2.Register New User\n    3.Exit");
                string userPref = Console.ReadLine()??""; 
                if (userPref =="1")
                    {
                        Console.WriteLine("\n================================== Login =========================================\n");
                        try{
                            currentUser = _HandleUserLogin();
                            if (currentUser == null)
                            {
                                Console.WriteLine("Unable to login try again \n");
                                continue;    //if not login continue try again
                            }
                        

                            Console.WriteLine($"\n============================= Login as : {currentUser.Name} ==================================\n");
                     
                            while(true)
                            {
                                Console.WriteLine("Select option:\n    1.Start New Game \n    2.View History\n    3.Exit");
                                string gameOption = Console.ReadLine()??""; 

                                // if user pref start new game  == 1
                                if(gameOption=="1")
                                {
                                    Console.WriteLine($"\n================================== Game starts =========================================\n");
                                    _gameService.Start(currentUser);
                                    int chance = 1;

                                    while(chance<=6)
                                    {
                                       Console.WriteLine($"Guess the word 5 Letters  || Chance: {chance}");
                                       string userGuess = Console.ReadLine()??"";

                                       try{
                                         if (_gameService.CheckUserGuess(userGuess))
                                             {
                                                string message =  _gameService.GetGameStatus();
                                                Console.ForegroundColor =ConsoleColor.Yellow;
                                                Console.WriteLine($"\n|------ -------------- {message} --- ------------|\n");
                                                Console.ResetColor();
                                                break;
                                             }
                                         else
                                            {
                                                string feedback = _gameService.FeedBack();
                                                _HandlePrintFeedBack(feedback,userGuess);
                                            }
                                            chance++;
                                       }
                                       // handle the Guess word exception
                                       catch(Exception e) 
                                         {
                                         Console.WriteLine($"{e.Message}\n");
                                         continue;
                                         }
                                    }
                                }
                                else if (gameOption == "2")
                                   _HandlePastGameHistory(currentUser);

                                else if (gameOption == "3")
                                    break;

                                else
                                    Console.WriteLine("Enter valid option...\n");

                           }
                        }
                        catch(Exception e) {  Console.WriteLine($"{e.Message}\n"); }
                    }

                else if(userPref=="2" )
                {
                    try { 
                        Console.WriteLine("\n================================== Register =========================================\n");
                        _HandleUserRegistration();  
                        }
                    catch(Exception e) {  Console.WriteLine(e.Message); }
                }
                
                else if(userPref == "3")
                    break;
                else
                    Console.WriteLine("Enter the valid option\n");
            
             
            }
        }

        // Support functions

        /// <summary>
        /// Handle the Initial new user registration
        /// </summary>
        /// <exception cref="Exception"></exception>
        private void _HandleUserRegistration()
        {   
            Console.Write("Please Enter full Name : ");
            string userName = Console.ReadLine()??"";
            Console.WriteLine();

            Console.Write("Please Enter Email : ");
            string userEmail = Console.ReadLine()??"";
            Console.WriteLine();

            Console.Write("Please Enter password : ");
            string password = Console.ReadLine()??"";
            Console.WriteLine();


            if (password == "")
            {
                throw new Exception("Password cannot be empty");
            }
             try
            {
                if (_userService.AddUser(userName, userEmail, password))
                {
                    Console.WriteLine("User registed Successfully\n");
                }
                else 
                {
                    Console.WriteLine("unable to register user \n");
                }

            }
             catch(Exception) {throw;}

        }

        /// <summary>
        /// Handle user Login 
        /// </summary>
        /// <returns>User</returns>
        /// <exception cref="Exception"></exception>
        private User _HandleUserLogin()
        {      
              
              Console.Write("Please Enter Email : ");
              string userEmail = Console.ReadLine()??"";
              Console.WriteLine();
              Console.Write("Please Enter password : ");
              string password = Console.ReadLine()??"";
              Console.WriteLine();


            if (password == "")
            {
                throw new Exception("Password cannot be empty\n");
            }
            try{
            return _userService.LoginUser(userEmail,password);
            }
            catch
            {
                throw;
            }

        } 
        /// <summary>
        /// Handle feedback [hint] print in console
        /// </summary>
        /// <param name="feedback"></param>
        /// <param name="playerGuess"></param>
        private void _HandlePrintFeedBack(string feedback, string playerGuess )
        {
                Console.ForegroundColor = ConsoleColor.Blue;

                Console.WriteLine("----------------------------------------- Feedback --------------------------------------------------\n");
                Console.WriteLine("[G,Y,X] Denotes letter position : G- correctly placed  | Y- wrongly placed | X- letter not present\n");
                Console.ResetColor();

                Console.WriteLine($"Yours Word   : {playerGuess.ToUpper()}");
                Console.Write("Feedback     : ");
                
                // Color output for Feedback
                for(int i = 0; i < feedback.Length; i++)
                {
                    char c = feedback[i];
                    if (c == 'G') Console.ForegroundColor = ConsoleColor.Green;
                    else if (c == 'Y') Console.ForegroundColor = ConsoleColor.Yellow;
                    else if (c == 'X') Console.ForegroundColor = ConsoleColor.White;
                    
                    Console.Write(c);
                    Console.ResetColor();
                }
                Console.WriteLine();
                Console.WriteLine("\n----------------------------------------------------------------------------------------------------");
            
        }

        /// <summary>
        /// It will handle the all past games session played by user
        /// </summary>
        /// <param name="user"></param>
        private void _HandlePastGameHistory(User user)
        {
            List<GameSession> games = _gameService.GetUserPastGame(user);
            int gamesCount = games.Count ;
            if(games.Count == 0)
            {
                Console.Write("\n=================================== No Game playes yet ========================================\n");
            }
            else
            {   
                int maxGamesCanDisplay = gamesCount;
                if (gamesCount > 5)   // if there are more games then show only last 5 games
                {
                    maxGamesCanDisplay=5;
                }
                Console.Write("\n=================================== History ========================================\n");

                for (int itr = maxGamesCanDisplay; itr >0; itr--) // reverse 'itr' so get proper order to view games 
                {        
                        _PrintGame(games[gamesCount-itr]);
                }
               
                _HandleMatchSummary(games);

            }
        }

        /// <summary>
        /// Print a Game session in console
        /// </summary>
        /// <param name="game"></param>
        private void _PrintGame(GameSession game)
        {   
            if(game.Status == "Win")
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            Console.WriteLine($"\n------------------ Game played at : {game.TimeStamp} --------------------------\n");

            Console.WriteLine($"Session Id : {game.sessionId} ");
            Console.WriteLine($"Status     : {game.Status}");
            Console.WriteLine($"Score      : {game.UserScore}");
            Console.WriteLine("\n------------------------- ---------------------------------- ------------------------\n");
            Console.ResetColor();

        }
        /// <summary>
        /// It help's to summarize of all game played by a user
        /// </summary>
        /// <param name="games"></param>
          private void _HandleMatchSummary(List<GameSession> games)
        {

            int totalMatch  = games.Count;
            List<GameSession> winMatches = games.Where(g => g.Status == "Win").ToList();  // using delegate to get win matches
            List<GameSession> lossMatches = games.Where(g => g.Status == "Loss").ToList();
            int totalScore = games.Sum(g => g.UserScore);

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("------------------ Match Over Summary--------------------\n");
            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("Your Report: \n");
            Console.ForegroundColor = ConsoleColor.Magenta;

            Console.WriteLine($"Toal Matchs : {totalMatch}");
            Console.WriteLine($"Win         : {winMatches.Count}");
            Console.WriteLine($"Loss        : {lossMatches.Count}");
            Console.WriteLine($"Total score : {totalScore}");
            Console.WriteLine("\n------------------ ----------------- --------------------\n");
            Console.ResetColor();
        }

        static void Main(string[] args)
        {
            Program program = new Program();
            program.Run();
        }
    }
}
