using PSW_individual.DTO;
using PSW_individual.Model;

namespace PSW_individual.Service.Interface
{
    public interface IPurchaseService
    {
        void AddRange(User tourist, List<long> tourIds, bool useBonusPoints);
        bool HasTouristPurchasedTour(long id, long tourId);
        void NotifyBuyersAboutTourCancellation(Tour tour);
    }
}
