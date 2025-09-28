using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto;
using PSW_individual.Model;
using PSW_individual.Model.Enums;
using System.Linq;
using System.Net.NetworkInformation;

namespace PSW_individual.Repository
{
    public class TourRepository : BaseRepository<Tour>
    {
        public TourRepository(ApplicationContext context) : base(context)
        {
        }
        public List<Tour> GetByAuthorIdAndStatus(long authorId, TourStatus status)
        {
            return ApplicationContext.Tours.Where(x => x.Status == status && x.AuthorId == authorId && !x.Deleted).ToList();
        }

        public Tour Get(long id)
        {
            return ApplicationContext.Tours.Include(x => x.Category).Include(x=> x.Author).Where(x => x.Id == id && !x.Deleted).SingleOrDefault();
        }

        public List<Tour> GetAllPublished()
        {
            return ApplicationContext.Tours.Where(x => x.Status == TourStatus.Published && !x.Deleted).ToList();
        }

        public List<Tour> GetByIds(List<long> ids)
        {
            var tours = ApplicationContext.Tours.Where(tour => ids.Contains(tour.Id)).ToList();

            // Group the tours based on the input IDs and recreate the list including duplicates
            return ids.SelectMany(id => tours.Where(tour => tour.Id == id)).ToList();
        }

        public List<Tour> GetByRewardedAuthor()
        {
            return ApplicationContext.Tours.Include(x => x.Author).Where(x => x.Status == TourStatus.Published && x.Author.Points >= 5).ToList();
        }

        public IEnumerable<long> GetMaliciousAuthorsIds()
        {
            return ApplicationContext.Tours
               .Where(x => x.Status == TourStatus.Canceled)
               .GroupBy(x => x.AuthorId)
               .Where(g => g.Count() >= 10) 
               .Select(g => g.Key)         
               .ToList();


        }
    }
}
