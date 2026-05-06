namespace WordGuessingApplication.Repositories
{
    internal class UserWordRepository
    {
        List<string> _userGuessedWords =  new List<string>();

        public void AddWord(string word)
        {
            if (!_userGuessedWords.Contains(word))
            {
                _userGuessedWords.Add(word);
            }
        }
        public bool IsWordPresent (string word)
        {
            if(_userGuessedWords.Contains(word))
            {
                return true;
            }
            return false;
        }
        public void DeletAllWords()
        {
            _userGuessedWords.Clear();
        }


    }
}