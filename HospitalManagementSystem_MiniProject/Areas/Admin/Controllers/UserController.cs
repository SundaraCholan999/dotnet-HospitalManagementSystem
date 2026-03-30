using HMS_DataAccessLayer.Repository.GenericRepository;
using HMS_EntityLayer.DtoModels;
using HMS_EntityLayer.Entities;
using HMS_EntityLayer.Static.Enums;
using HMS_EntityLayer.ViewModels;
using HospitalManagementSystem_MiniProject.CommonFunctions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HospitalManagementSystem_MiniProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/[controller]/[action]")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private static readonly log4net.ILog _logger =
            log4net.LogManager.GetLogger(typeof(UserController));

        public UserController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ActionResult> Index(string search = "", UserRolesEnum? role = null, int page = 1)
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

                ViewBag.UserCount = users.Count();
                ViewBag.Search = search;
                ViewBag.Role = role;

                var paginatedList = await PaginatedList<User>.CreateAsync(users, page, 5);
                return View(paginatedList);
            }
            catch (Exception ex)
            {
                _logger.Error("Error loading users", ex);
                return NotFound(ex.Message);
            }
        }

        public ActionResult Create()
        {
            try
            {
                return View(new UserHandling
                {
                    User = new User(),
                    UserDto = new UserDto()
                });
            }
            catch (Exception ex)
            {
                _logger.Error("Error loading create user page", ex);
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public ActionResult Create(UserHandling obj)
        {
            try
            {
                if (obj.User == null || obj.UserDto == null)
                    return View(obj);

                var existing = _unitOfWork.Users.Get(u => u.Username == obj.UserDto.Username && u.IsActive);
                if (existing != null)
                {
                    ModelState.AddModelError("UserDto.Username", "Username already exists.");
                    return View(obj);
                }
                

                // Validate password and username are not the same
                if (!string.IsNullOrEmpty(obj.UserDto.Password) && !string.IsNullOrEmpty(obj.UserDto.Username) &&
                    string.Equals(obj.UserDto.Password, obj.UserDto.Username, StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError("UserDto.Password", "Password cannot be the same as the username.");
                    return View(obj);
                }

                // Map fields from DTO to entity
                obj.User.Username = obj.UserDto.Username;
                obj.User.PasswordHash = PasswordHashing.EncryptPassword(obj.UserDto.Password ?? "");
                obj.User.CreatedOn = DateTime.UtcNow;
                obj.User.IsActive = true;

                _unitOfWork.Users.Add(obj.User);
                _unitOfWork.saveChanges();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.Error("Error creating user", ex);
                return View(obj);
            }
        }
        public ActionResult Edit(Guid id)
        {
            try
            {
                var user = _unitOfWork.Users.Get(u => u.UserId == id);
                if (user == null)
                    return NotFound();

                return View(user);
            }
            catch (Exception ex)
            {
                _logger.Error("Error loading edit user page", ex);
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public ActionResult Edit(User userObj)
        {
            try
            {
                var userDb = _unitOfWork.Users.Get(u => u.UserId == userObj.UserId);
                if (userDb == null)
                    return NotFound();

                bool roleChanged = userDb.Role != userObj.Role;

                userDb.Username = userObj.Username;
                userDb.Role = userObj.Role;

                _unitOfWork.Users.Update(userDb);

                if (roleChanged)
                    DeactivateLinkedDoctorAndPatient(userDb.UserId);

                _unitOfWork.saveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.Error("Error updating user", ex);
                return View(userObj);
            }
        }

        public IActionResult Delete(Guid id)
        {
            try
            {
                var user = _unitOfWork.Users.Get(u => u.UserId == id);
                if (user == null)
                    return NotFound();

                return View(user);
            }
            catch (Exception ex)
            {
                _logger.Error("Error loading delete user page", ex);
                return NotFound(ex.Message);
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePost(Guid userId)
        {
            try
            {
                var userObj = _unitOfWork.Users.Get(u => u.UserId == userId);
                if (userObj == null)
                    return NotFound();

                userObj.IsActive = false;
                _unitOfWork.Users.Update(userObj);

                DeactivateLinkedDoctorAndPatient(userId);

                _unitOfWork.saveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.Error("Error deleting user", ex);
                return NotFound();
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
