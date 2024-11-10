using Microsoft.EntityFrameworkCore;
using PSW_individual.Model;

namespace PSW_individual.Repository
{
    public class PurchaseRepository : BaseRepository<Purchase>
    {
        public PurchaseRepository(ApplicationContext context) : base(context)
        {
        }

        public List<User> GetTouristsByTourId(long tourId)
        {
            return ApplicationContext.Purchases.Include(x => x.Tourist).Where(x => x.TourId == tourId && !x.Deleted).Select(x => x.Tourist).ToList();
        }
    }
}
