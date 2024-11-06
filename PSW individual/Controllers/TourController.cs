using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PSW_individual.DTO;
using PSW_individual.Model;
using PSW_individual.Service.Interface;

namespace PSW_individual.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TourController : BaseController<Tour>
    {

        private readonly IUserService _userService;
        private readonly ITourService _tourService;

        public TourController(IUserService userService, ITourService tourService) : base(userService)
        {
            _userService = userService;
            _tourService = tourService;
        }


        [Authorize]        //
        [HttpPost]
        public IActionResult Add(TourDTO tourDTO)
        {
            try
            {
              
                Tour tour = _tourService.Add(tourDTO, GetCurrentUser());

                return Ok(TourDTO.ConvertToDTO(tour));
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [AllowAnonymous]        //
        [HttpPost]
        [Route("{tourId}")]
        public IActionResult Get([FromRoute] long tourId)
        {
            try
            {

                Tour tour = _tourService.Get(tourId);

                return Ok(TourDTO.ConvertToDTO(tour));
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [AllowAnonymous]        //
        [HttpPost]
        [Route("addKeyPoints/{tourId}")]
        public IActionResult AddKeyPoints([FromForm] KeyPointDTO keyPointDTO, [FromRoute] long tourId)
        {
            try
            {

                _tourService.AddKeyPoint(tourId, keyPointDTO);

                return Ok();
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
