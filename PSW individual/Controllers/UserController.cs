using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PSW_individual.DTO;
using PSW_individual.Model;
using PSW_individual.Service.Interface;

namespace PSW_individual.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : BaseController<User>
    {
        private readonly IUserService _userService;


        public UserController(IUserService userService) : base(userService)
        {
            _userService = userService;

        }

        [AllowAnonymous]
        [Route("registrate")]
        [HttpPost]
        public IActionResult Registrate(RegistrationDTO registrationDTO)
        {
            try
            {
                if (registrationDTO == null)
                {
                    return BadRequest("Invalid request");
                }

                if (_userService.GetUserWithUsername(registrationDTO.Username) != null)
                {
                    return BadRequest("Username already exists");
                }

                User user = _userService.Registrate(registrationDTO);

                return Ok(UserDTO.ConvertToDTO(user));
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [Route("whoami")]
        [HttpGet]
        public IActionResult GetUser()
        {
            User user = GetCurrentUser();

            return Ok(UserDTO.ConvertToDTO(user));

        }


        [Authorize(Roles = "Tourist")]
        [Route("whoami2")]
        [HttpGet]
        public IActionResult GetUser2()
        {
             User user = GetCurrentUser();

            //   return Ok(UserDTO.ConvertToDTO(user));
            return Ok(user);

        }

    }

}

