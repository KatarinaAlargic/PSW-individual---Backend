using PSW_individual.DTO;
using PSW_individual.Model;
using PSW_individual.Model.Enums;
using PSW_individual.Repository;
using PSW_individual.Service.Interface;

namespace PSW_individual.Service
{
    public class UserService : IUserService
    {
        private readonly UserRepository _userRepository;
        public readonly TourCategoryRepository _tourCategoryRepository;

        public UserService(UserRepository userRepository, TourCategoryRepository tourCategoryRepository)
        {
            _userRepository = userRepository;
            _tourCategoryRepository = tourCategoryRepository;
        }


        public User Registrate(RegistrationDTO registrationDTO) //TODO: check if username exists
        {

            User user = new User
            {
                Username = registrationDTO.Username,
                Name = registrationDTO.Name,
                Surname = registrationDTO.Surname,
                Email = registrationDTO.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(registrationDTO.Password),
                Role = UserRole.Tourist,
                Deleted = false,
      //          Blocked = false
        };

            //      var choosenCategories = _tourCategoryService.GetByIds(registrationDTO.InterestsIds);
            //        var interests = new List<Interest>();
            /*       foreach (var category in choosenCategories)
                   {
                       interests.Add(new Interest(category));
                   }
                   user.Interests = interests;
            */
            user.Interests = _tourCategoryRepository.GetByIds(registrationDTO.InterestsIds);

            return _userRepository.Add(user);
        }


        public User Get(long id)
        {
            User user = _userRepository.Get(id);
            return user;

        }
        public IEnumerable<User> GetAll()
        {
            IEnumerable<User> users = _userRepository.GetAll();
            return users;
        }


        public User GetUserWithUsername(string username)
        {
            User user = _userRepository.GetUserWithUsername(username);
            return user;

        }


        public IEnumerable<User> GetByIds(IEnumerable<long> ids)
        {
            return _userRepository.GetByIds(ids);
        }


    }


}
