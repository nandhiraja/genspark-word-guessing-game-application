using WordGuessingApplication.Repositories;
using WordGuessingApplication.Models;
using System.Data;
using WordGuessingApplication.Utils;
using System.Runtime.ExceptionServices;

namespace WordGuessingApplication.Services

{

    public class GameService
    {   
        private GameScoreRepository _gameScoreRepository;
        private RandomWordRepository _randomWordRepository;
        private FeedbackGenerator _feedbackGenerator;
        private GuessValidator _guessValidator;
        private List<string> _userGuessedWordsList;
        private List<Word> _preDefinedWords;
        private string _systemPickedWord ="";
        private Random _random;

        private User? _currentUser;
        private int _userGuessAttempt=6;  // 6 attempt give to user 
        private List<string> _sessionUserMessage;
        private string _userGuessedWord;
        public GameService()
        {
            _gameScoreRepository =  new GameScoreRepository();
            _randomWordRepository = new RandomWordRepository();   
            _feedbackGenerator = new FeedbackGenerator();
            _guessValidator = new GuessValidator();
            _userGuessedWordsList = new List<string>();
            _userGuessAttempt =0;
            _userGuessedWord="";
            _currentUser=null;
            _sessionUserMessage = new List<string> {"Genius!","Excellent!","Great job!","Good work!","Nice try!","That was close!"};
            _random = new Random();

            try{
                 _preDefinedWords = _randomWordRepository.GetWords();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Start(User user)
        {   _currentUser = user;
            _userGuessAttempt =6;
            _userGuessedWordsList = new List<string>();
            _userGuessedWord="";
            _systemPickedWord = _GetNewWord();
        }
        /// <summary>
        /// This function is used to Check user guess is correct or not
        /// </summary>
        /// <param name="word"></param>
        /// <returns>Bool</returns>

        public bool CheckUserGuess(string word)
        {
            try{
                _userGuessedWord = word.ToUpper();  // convert into one-type to avoid case-sensitive

                if (_guessValidator.Validate(word))
                {

                    if(_userGuessedWord == _systemPickedWord){ 
                        _EndCurrentSession();
                        _userGuessedWordsList.Add(_systemPickedWord);
                        return true;
                    }
                    else{
                        _userGuessAttempt--;

                        if (_userGuessAttempt == 0)
                        {
                            _EndCurrentSession();
                            return true;
                        }
                    
                    return false;
                    }
                }
                else
                    return false;       
            }
            catch (Exception)
            {
                throw;
            }
        }
        public string GetGameStatus()
        {
            if (_userGuessAttempt == 0)
            {
                return "YouLost: Game Better Luck Next Time";
            }
            else
            {
                return _sessionUserMessage[6-_userGuessAttempt];
            }
        }

        /// <summary>
        /// Generate the feedback based on user guess and system picked word
        /// </summary>
        /// <returns>string</returns>
        public string FeedBack()
        {
            return _feedbackGenerator.GenerateFeedback(_systemPickedWord,_userGuessedWord);
        }

        public List<GameSession> GetUserPastGame(User user)
        {
            List<GameSession>? userGames = _gameScoreRepository.GetGameSession(user.Id);
            if (userGames == null)
            {
                return new List<GameSession>();
            }
            return userGames;
        }
        private void _EndCurrentSession()
        {
            GameSession gameSession = new GameSession();
            // assume guess attept as score  in-case find at 1st guess then 6 score then each attept reduce one by one 5,4,3,2,1
            int score = _userGuessAttempt;
            if (_currentUser == null)
            {
                throw new Exception("User not found");
            }  
            gameSession.playerId = _currentUser.Id; 
            gameSession.Status = score==0?"Loss":"Win";
            gameSession.UserScore = score;

            bool status = _gameScoreRepository.AddGameSession(gameSession);
            if (status)
                 Console.WriteLine("Game Saved"); 
            else
                Console.WriteLine("Unalbe to SaveGame");
        }
       


        private string _GetNewWord()
        {   
            Word randomWord;
            int systemWordCount = _preDefinedWords.Count;    // get the lenght of lenght of pre-defined words
            
            for (int itr=0; itr<1000;itr++) // set limit of max 1000 random guess
            {
                int index =_random.Next(systemWordCount);
                randomWord = _preDefinedWords[index];   // get the random value
                
                if (!_userGuessedWordsList.Contains(randomWord.Content))  // ensure the random word is not user previously
                {
                    return randomWord.Content;
                }
            }
            throw new Exception("No new word found");
        }
    }
} 