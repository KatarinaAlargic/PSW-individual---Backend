using PSW_individual.Model;

namespace PSW_individual.Service.Interface
{
    public interface IPurchaseService
    {
        void AddRange(User tourist, List<long> tourIds, bool useBonusPoints);
        void NotifyBuyersAboutTourCancellation(Tour tour);
    }
}
