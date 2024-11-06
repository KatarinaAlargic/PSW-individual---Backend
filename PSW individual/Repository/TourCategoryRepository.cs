using Microsoft.EntityFrameworkCore;
using PSW_individual.Model;

namespace PSW_individual.Repository
{
    public class TourCategoryRepository : BaseRepository<TourCategory>
    {
        public TourCategoryRepository(ApplicationContext context) : base(context)
        {
        }



        public List<TourCategory> GetByIds(IEnumerable<long> ids)
        {
            return ApplicationContext.TourCategories.Where(x => ids.Contains(x.Id)).ToList();

        }
    }
}
