namespace PSW_individual.DTO
{
    public class LoginDTO
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string ClientID { get; set; }
        public string ClientSecret { get; set; }

        public LoginDTO()
        {
        }

        public LoginDTO(string username, string password, string clientID, string clientSecret)
        {
            Username = username;
            Password = password;
            ClientID = clientID;
            ClientSecret = clientSecret;
        }
    }
}
