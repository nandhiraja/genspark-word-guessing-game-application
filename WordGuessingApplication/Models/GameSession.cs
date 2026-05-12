namespace WordGuessingApplication.Models
{
    public class GameSession
    {
        public int sessionId { get; set; }
        public int playerId {get;set;}
        public string Status {get;set;} = string.Empty;
        public int UserScore {get; set;}
        public DateTime TimeStamp {get; set;}

        public GameSession()
        {
            
        }
    }
}