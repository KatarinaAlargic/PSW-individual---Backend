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
    public class PurchaseController : BaseController<TourCategory>
    {

        private readonly IUserService _userService;
        private readonly IPurchaseService _purchaseService;

        public PurchaseController(IUserService userService, IPurchaseService purchaseService) : base(userService)
        {
            _userService = userService;
            _purchaseService = purchaseService;
        }

        [Authorize]
        [HttpPost]
        [Route("{useBonusPoints}")]
        public IActionResult CreateRange(List<long> tourIds, [FromRoute] bool useBonusPoints)
        {
            try
            {
                _purchaseService.AddRange(GetCurrentUser(), tourIds, useBonusPoints);
                return Ok();
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
