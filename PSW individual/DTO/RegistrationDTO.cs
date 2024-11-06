using PSW_individual.Model;
using PSW_individual.Model.Enums;

namespace PSW_individual.DTO
{
    public class RegistrationDTO
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public IEnumerable<long> InterestsIds { get; set; }

        public RegistrationDTO() { }

        public RegistrationDTO(string username, string password, string name, string surname, string email, IEnumerable<long> interestsIds)
        {
            Username = username;
            Password = password;
            Name = name;
            Surname = surname;
            Email = email;
            InterestsIds = interestsIds;
        }
    }
}
