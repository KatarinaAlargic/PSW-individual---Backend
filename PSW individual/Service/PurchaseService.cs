using PSW_individual.DTO;
using PSW_individual.Model;
using PSW_individual.Repository;
using PSW_individual.Service.Interface;

namespace PSW_individual.Service
{
    public class PurchaseService : IPurchaseService
    {
        public readonly PurchaseRepository _purchaseRepository;
        public readonly EmailService _emailService;
        public readonly IUserService _userService;
        public readonly TourRepository _tourRepository;


        public PurchaseService(PurchaseRepository purchaseRepository, EmailService emailService, IUserService userService, TourRepository tourRepository)
        {
            _purchaseRepository = purchaseRepository;
            _emailService = emailService;
            _userService = userService;
            _tourRepository = tourRepository;
        }

        public void AddRange(User tourist, List<long> tourIds, bool useBonusPoints)
        {
            List<Tour> boughtTours = _tourRepository.GetByIds(tourIds);

            List<Purchase> purchases = tourIds.Select(tourId => new Purchase(tourist.Id, tourId, DateTime.UtcNow)).ToList();
            _purchaseRepository.AddRange(purchases);



            double priceWithoutDiscount = calculatePrice(boughtTours);

            double pointsUsed = 0;

            if (useBonusPoints && tourist.Points > 0)
            {
                pointsUsed = Math.Min(tourist.Points, priceWithoutDiscount); // Use up to available points, but not more than the price
            }

            double finalPrice = priceWithoutDiscount - pointsUsed;

            if (pointsUsed > 0)
            {
                _userService.SubtractPoints(tourist, pointsUsed);
            }

            _emailService.SendPurchaseConfirmation(tourist, boughtTours, priceWithoutDiscount, pointsUsed);

        }

        private double calculatePrice(List<Tour> boughtTours)
        {
            return boughtTours.Sum(tour => tour.Price);
        }

        public void NotifyBuyersAboutTourCancellation(Tour tour)
        {
            List<User> buyers = _purchaseRepository.GetTouristsByTourId(tour.Id);
            _userService.AddPointsToUsers(buyers, tour.Price);
            _emailService.SendTourCancellationNotification(tour, buyers);
        }

        public bool HasTouristPurchasedTour(long touristId, long tourId)
        {
            Purchase p = _purchaseRepository.GetByTouristAndTour(touristId, tourId);
            return _purchaseRepository.GetByTouristAndTour(touristId, tourId) != null;
        }

    }  
}
