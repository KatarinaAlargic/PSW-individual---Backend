using PSW_individual.Model;
using PSW_individual.Repository;

namespace PSW_individual.EventSourcing.Application.BuisnessUseCases
{
    public class ReturnProblem
    {
        private ProblemRepository _problemRepository;
        private TourRepository _tourRepository;
        public ReturnProblem(ProblemRepository problemRepository, TourRepository tourRepository)
        {
            _problemRepository = problemRepository;
            _tourRepository = tourRepository;
        }

        public void Execute(long id)
        {
            var problem = _problemRepository.Get(id);
            Tour tour = _tourRepository.Get(problem.TourId);
            problem.Return(tour.Author.Id);
            _problemRepository.Save(problem);

        }
    }
}
