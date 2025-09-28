using Microsoft.EntityFrameworkCore;
using PSW_individual.DTO;
using PSW_individual.Model;
using System.Linq;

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

        public Purchase? GetByTouristAndTour(long touristId, long tourId)
        {
            return ApplicationContext.Purchases.Where(x => x.TouristId == touristId && x.TourId == tourId && !x.Deleted).FirstOrDefault();
        }

        public List<PurchaseReportDTO> GetAuthorPurchasesForLastMonth(long authorId)
        {
            DateTime firstOfThisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            DateTime firstOfLastMonth = firstOfThisMonth.AddMonths(-1);

            List<PurchaseReportDTO> purchases = ApplicationContext.Purchases.
                Include(x => x.Tour)
                .Where(x => x.Tour.DateTime >= firstOfLastMonth && x.Tour.DateTime < firstOfThisMonth && x.Tour.AuthorId == authorId && !x.Deleted && !x.Tour.Deleted)
                 .GroupBy(x => x.TourId).Select(g => new PurchaseReportDTO
                 {
                     TourId = g.Key,
                     TourName = g.First().Tour.Name,
                     Count = g.Count(),
                 })
                 .ToList();
            return purchases;
        }

        public bool IsTourPurchasedByTourist(long touristId, long tourId)
        {
            return ApplicationContext.Purchases.Where(x => x.TourId == tourId && x.TouristId == touristId && !x.Deleted).FirstOrDefault() != null;
        }
    }
}
