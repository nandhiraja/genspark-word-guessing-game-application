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
                if (currentUser != null)
                {
                    Console.WriteLine($"\n================================== Login as : {currentUser.Name} =========================================\n");
                    while(true){
                             Console.WriteLine("Select option:\n    1.Start New Game \n    2.Exit");
                            string gameOption = Console.ReadLine()??"";  
                            if(gameOption=="1"){
                               
                                 Console.WriteLine($"\n================================== Game starts =========================================\n");
                                 _gameService.Start(currentUser);
                                
                                while(true){
                                    Console.WriteLine("Guess the word [5 LETTERS]");
                                    string userGuess = Console.ReadLine()??"";
                                    if (_gameService.CheckUserGuess(userGuess))
                                    {
                                       string message =  _gameService.GetGameStatus();
                                       Console.WriteLine($"|||---- {message} ---|||");
                                       break;
                                    }
                                    else
                                    {
                                        string feedback = _gameService.FeedBack();
                                        _HandlePrintFeedBack(feedback,userGuess);
                                    }
                                 }
                            }
                            else if (gameOption == "2")
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Enter valid option...");
                            }
                    }
                }

                else
                {
                    Console.WriteLine("\n================================== Home =========================================\n");
                    Console.WriteLine("Select option:\n    1.Register New User\n   2.Login\n    3.Exit");
                    string homeOption = Console.ReadLine()??"";
                   
                    if (homeOption == "1")
                    {
                        try { 
                              Console.WriteLine("\n================================== Register =========================================\n");
                            _HandleUserRegistration();  
                            }
                        catch(Exception e) {  Console.WriteLine(e.Message); }
                    }
                    else if (homeOption == "2")
                    {
                        try {
                            
                             Console.WriteLine("\n================================== Login =========================================\n");
                             currentUser =_HandleUserLogin();  
                             }
                        catch(Exception e) {  Console.WriteLine(e.Message); }
                    }
                    else if (homeOption == "3")
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Enter valid option please..");
                    }
                }
             
            }
        }
        private void _HandleUserRegistration()
        {   
               Console.WriteLine("Please Enter full Name : ");
              string userName = Console.ReadLine()??"";
             Console.WriteLine("Please Enter Email : ");
              string userEmail = Console.ReadLine()??"";
              Console.WriteLine("Please Enter password : ");
              string password = Console.ReadLine()??"";

            if (password == "")
            {
                throw new Exception("Password cannot be empty");
            }
             try
            {
                if (_userService.AddUser(userName, userEmail, password))
                {
                    Console.WriteLine("User registed Successfully");
                }
                else 
                {
                    Console.WriteLine("unable to register user ");
                }

            }
             catch(Exception) {throw;}

        }
        private User _HandleUserLogin()
        {      
              
              Console.WriteLine("Please Enter Email : ");
              string userEmail = Console.ReadLine()??"";
              Console.WriteLine("Please Enter password : ");
              string password = Console.ReadLine()??"";

            if (password == "")
            {
                throw new Exception("Password cannot be empty");
            }
            return _userService.LoginUser(userEmail,password);

        } 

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

        private void _HandleMatchSummary()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("------------------ Match Over Summary--------------------\n");
            Console.WriteLine("Your Report: ");
            Console.WriteLine($"Toal Matchs : ");
            Console.WriteLine($"Win         : ");
            Console.WriteLine($"Loss        : ");
            Console.WriteLine($"Total score :  ");
            Console.WriteLine("\n------------------ ----------------- -------------------\n");
            Console.ResetColor();
        }

        void addUser()
        {
            User user = new User();
            user.Email = "nandhiraja@gmail.com";
            user.Password = "1234567890";
            user.Name = "Nandhiraja";
            UserRepository userRepository = new UserRepository();
            try{
            bool status = userRepository.Add(user);
            Console.WriteLine("Register status : "+status);
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        User? getUser(string email)
        {
           try{
            UserRepository userRepository = new UserRepository();
            User? LoginUser = userRepository.GetUser(email);
            if(LoginUser ==null )return null;
            Console.WriteLine("Register status : "+LoginUser.ToString());
            return LoginUser;
           }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return null;

        }
        void update(User user)
        {   

            UserRepository userRepository = new UserRepository();

            bool status = userRepository.UpdateUser(user);
            Console.WriteLine("updated status : "+status);
            
        }        
       void delete(User user)
        {   

            UserRepository userRepository = new UserRepository();

            bool status = userRepository.DeleteUser(user);
            Console.WriteLine("updated status : "+status);
            
        }      
        void dummy()
        {
            addUser();
            User? user= getUser("nandhiraja@gmail.com");
            if(user == null ) return;
            Console.WriteLine("User has got : "+ user.ToString());
            // update(user);
            
        }


        static void Main(string[] args)
        {
            new Program().dummy();

        }
    }
}