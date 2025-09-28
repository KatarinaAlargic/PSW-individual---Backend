using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PSW_individual.DTO;
using PSW_individual.Model;
using PSW_individual.Repository;
using PSW_individual.Service;
using PSW_individual.Service.Interface;

namespace PSW_individual.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : BaseController<User>
    {
        private readonly IUserService _userService;
        private readonly EmailService _emailService;


        public UserController(IUserService userService, EmailService emailService) : base(userService)
        {
            _userService = userService;
            _emailService = emailService;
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
        [Route("points")]
        [HttpGet]
        public IActionResult GetPoints()
        {
            User user = GetCurrentUser();

            return Ok(user.Points);

        }


        [Authorize]
        [Route("whoami")]
        [HttpGet]
        public IActionResult GetUser()
        {
            User user = GetCurrentUser();
            return Ok(UserDTO.ConvertToDTO(user));
        }

        [Authorize]
        [Route("updateInterests")]
        [HttpPost]
        public IActionResult UpdateInterests(List<long> interestIds)
        {
            try
            {
                User user = GetCurrentUser();

                _userService.UpdateInterests(user, interestIds);

                return Ok();
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("getMaliciousAuthors")]
        public IActionResult GetMaliciousAuthors()
        {
            var users = _userService.GetMaliciousAuthors();
            return Ok(users);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("blockUser/{id}")]
        public IActionResult BlockUser([FromRoute] long id)
        {
            User user = _userService.BlockUser(id);
            if (user == null)
            {
                return BadRequest();
            }
            _emailService.SendBlockNotification(user);


            return Ok(UserDTO.ConvertToDTO(user));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("unblockUser/{id}")]
        public IActionResult UnblockUser([FromRoute] long id)
        {
            User user = _userService.UnblockUser(id);
            if (user == null)
            {
                return BadRequest();
            }
            _emailService.SendUnblockNotification(user);


            return Ok(UserDTO.ConvertToDTO(user));
        }
    }

}

