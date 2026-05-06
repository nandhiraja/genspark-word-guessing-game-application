namespace WordGuessingApplication
{
    internal class RandomWordRepository
    {
        List<string> _randomWords = new List<string>{"APPLE","MANGO"};
        Random _random = new Random();
        public void AddWord(string word)
        {
            if(word.Length == 5)
            {
                _randomWords.Add(word);
            }
            else
            {
                Console.WriteLine("Sorry no of letters in word is not equal 5 , so can't add word");
            }
        }
        public void DeleteWord(string word)
        {
            if(_randomWords.Contains(word))
            {
                _randomWords.Remove(word); 
            }
        }

        public string GetRandomWord()
        {   
            int index = _random.Next(_randomWords.Count);
            return _randomWords[index];
        }
    }
}