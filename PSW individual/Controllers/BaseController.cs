using Microsoft.AspNetCore.Mvc;
using PSW_individual.Model;
using PSW_individual.Service.Interface;

namespace PSW_individual.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BaseController<TEntity> : ControllerBase where TEntity : class
    {
        protected IUserService _userService;

        public BaseController(IUserService userService)
        {
            _userService = userService;
        }
        protected User GetCurrentUser()
        {
            string username = HttpContext.User.Claims.FirstOrDefault(c => c.Type == "Username")?.Value;

            return _userService.GetUserWithUsername(username);
        }

    }
}
