using PSW_individual.DTO;
using PSW_individual.Model;

namespace PSW_individual.Service.Interface
{
    public interface IUserService
    {
        User Get(long id);
        IEnumerable<User> GetAll();
        User GetUserWithUsername(string username);
    //  public User Update(int id, UserDTO userDTO);
        IEnumerable<User> GetByIds(IEnumerable<long> ids);
        User Registrate(RegistrationDTO registrationDTO);
        void AddPointsToUsers(List<User> buyers, double price);
        void SubtractPoints(User tourist, double pointsUsed);
        void RewardAuthor();
        void UpdateInterests(User user, List<long> interestIds);
        IEnumerable<User> GetInterestedUsers(long tourCategoryId);
        IEnumerable<User> GetMaliciousAuthors();
        User BlockUser(long id);
        User UnblockUser(long id);

    }
}
