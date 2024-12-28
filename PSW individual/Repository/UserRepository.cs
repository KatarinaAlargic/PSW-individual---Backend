using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto;
using PSW_individual.Model;

namespace PSW_individual.Repository
{
    public class UserRepository : BaseRepository<User>
    {
        public UserRepository(ApplicationContext context) : base(context)
        {

        }

        public User GetUserWithUsername(string username)
        {
            //  return ApplicationContext.Users.Include(x => x.Interests).ThenInclude(i => i.Category).FirstOrDefault(x => x.Username == username && !x.Deleted);
            return ApplicationContext.Users.FirstOrDefault(x => x.Username == username && !x.Deleted);
        }

        public IEnumerable<User> GetByIds(IEnumerable<long> ids)
        {
            return ApplicationContext.Users.Where(u => ids.Contains(u.Id)).ToList();
        }
        public IEnumerable<User> GetTouristsByTourId(long tourId)
        {
            var userIds = ApplicationContext.Purchases.Where(p => p.TourId == tourId).Select(p => p.TouristId);
            return ApplicationContext.Users.Where(u => userIds.Contains(u.Id));
        }

        public IEnumerable<User> GetTourAuthors()
        {
            return ApplicationContext.Users.Where(u => u.Role == Model.Enums.UserRole.TourAuthor).ToList();
        }
    }

}
