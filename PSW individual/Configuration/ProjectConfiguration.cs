namespace PSW_individual.Configuration
{
    public class ProjectConfiguration
    {
        public string FrontendURL { get; set; }
        public string ClientID { get; set; }
        public string ClientSecret { get; set; }
        public DatabaseConfiguration DatabaseConfiguration { get; set; } = new DatabaseConfiguration();
        public Jwt Jwt { get; set; } = new Jwt();

    }
    public class DatabaseConfiguration
    {
        public string ConnectionString { get; set; }
    }

    public class Jwt
    {
        public string Key { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public string Subject { get; set; }
    }
}
