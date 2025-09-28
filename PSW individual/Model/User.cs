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
        public bool IsBlocked { get; set; }
        public User() { }

        public User(string username, string password, string name, string surname, string email, UserRole role, IEnumerable<TourCategory> interests, double points, bool isBlocked)
        {
            Username = username;
            Password = password;
            Name = name;
            Surname = surname;
            Email = email;
            Role = role;
            Interests = interests;
            Points = points;
            IsBlocked = isBlocked;
        }

        public void AddPoints(double points)
        {
            if (points <= 0)
            {
                throw new Exception("Number of points must be a positive number.");
            }
            Points += points;
        }

        public void SubstractPoints(double points)
        {
            if(points > Points)
            {
                throw new Exception("Discount can't be higher than number of points.");
            }
            if (points <= 0)
            {
                throw new Exception("Discount must be a positive number.");
            }

            Points -= points;

        }

        public void Reward()
        {
            if(Role != UserRole.TourAuthor)
            {
                throw new Exception("Only tour authors can be rewarded");
            }
            AddPoints(1);
        }
    }
}
