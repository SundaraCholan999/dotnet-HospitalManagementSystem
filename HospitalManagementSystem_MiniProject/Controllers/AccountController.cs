using HMS_DataAccessLayer.Repository.GenericRepository;
using HMS_EntityLayer.DtoModels;
using HMS_EntityLayer.Entities;
using HMS_EntityLayer.Static.Enums;
using HospitalManagementSystem_MiniProject.CommonFunctions;
using log4net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Security.Policy;


namespace HospitalManagementSystem_MiniProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUnitOfWork _uow;
        private static readonly ILog _logger = LogManager.GetLogger(typeof(AccountController));
        public AccountController(IUnitOfWork uow) => _uow = uow;

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register() => View(new RegisterDto());

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterDto model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                var existing = _uow.Users.Get(u => u.Username == model.Username.Trim());
                if (existing != null)
                {
                    ModelState.AddModelError(nameof(model.Username), "Username already taken.");
                    return View(model);
                }

                var user = new User
                {
                    Username = model.Username.Trim(),
                    Role = model.Role,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                };

                user.PasswordHash = PasswordHashing.EncryptPassword(model.Password);

                _uow.Users.Add(user);
                _uow.saveChanges();

                return RedirectToAction(nameof(Login));
            }
            catch (Exception ex)
            {
                _logger.Error("Error during registration", ex);
                ModelState.AddModelError(string.Empty, "An error occurred during registration. Please try again.");
                return View(model);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string returnUrl = null)
        {
            try
            {
                ViewData["ReturnUrl"] = returnUrl;
                return View(new UserDto());
            }
            catch (Exception ex)
            {
                _logger.Error("Error displaying login page", ex);
                ModelState.AddModelError(string.Empty, "An error occurred while loading the login page. Please try again.");
                return View(new UserDto());
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(UserDto dto, string returnUrl = null)
        {
            try
            {
                ViewData["ReturnUrl"] = returnUrl;
                if (!ModelState.IsValid) return View(dto);

                var user = _uow.Users.Get(u => u.Username == dto.Username);

                bool passwordMatches = false;
                if (user != null && !string.IsNullOrEmpty(user.PasswordHash))
                {
                    try
                    {
                        var decrypted = PasswordHashing.DecryptPassword(user.PasswordHash);
                        passwordMatches = string.Equals(decrypted, dto.Password, StringComparison.Ordinal);
                    }
                    catch
                    {
                        passwordMatches = false;
                    }
                }

                if (user == null || !user.IsActive || !passwordMatches)
                {
                    ModelState.AddModelError(string.Empty, "Invalid credentials.");
                    return View(dto);
                }

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role.ToString())
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                });

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);

                var areaName = user.Role.ToString();
                var redirectPath = $"/{areaName}/Home/Index";
                return Redirect(redirectPath);
            }
            catch (Exception ex)
            {
                _logger.Error("Error during login", ex);
                ModelState.AddModelError(string.Empty, "An error occurred during login. Please try again.");
                return View(dto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToAction("Login", "Account");
            }
            catch (Exception ex)
            {
                _logger.Error("Error during logout", ex);
                ModelState.AddModelError(string.Empty, "An error occurred during logout. Please try again.");
                return RedirectToAction("Index", "Home");
            }
        }
    }
}