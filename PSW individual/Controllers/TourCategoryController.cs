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
    public class TourCategoryController : BaseController<TourCategory>
    {

        private readonly IUserService _userService;
        private readonly ITourCategoryService _tourCategoryService;

        public TourCategoryController(IUserService userService, ITourCategoryService tourCategoryService) : base(userService)
        {
            _userService = userService;
            _tourCategoryService = tourCategoryService;
        }

        [AllowAnonymous]        
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                return Ok(_tourCategoryService.GetAll());
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
