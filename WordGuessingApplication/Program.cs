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
                       _totalMatch++;
                        int score = game.StartGame();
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
             

            Console.WriteLine("------------------ Match Over Summary--------------------\n");
            Console.WriteLine("Your Report: ");
            Console.WriteLine($"Toal Matchs : {_totalMatch}");
            Console.WriteLine($"Win         : {win}");
            Console.WriteLine($"Loss        : {loss}");
            Console.WriteLine($"Total score : {_totalScore} ");
            Console.WriteLine("\n------------------ ----------------- -------------------\n");


            
        }


        static void Main(string[] args)
        {
            new Program().Run();
        }
    }
}