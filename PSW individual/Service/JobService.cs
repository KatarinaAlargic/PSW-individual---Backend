using PSW_individual.Model;
using PSW_individual.Repository;
using PSW_individual.Service.Interface;

namespace PSW_individual.Service
{
    public class JobService : IJobService
    {
        public readonly TourRepository _tourRepository;
        public readonly UserRepository _userRepository;
        public readonly EmailService _emailService;

        public JobService(TourRepository tourRepository, UserRepository userRepository, EmailService emailService)
        {
            _tourRepository = tourRepository;
            _userRepository = userRepository;
            _emailService = emailService;
        }

        public void RemindTouristsAboutTour(long tourId)
        {
            var tour = _tourRepository.Get(tourId);
            var touristsOnTour = _userRepository.GetTouristsByTourId(tourId);

            _emailService.SendReminderOnTour(tour, touristsOnTour);
        }

        public void SendMonthlyReports()
        {
            var authors = _userRepository.GetTourAuthors();
            foreach (var author in authors)
            {
                _emailService.SendMonthlyReport(author);
            }
        }
    }
}
