using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace WordGuessingApplication.Utils
{
    internal class FeedbackGenerator
    {
        public string GenerateFeedback(string systemWord, string playerWord )
        {
            StringBuilder feedback  = new StringBuilder("_____");    // 5-DASH denote 5 charactor word
            StringBuilder systemChoice  = new StringBuilder(systemWord);
            StringBuilder playerGuessed  = new StringBuilder(playerWord);
            
            _CheckCorrectPosition(feedback,systemChoice, playerGuessed);
            _CheckMismatchPosition(feedback,systemChoice,playerGuessed);
            _CheckWrongPosition(feedback,systemChoice,playerGuessed);

            return feedback.ToString();

        }
        /// <summary>
        /// This function helps to find the correct letter at correct position With "G" denote
        /// </summary>
        /// <param name="feedback"></param>
        /// <param name="systemWord"></param>
        /// <param name="playerWord"></param>

        public void _CheckCorrectPosition(StringBuilder feedback,StringBuilder systemWord, StringBuilder playerWord)

        {   
            int limit =5;   // Ensure have  word has max 5 characters
            for (int i =0; i<limit ;i++)
            {
                if(systemWord[i] == playerWord[i] && systemWord[i]!= '-')
                {
                    systemWord[i]='-';
                    playerWord[i]='-';
                    feedback[i]='G';
                }
            }   
        }

    /// <summary>
    /// Thsis function help to find the correct letter but in wrong position "Y" Denote
    /// </summary>
    /// <param name="feedback"></param>
    /// <param name="systemWord"></param>
    /// <param name="playerWord"></param>
    
    public void _CheckMismatchPosition(StringBuilder feedback,StringBuilder systemWord, StringBuilder playerWord)

        {   
            int limit =5;
            string  playerGuessed = playerWord.ToString();
            for (int sysIndex =0; sysIndex<limit ;sysIndex++)

            {
                if (playerGuessed.Contains(systemWord[sysIndex]))
                {
                    
                for (int playerIndex=0; playerIndex<limit; playerIndex++)
                
                if(systemWord[sysIndex] == playerWord[playerIndex] && systemWord[sysIndex]!= '-')
                {
                    systemWord[sysIndex]='-';
                    playerWord[playerIndex]='-';
                    feedback[playerIndex]='Y';
                }
                }
            }   
        }

    /// <summary>
    /// This function is used to identify the wrong character that are not prestent in system word  "X" - Denote
    /// </summary>
    /// <param name="feedback"></param>
    /// <param name="systemWord"></param>
    /// <param name="playerWord"></param>
    public void _CheckWrongPosition(StringBuilder feedback,StringBuilder systemWord, StringBuilder playerWord)

        {     
            int limit =5;
            string systemChoice = systemWord.ToString();
            for (int i =0; i<limit ;i++)
            {
                if( playerWord[i]!= '-'  && !systemChoice.Contains(playerWord[i]))
                {
                    feedback[i]='X';
                }
            }   
        }

    }

    
}