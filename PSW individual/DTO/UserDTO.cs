using PSW_individual.Model;

namespace PSW_individual.DTO
{
    public class UserDTO
    {
        public long Id { get; set; }
        public string Username { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public double Points { get; set; }
        public bool IsBlocked { get; set; }
        public List<TourCategory>? Interests { get; set; }

        public UserDTO() { }

        public UserDTO(long id, string username, string name, string surname, string email, string role, double points, List<TourCategory>? interests, bool isBlocked)
        {
            Id = id;
            Username = username;
            Name = name;
            Surname = surname;
            Email = email;
            Role = role;
            Points = points;
            Interests = interests;
            IsBlocked = isBlocked;
        }

        public static UserDTO ConvertToDTO(User user)
        {
            return new UserDTO
            {
                Id = user.Id,
                Username = user.Username,
                Name = user.Name,
                Surname = user.Surname,
                Email = user.Email,
                Role = user.Role.ToString(),
                Points = user.Points,
                Interests = user.Interests != null ? user.Interests.ToList() : new List<TourCategory>(),
                IsBlocked = user.IsBlocked,
            };
        }
    }
}
