using System.ComponentModel;
using System.Diagnostics.Contracts;
using WordGuessingApplication.Repositories;
using WordGuessingApplication.Services;
namespace WordGuessingApplication
{
    internal class Program
    { 

        public Program()
        {
            
        }
        void Run()
        {
            Game game = new Game();
            int _totalScore = 0;
            int _totalMatch =0;
            int win =0;
            int loss=0;
            Console.WriteLine("\n==================== Guess the Word Game ===========================");
            string userPrefMode = "Play";
                while (true)

                {  
                    Console.WriteLine($"\nLet's : \n1.{userPrefMode}\n2.Exit");
                    string userPref = Console.ReadLine()??"";
                    if(userPref=="1")
                   {
                        int maxAttempts = 6;
                        Console.WriteLine("Select Difficulty :\n1.Easy [ 6 Attempts ]\n2.Normal [ 4 Attempts ] \n3.Hard [ 3 Attempts ]");
                        string diffOpt = Console.ReadLine() ?? "";
                        if (diffOpt == "2") maxAttempts = 4;
                        else if (diffOpt == "3") maxAttempts = 3;

                        _totalMatch++;
                         int score = game.StartGame(maxAttempts);
                        if (score != 0)
                        {
                            win+=1;
                        }
                        else
                        {
                            loss +=1;
                        }
                        _totalScore+=score;
                   }
                    else if (userPref == "2")
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Enter valid option..");
                    }
                    userPrefMode ="Replay";

                }
             
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("------------------ Match Over Summary--------------------\n");
            Console.WriteLine("Your Report: ");
            Console.WriteLine($"Toal Matchs : {_totalMatch}");
            Console.WriteLine($"Win         : {win}");
            Console.WriteLine($"Loss        : {loss}");
            Console.WriteLine($"Total score : {_totalScore} ");
            Console.WriteLine("\n------------------ ----------------- -------------------\n");
            Console.ResetColor();


            
        }


        static void Main(string[] args)
        {
            new Program().Run();
        }
    }
}