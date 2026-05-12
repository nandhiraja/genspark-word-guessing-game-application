namespace WordGuessingApplication.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name {get;set;} = string.Empty;
        public string Email {get;set;} = string.Empty;
        public string Password{get;set;} = string.Empty;


    public User()
        {
            
        }
        public override string ToString()
        {
            return $"Id: { Id} \nName : {Name}\nEmail : {Email}\nPassword : {Password}";
        }
    }

}