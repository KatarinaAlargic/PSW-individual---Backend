using PSW_individual.DTO;
using PSW_individual.Model;
using PSW_individual.Repository;
using PSW_individual.Service.Interface;

namespace PSW_individual.Service
{
    public class GradeService : IGradeService
    {
        public readonly GradeRepository _gradeRepository;
        public readonly IPurchaseService _purchaseService;
        public readonly ITourService _tourService;

        public GradeService(GradeRepository gradeRepository, IPurchaseService purchaseService, ITourService tourService)
        {
            _gradeRepository = gradeRepository;
            _purchaseService = purchaseService;
            _tourService = tourService;
        }

        public Grade Add(GradeDTO gradeDTO, User loggedUser)
        {
            canAddGrade(gradeDTO, loggedUser);
            Grade grade = new Grade(gradeDTO.Value, gradeDTO.Comment, gradeDTO.TourId, loggedUser.Id);
            return _gradeRepository.Add(grade);
        }

        private void canAddGrade(GradeDTO gradeDTO, User loggedUser)
        {
            if (!_purchaseService.HasTouristPurchasedTour(loggedUser.Id, gradeDTO.TourId))
            {
                throw new Exception("You can only add a grade for purchased tours.");
            }
            if (!_tourService.DidHappenInLastMonth(gradeDTO.TourId))
            {
                throw new Exception("You can only add a grade within one month after the tour date.");
            }
        }

        public List<Grade> GetByTourId(long tourId)
        {
            return _gradeRepository.GetByTourId(tourId);
        }
    }
}
