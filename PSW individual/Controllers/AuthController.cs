using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PSW_individual.Configuration;
using PSW_individual.DTO;
using PSW_individual.Model;
using PSW_individual.Service.Interface;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PSW_individual.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : BaseController<User>
    {
        private readonly IUserService _userService;
        private readonly ProjectConfiguration _configuration;

        public AuthController(ProjectConfiguration configuration, IUserService userService) : base(userService)
        {
            _configuration = configuration;
            _userService = userService;
        }
        [Route("login")]
        [HttpPost]
        public IActionResult Login(LoginDTO login)
        {
            if (login.ClientID != _configuration.ClientID || login.ClientSecret != _configuration.ClientSecret)
            {
                return BadRequest("Client id or secret was not correct.");
            }

            if (login == null || login.Username == null || login.Password == null)
            {
                return BadRequest("Invalid request.");
            }

            User user = _userService.GetUserWithUsername(login.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(login.Password, user.Password))
            {
                return BadRequest("Bad credentials!");
            }

            Claim[] claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, _configuration.Jwt.Subject),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, ((int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds).ToString()),
                new Claim("Id", user.Id.ToString()),
                new Claim("Username", user.Username),
                new Claim(ClaimTypes.Role, user.Role.ToString()) // Assigning the role "Admin" for demonstration purposes

            };

            SymmetricSecurityKey key = new(Encoding.UTF8.GetBytes(_configuration.Jwt.Key));
            SigningCredentials signIn = new(key, SecurityAlgorithms.HmacSha256);

            JwtSecurityToken token = new(
                _configuration.Jwt.Issuer,
                _configuration.Jwt.Audience,
                claims,
                expires: DateTime.UtcNow.AddMinutes(15), // Set to expire in 15 minutes
                signingCredentials: signIn
            );

            return Ok(new JwtSecurityTokenHandler().WriteToken(token));
        }


        /*  [Route("login")]
          [HttpPost]
          public IActionResult Login(LoginDTO login)
          {
              if (login.ClientID != _configuration.ClientID || login.ClientSecret != _configuration.ClientSecret)
              {
                  return BadRequest("Client id or secret was not correct.");
              }

              if (login == null || login.Username == null || login.Password == null)
              {
                  return BadRequest("Invalid request.");
              }

              User user = _userService.GetUserWithUsername(login.Username);

              if (user == null || !BCrypt.Net.BCrypt.Verify(login.Password, BCrypt.Net.BCrypt.HashPassword(user.Password)))
              {
                  return BadRequest("Bad credentials!");
              }

              Claim[] claims = new[]
              {
                  new Claim(JwtRegisteredClaimNames.Sub, _configuration.Jwt.Subject),
                  new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                  new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString()),
                  new Claim("Id", user.Id.ToString()),
                  new Claim("Username", user.Username)
              };

              SymmetricSecurityKey key = new(Encoding.UTF8.GetBytes(_configuration.Jwt.Key));

              SigningCredentials signIn = new(key, SecurityAlgorithms.HmacSha256);

              JwtSecurityToken token = new(_configuration.Jwt.Issuer, _configuration.Jwt.Audience, claims, expires: DateTime.UtcNow.AddDays(1), signingCredentials: signIn);

              return Ok(new JwtSecurityTokenHandler().WriteToken(token));
          }*/
    }
}
