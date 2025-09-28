using PSW_individual.EventSourcing.Model.Problem;
using PSW_individual.Model;
using PSW_individual.Repository;
using PSW_individual.Service;
using PSW_individual.Service.Interface;

namespace PSW_individual.EventSourcing.Application.BuisnessUseCases
{
    public class ProblemService
    {

        private ProblemRepository _problemRepository;
        private IUserService _userService;


        public ProblemService(ProblemRepository problemRepository, IUserService userService)
        {
            _problemRepository = problemRepository;
            _userService = userService;
        }

        public Problem GetById(long id)
        {
            return _problemRepository.Get(id);
        }

        public IEnumerable<Problem> GetAll()
        {
            return _problemRepository.GetAll();
        }


        public IEnumerable<Problem> GetAuthorsProblems(long authorId)
        {
            return _problemRepository.GetAuthorsProblems(authorId);
        }

        public IEnumerable<Problem> GetTouristsProblems(long authorId)
        {
            return _problemRepository.GetTouristsProblems(authorId);
        }

        public IEnumerable<User> GetMaliciousUsers()
        {
            var ids = _problemRepository.GetAllMaliciousUserIds();
            return _userService.GetByIds(ids);

        }


    }
}
