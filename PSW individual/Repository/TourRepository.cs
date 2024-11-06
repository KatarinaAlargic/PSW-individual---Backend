using Microsoft.EntityFrameworkCore;
using PSW_individual.Model;
using PSW_individual.Model.Enums;
using System.Linq;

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

    }
}
