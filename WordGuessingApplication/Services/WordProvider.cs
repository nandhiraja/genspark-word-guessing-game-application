using System.Data.SqlTypes;
using System.Reflection.Metadata.Ecma335;
using System.Transactions;
using WordGuessingApplication.Repositories;

namespace WordGuessingApplication.Services
{
    internal class WordProvider
    {       
        UserWordRepository _userWordRepository = new UserWordRepository(); 
        RandomWordRepository _randomWordRepository = new RandomWordRepository();
        public string GetNewWord()
        {   
            string newWord;
            int maxIteration = 1000;   // Pervent infinity loop
            int iteration =0;
            while(iteration< maxIteration)
            {
                newWord = _randomWordRepository.GetRandomWord();
                if (!_userWordRepository.IsWordPresent(newWord))  // ensure the random word is not user previously
                {
                    return newWord;
                }
                iteration++;
            }
            return "";
        }
        


    }
}