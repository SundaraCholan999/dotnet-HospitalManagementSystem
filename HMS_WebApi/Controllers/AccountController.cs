using HMS_DataAccessLayer.Repository.GenericRepository;
using HMS_EntityLayer.DtoModels;
using HMS_EntityLayer.Entities;
using HMS_WebApi.CommonFunctions;
using log4net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System.Security.Claims;

namespace HMS_WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private static readonly ILog _logger = LogManager.GetLogger(typeof(AccountController));
        public AccountController(IUnitOfWork uow) => _uow = uow;

        [HttpPost("register")]
        [AllowAnonymous]
        public IActionResult Register([FromBody] RegisterDto model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existing = _uow.Users.Get(u => u.Username == model.Username.Trim());
                if (existing != null)
                {
                    return BadRequest("Username is already taken.");
                }

                var user = new User
                {
                    Username = model.Username.Trim(),
                    Role = model.Role,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true,
                    PasswordHash = PasswordHashing.EncryptPassword(model.Password)
                };


                _uow.Users.Add(user);
                _uow.saveChanges();

                return Ok(new
                {
                    message = "Registration successful",
                    userId = user.UserId
                });
            }
            catch (Exception ex)
            {
                _logger.Error("Error during registration", ex);
                return StatusCode(500, new { message = "Server error occurred" });
            }
        }
        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] UserDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = _uow.Users.Get(u => u.Username == dto.Username);

                if (user == null || !user.IsActive)
                    return Unauthorized(new { message = "Invalid credentials" });

                // Check password
                bool passwordMatches = false;
                try
                {
                    var actualPassword = PasswordHashing.DecryptPassword(user.PasswordHash);
                    passwordMatches = dto.Password == actualPassword;
                }
                catch
                {
                    passwordMatches = false;
                }

                if (!passwordMatches)
                    return Unauthorized(new { message = "Invalid credentials" });

                //// API version: return token-like user info (not cookies)
                //var claims = new[]
                //{
                //    new Claim("UserId", user.UserId.ToString()),
                //    new Claim("Username", user.Username),
                //    new Claim("Role", user.Role.ToString())
                //};

                return Ok(new
                {
                    message = "Login successful",
                    user = new
                    {
                        user.UserId,
                        user.Username,
                        role = user.Role.ToString()
                    },
                    //claims
                });
            }
            catch (Exception ex)
            {
                _logger.Error("Error during login", ex);
                return StatusCode(500, new { message = "Server error occurred" });
            }
        }
        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            try
            {
                return Ok(new { message = "Logged out successfully" });
            }
            catch (Exception ex)
            {
                _logger.Error("Error during logout", ex);
                return StatusCode(500, new { message = "Server error occurred" });
            }
        }

    }
}
