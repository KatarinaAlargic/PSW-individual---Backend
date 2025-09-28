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
        public readonly TourRepository _tourRepository;

        public UserService(UserRepository userRepository, TourCategoryRepository tourCategoryRepository, TourRepository tourRepository)
        {
            _userRepository = userRepository;
            _tourCategoryRepository = tourCategoryRepository;
            _tourRepository = tourRepository;
        }


        public User Registrate(RegistrationDTO registrationDTO)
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
                Points = 0,
                IsBlocked = false
            };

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

        public void AddPointsToUsers(List<User> users, double points)
        {
            foreach (User user in users)
            {
                user.AddPoints(points);
                _userRepository.Update(user);
            }
        }

        public void SubtractPoints(User user, double points)
        {
            user.SubstractPoints(points);
            _userRepository.Update(user);
        }

        public void RewardAuthor()
        {
            List<User> authorForRewarding = _userRepository.GetAuthorsForRewarding();
            foreach (var author in authorForRewarding)
            {
                author.Reward();
                _userRepository.Update(author);
            }
        }

        public void UpdateInterests(User user, List<long> interestIds)
        {
            var interests = _tourCategoryRepository.GetByIds(interestIds);
            user.Interests = interests;
            _userRepository.Update(user);
        }
        public IEnumerable<User> GetInterestedUsers(long tourCategoryId)
        {
            return _userRepository.GetInterestedUsers(tourCategoryId);
        }

        public IEnumerable<User> GetMaliciousAuthors()
        {
            var ids = _tourRepository.GetMaliciousAuthorsIds();
            return _userRepository.GetByIds(ids);
        }

        public User BlockUser(long id)
        {
            User user = _userRepository.Get(id);
            if (user == null)
            {
                return null;
            }

            user.IsBlocked = true;
            _userRepository.Update(user);
            return user;
        }

        public User UnblockUser(long id)
        {
            User user = _userRepository.Get(id);
            if (user == null)
            {
                return null;
            }

            user.IsBlocked = false;
            _userRepository.Update(user);
            return user;
        }

    }

}

