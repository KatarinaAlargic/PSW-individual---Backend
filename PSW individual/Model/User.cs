using Microsoft.AspNetCore.Identity;
using PSW_individual.Model.Enums;

namespace PSW_individual.Model
{
    public class User : Entity
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public UserRole Role { get; set; }
        public IEnumerable<TourCategory> Interests { get; set; }
        public double Points {  get; set; }
        public User() { }

        public User(string username, string password, string name, string surname, string email, UserRole role, IEnumerable<TourCategory> interests, double points)
        {
            Username = username;
            Password = password;
            Name = name;
            Surname = surname;
            Email = email;
            Role = role;
            Interests = interests;
            Points = points;
        }
    }
}
