using HMS_DataAccessLayer.Repository.GenericRepository;
using HMS_EntityLayer.DtoModels;
using HMS_EntityLayer.Entities;
using HMS_EntityLayer.Static.Enums;
using HMS_EntityLayer.ViewModels;
using HMS_WebApi.CommonFunctions;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections;
using System.Threading.Tasks;

namespace HMS_WebApi.Controllers
{
    [ApiController]
    [Route("api/Admin/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private static readonly log4net.ILog _logger =
            log4net.LogManager.GetLogger(typeof(UsersController));

        public UsersController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("GetAllUsers")]

        public async Task<IActionResult> GetAllUsers([FromQuery] string search = "", [FromQuery] UserRolesEnum? role = null , int page = 1)
        {
            try
            {
                var users = _unitOfWork.Users
                    .GetAll()
                    .Where(u => u.IsActive)
                    .OrderByDescending(o => o.CreatedOn)
                    .AsQueryable();


                if (!string.IsNullOrWhiteSpace(search))
                    users = users.Where(u => u.Username.Contains(search));

                if (role != null)
                    users = users.Where(u => u.Role == role);

                int totalUserCount = users.Count();
                IEnumerable<User> paginatedUserList = await PaginatedList<User>.CreateAsync(users, page, 10);

                return Ok(new
                {
                    paginatedUserList,
                    totalUserCount
                });
            }
            catch (Exception ex)
            {
                _logger.Error("Error loading users", ex);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("GetUserById/{id}")]
        public IActionResult GetUserById(Guid id)
        {
            try
            {
                var user = _unitOfWork.Users.Get(u => u.UserId == id);
                if (user == null)
                    return NotFound("User not found.");
                user.PasswordHash = PasswordHashing.DecryptPassword(user.PasswordHash);

                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.Error("Error loading user", ex);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("CreateUser")]
        public IActionResult CreateUser([FromBody] userCreateDto createUserObj)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Incorrect Payload");
                }
                if (!Enum.TryParse<UserRolesEnum>(createUserObj.role, true, out var userRole))
                {
                    return BadRequest("Invalid role provided.");
                }

                var existing = _unitOfWork.Users.Get(u => u.Username == createUserObj.userName && u.IsActive);
                if (existing != null)
                {
                    return BadRequest("Username already exists.");
                }
                
                var encryptedPassword = PasswordHashing.EncryptPassword(createUserObj.password);


                User userCreateObj = new User
                {
                    Username = createUserObj.userName,
                    PasswordHash = encryptedPassword,
                    Role = userRole,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                };
                _unitOfWork.Users.Add(userCreateObj);
                _unitOfWork.saveChanges();

                return Ok();

            }
            catch (Exception ex)
            {
                _logger.Error("Error creating user", ex);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("UpdateUser/{userId}")]
        public IActionResult UpdateUser(Guid userId, [FromBody] userCreateDto updatedUser)
        {
            try
            {
                var userDb = _unitOfWork.Users.Get(u => u.UserId == userId);
                if (userDb == null)
                    return NotFound("User not found.");

                if (!Enum.TryParse<UserRolesEnum>(updatedUser.role, true, out var userRole))
                {
                    return BadRequest("Invalid role provided.");
                }

                bool roleChanged = userDb.Role != userRole;

                userDb.Username = updatedUser.userName;
                userDb.Role = userRole;

                _unitOfWork.Users.Update(userDb);

                if (roleChanged)
                    DeactivateLinkedDoctorAndPatient(userDb.UserId);

                _unitOfWork.saveChanges();

                return Ok(userDb);
            }
            catch (Exception ex)
            {
                _logger.Error("Error updating user", ex);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("DeleteUserById/{id}")]
        public IActionResult DeleteUserById(Guid id)
        {
            try
            {
                var user = _unitOfWork.Users.Get(u => u.UserId == id);
                if (user == null)
                    return NotFound("User not found.");

                user.IsActive = false;
                _unitOfWork.Users.Update(user);

                DeactivateLinkedDoctorAndPatient(id);

                _unitOfWork.saveChanges();

                return Ok("User deleted Successfully");
            }
            catch (Exception ex)
            {
                _logger.Error("Error deleting user", ex);
                return StatusCode(500, ex.Message);
            }
        }
        private void DeactivateLinkedDoctorAndPatient(Guid userId)
        {
            var doctor = _unitOfWork.Doctors.Get(d => d.UserId == userId);
            if (doctor != null)
            {
                doctor.IsActive = false;
                _unitOfWork.Doctors.Update(doctor);
            }

            var patient = _unitOfWork.Patients.Get(p => p.UserId == userId);
            if (patient != null)
            {
                patient.IsActive = false;
                _unitOfWork.Patients.Update(patient);
            }
        }
    }
}
