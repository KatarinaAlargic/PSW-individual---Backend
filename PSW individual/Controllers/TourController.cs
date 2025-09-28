using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PSW_individual.DTO;
using PSW_individual.EventSourcing.Application.BuisnessUseCases;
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

        [AllowAnonymous]
        [HttpGet]
        [Route("")]
        public IActionResult GetAllPublished()
        {
            try
            {

                List<Tour> tours = _tourService.GetAllPublished();

                return Ok(TourDTO.ConvertToDTOList(tours));
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [AllowAnonymous]
        [HttpGet]
        [Route("rewarded")]
        public IActionResult GetByRewardedAuthor()
        {
            try
            {

                List<Tour> tours = _tourService.GetByRewardedAuthor();

                return Ok(TourDTO.ConvertToDTOList(tours));
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);

            }
        }


        [AllowAnonymous]
        [HttpGet]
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

        [Authorize(Roles = "TourAuthor")]
        [HttpGet]
        [Route("status/{status}")]
        public IActionResult GetByAuthorAndStatus([FromRoute] string status)
        {
            try
            {

                List<Tour> tours = _tourService.GetByAuthorAndStatus(GetCurrentUser(), status);

                return Ok(TourDTO.ConvertToDTOList(tours));
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "TourAuthor")]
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

        [Authorize(Roles = "TourAuthor")]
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

        [Authorize(Roles = "TourAuthor")]
        [HttpGet]
        [Route("publish/{tourId}")]
        public IActionResult Publish([FromRoute] long tourId)
        {
            try
            {

                _tourService.Publish(GetCurrentUser(), tourId);

                return Ok();
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Roles = "TourAuthor")]
        [HttpGet]
        [Route("cancel/{tourId}")]
        public IActionResult Cancel([FromRoute] long tourId)
        {
            try
            {

                _tourService.Cancel(GetCurrentUser(), tourId);

                return Ok();
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

       

    }
}
