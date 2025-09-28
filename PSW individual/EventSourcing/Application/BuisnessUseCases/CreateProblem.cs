using PSW_individual.DTO;
using PSW_individual.EventSourcing.Model.Problem;
using PSW_individual.Model;
using PSW_individual.Repository;
using PSW_individual.Service;

namespace PSW_individual.EventSourcing.Application.BuisnessUseCases
{
    public class CreateProblem
    {
        private ProblemRepository _problemRepository;
        private PurchaseRepository _purchaseRepository;
        private TourRepository _tourRepository;
        private UserRepository _userRepository;
        private EmailService _emailService;

        public CreateProblem(ProblemRepository problemRepository, PurchaseRepository purchaseRepository, TourRepository tourRepository, UserRepository userRepository, EmailService emailService)
        {
            _problemRepository = problemRepository;
            _purchaseRepository = purchaseRepository;
            _tourRepository = tourRepository;
            _userRepository = userRepository;
            _emailService = emailService;
        }

        public void Execute(ProblemDTO problemDTO)
        {
            var isPurchasedByTourist = _purchaseRepository.IsTourPurchasedByTourist(problemDTO.TouristId, problemDTO.TourId);

            if (!isPurchasedByTourist)
            {
                throw new Exception("You can report problem only on tours you bought.");
            }

            var problem = new Problem(problemDTO.Name, problemDTO.Description, problemDTO.TouristId, problemDTO.TourId);

            _problemRepository.Add(problem);

            Tour tour = _tourRepository.Get(problemDTO.TourId);
            User author = _userRepository.Get(tour.AuthorId);
            _emailService.ProblemReportedNotification(author, tour);

        }
    }
}
