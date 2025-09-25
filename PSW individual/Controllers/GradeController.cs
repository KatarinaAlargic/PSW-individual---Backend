using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PSW_individual.DTO;
using PSW_individual.Model;
using PSW_individual.Service;
using PSW_individual.Service.Interface;

namespace PSW_individual.Controllers
{
     [Route("api/[controller]")]
    [ApiController]
    public class GradeController : BaseController<TourCategory>
    {

        private readonly IUserService _userService;
        private readonly IGradeService _gradeService;

        public GradeController(IUserService userService, IGradeService gradeService) : base(userService)
        {
            _userService = userService;
            _gradeService = gradeService;
        }

        [Authorize(Roles = "Tourist")]
        [HttpPost]
        public IActionResult Add(GradeDTO gradeDTO)
        {
            try
            {
                Grade grade = _gradeService.Add(gradeDTO, GetCurrentUser());
                return Ok(GradeDTO.ConvertToDTO(grade));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("tour/{tourId}")]
        public IActionResult GetByTour([FromRoute] long tourId)
        {
            try
            {

                List<Grade> grades = _gradeService.GetByTourId(tourId);

                return Ok(GradeDTO.ConvertToDTOList(grades));
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
