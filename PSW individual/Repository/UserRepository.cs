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
            return ApplicationContext.Users.Include(x => x.Interests).FirstOrDefault(x => x.Username == username && !x.Deleted);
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

        public List<User> GetAuthorsForRewarding()
        {
            DateTime firstOfThisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            DateTime firstOfLastMonth = firstOfThisMonth.AddMonths(-1);

            var authorSales = ApplicationContext.Purchases
                .Include(x => x.Tour)
                .Where(x => x.Tour.DateTime >= firstOfLastMonth && x.Tour.DateTime < firstOfThisMonth && !x.Deleted && !x.Tour.Deleted)
                .GroupBy(x => x.Tour.AuthorId)
                .Select(g => new
                {
                    AuthorId = g.Key,
                    SoldCount = g.Count()
                })
                .ToList();

            var maxSold = authorSales.Max(a => a.SoldCount);

            var topAuthorIds = authorSales
                .Where(a => a.SoldCount == maxSold)
                .Select(a => a.AuthorId)
                .ToList();

            var topAuthors = ApplicationContext.Users
                .AsEnumerable()
                .Where(a => topAuthorIds.Contains(a.Id))
                .ToList();

            return topAuthors;

        }

        public IEnumerable<User> GetInterestedUsers(long tourCategoryId)
        {
            return ApplicationContext.Users.Include(u => u.Interests).Where(u => u.Interests.Any(i => i.Id == tourCategoryId)).ToList();
        }

    }


}
