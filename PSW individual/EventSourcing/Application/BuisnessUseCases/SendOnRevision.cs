using PSW_individual.Repository;

namespace PSW_individual.EventSourcing.Application.BuisnessUseCases
{
    public class SendOnRevision
    {

        private ProblemRepository _problemRepository;

        public SendOnRevision(ProblemRepository problemRepository)
        {
            _problemRepository = problemRepository;
        }

        public void Execute(long id)
        {
            var problem = _problemRepository.Get(id);
            problem.SendOnRevision();
            _problemRepository.Save(problem);

        }
    }
}
