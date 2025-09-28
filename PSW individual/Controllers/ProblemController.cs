using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PSW_individual.DTO;
using PSW_individual.EventSourcing.Application.BuisnessUseCases;
using PSW_individual.EventSourcing.Model.Problem;
using PSW_individual.Model;
using PSW_individual.Service.Interface;

namespace PSW_individual.Controllers
{

    public class ProblemController : BaseController<Problem>
    {
        private readonly CreateProblem _createProblem;
        private readonly SolveProblem _solveProblem;
        private readonly SendOnRevision _sendOnRevision;
        private readonly RejectProblem _rejectProblem;
        private readonly ReturnProblem _returnProblem;
        private readonly ProblemService _problemService;

        public ProblemController(IUserService userService, CreateProblem createProblem, SolveProblem solveProblem, SendOnRevision sendOnRevision, RejectProblem rejectProblem, ReturnProblem returnProblem, ProblemService problemService) : base(userService)
        {
            _createProblem = createProblem;
            _solveProblem = solveProblem;
            _sendOnRevision = sendOnRevision;
            _rejectProblem = rejectProblem;
            _returnProblem = returnProblem;
            _problemService = problemService;
        }


        [AllowAnonymous]
        [HttpGet("{id}")]
        public IActionResult Get([FromRoute] long id)
        {
            var problem = _problemService.GetById(id);
            return Ok(problem);
        }

        [AllowAnonymous]
        [HttpGet("")]
        public IActionResult GetAll()
        {
            var problem = _problemService.GetAll();
            return Ok(problem);
        }

        [Authorize]
        [HttpPost]
        public IActionResult Create(ProblemDTO problemDTO)
        {
            try
            {
                User loggedUser = GetCurrentUser();
                problemDTO.TouristId = loggedUser.Id;

                _createProblem.Execute(problemDTO);



                return Ok();

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [AllowAnonymous]
        [HttpGet("solve/{id}")]
        public IActionResult Solve([FromRoute] long id)
        {
            _solveProblem.Execute(id);
            return Ok();
        }

        [AllowAnonymous]
        [HttpGet("sendOnRevision/{id}")]
        public IActionResult SendOnRevision([FromRoute] long id)
        {
            _sendOnRevision.Execute(id);
            return Ok();
        }

        [AllowAnonymous]
        [HttpGet("reject/{id}")]
        public IActionResult Reject([FromRoute] long id)
        {
            _rejectProblem.Execute(id);
            return Ok();
        }

        [AllowAnonymous]
        [HttpGet("return/{id}")]
        public IActionResult Return([FromRoute] long id)
        {
            _returnProblem.Execute(id);
            return Ok();
        }

        [AllowAnonymous]
        [HttpGet("forAuthor")]
        public IActionResult GetForAuthor()
        {
            User loggedUser = GetCurrentUser();
            var problems = _problemService.GetAuthorsProblems(loggedUser.Id);
            return Ok(problems);
        }

        [AllowAnonymous]
        [HttpGet("forUser")]
        public IActionResult GetForUser()
        {
            User loggedUser = GetCurrentUser();
            var problems = _problemService.GetTouristsProblems(loggedUser.Id);
            return Ok(problems);
        }

        [Authorize]
        [HttpGet("getMaliciousUsers")]
        public IActionResult GetMaliciousUsers()
        {
            var users = _problemService.GetMaliciousUsers();
            return Ok(users);
        }

    }
}
