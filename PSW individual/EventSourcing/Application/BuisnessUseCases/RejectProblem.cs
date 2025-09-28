using PSW_individual.Repository;

namespace PSW_individual.EventSourcing.Application.BuisnessUseCases
{
    public class RejectProblem
    {
        private ProblemRepository _problemRepository;

        public RejectProblem(ProblemRepository problemRepository)
        {
            _problemRepository = problemRepository;
        }

        public void Execute(long id)
        {
            var problem = _problemRepository.Get(id);
            problem.Reject();
            _problemRepository.Save(problem);

        }
    }
}
