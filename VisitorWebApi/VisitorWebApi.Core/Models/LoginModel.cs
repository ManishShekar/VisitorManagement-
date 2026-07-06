namespace VisitorWebApi.Core.Models
{
    public class LoginModel
    {
        public string Username { get; set; }
        public string Password { get; set; }   // from DB
        public string Role { get; set; }
    }

    public class LoginDto
    {
        public string Username { get; set; }
        public string Password { get; set; }   //user ip
    }
}