using Microsoft.EntityFrameworkCore;
using PSW_individual.Model;
using PSW_individual.Model.Enums;

namespace PSW_individual.Repository
{
    public class TourRepository : BaseRepository<Tour>
    {
        public TourRepository(ApplicationContext context) : base(context)
        {
        }

        public Tour GeByAuthorsId(long authorId)
        {
            //  return ApplicationContext.Users.Include(x => x.Interests).ThenInclude(i => i.Category).FirstOrDefault(x => x.Username == username && !x.Deleted);
            return ApplicationContext.Tours.FirstOrDefault(x => x.AuthorId == authorId && !x.Deleted);
        }

        public Tour GetByStatus(TourStatus status)
        {
            return ApplicationContext.Tours.FirstOrDefault(x => x.Status == status && !x.Deleted);
        }

    }
}
