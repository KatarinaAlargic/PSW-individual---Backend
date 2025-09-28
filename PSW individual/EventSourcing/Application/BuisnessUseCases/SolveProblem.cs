using PSW_individual.Repository;

namespace PSW_individual.EventSourcing.Application.BuisnessUseCases
{
    public class SolveProblem
    {
        private ProblemRepository _problemRepository;

        public SolveProblem(ProblemRepository problemRepository)
        {
            _problemRepository = problemRepository;
        }

        public void Execute(long id)
        {
            var problem = _problemRepository.Get(id);
            problem.Solve();
            _problemRepository.Save(problem);

        }
    }
}
