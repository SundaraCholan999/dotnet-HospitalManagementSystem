using HMS_DataAccessLayer.Repository;
using HMS_DataAccessLayer.Repository.GenericRepository;
using HMS_EntityLayer.Entities;
using HMS_EntityLayer.Static.Enums;
using HMS_EntityLayer.ViewModels;
using log4net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;

namespace HospitalManagementSystem_MiniProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DoctorController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private static readonly ILog _logger = LogManager.GetLogger(typeof(DoctorController));

        public DoctorController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ActionResult> Index(string depart = "", string search = "", int page = 1)
        {
            try
            {
                SetPendingDoctorCount();

                var doctors = _unitOfWork.Doctors
                    .GetAll()
                    .Where(d => d.IsActive)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(search))
                    doctors = doctors.Where(u => u.FirstName.Contains(search) || u.LastName.Contains(search));

                if (TryConvertDepartment(depart, out DepartmentEnum deptEnum))
                    doctors = doctors.Where(u => u.Specialty == deptEnum.ToString());

                ViewBag.Search = search;
                ViewBag.Department = depart;
                ViewBag.DoctorCount = doctors.Count();

                var paginatedList = await PaginatedList<HMS_EntityLayer.Entities.Doctor>.CreateAsync(doctors.OrderByDescending(o => o.CreatedOn), page, 5);
                return View(paginatedList);

            }
            catch (Exception ex)
            {
                LogError("Error loading doctors", ex);
                return NotFound(ex.Message);
            }
        }

        public ActionResult Details(Guid id)
        {
            try
            {
                var doctor = GetDoctorById(id);
                if (doctor == null) return NotFound();
                return View(doctor);
            }
            catch (Exception ex)
            {
                LogError("Error loading doctor details", ex);
                return NotFound(ex.Message);
            }
        }
        public ActionResult Create()
        {
            try
            {
                PopulateDoctorUserDropdown();
                return View();
            }
            catch (Exception ex)
            {
                LogError("Error loading create doctor view", ex);
                ModelState.AddModelError(string.Empty, "An error occurred while loading the page.");
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(HMS_EntityLayer.Entities.Doctor doctor)
        {
            try
            {
                if (doctor == null || !ModelState.IsValid)
                {
                    PopulateDoctorUserDropdown();
                    return View(doctor);
                }

                _unitOfWork.Doctors.Add(doctor);
                _unitOfWork.saveChanges();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                LogError("Error creating doctor", ex);
                PopulateDoctorUserDropdown();
                return View(doctor);
            }
        }

        public ActionResult Edit(Guid id)
        {
            try
            {
                var doctor = GetDoctorById(id);
                if (doctor == null) return NotFound();
                return View(doctor);
            }
            catch (Exception ex)
            {
                LogError("Error loading doctor edit page", ex);
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(HMS_EntityLayer.Entities.Doctor doctor)
        {
            try
            {
                if (doctor == null || !ModelState.IsValid)
                    return View(doctor);

                _unitOfWork.Doctors.Update(doctor);
                _unitOfWork.saveChanges();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                LogError("Error updating doctor", ex);
                return View(doctor);
            }
        }

        public IActionResult Delete(Guid id)
        {
            try
            {
                var doctor = GetDoctorById(id);
                if (doctor == null) return NotFound();
                return View(doctor);
            }
            catch (Exception ex)
            {
                LogError("Error loading doctor delete page", ex);
                return NotFound(ex.Message);
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePost(Guid id)
        {
            try
            {
                var doctor = GetDoctorById(id);
                if (doctor == null) return NotFound();

                doctor.IsActive = false;
                _unitOfWork.Doctors.Update(doctor);
                _unitOfWork.saveChanges();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                LogError("Error deleting doctor", ex);
                return NotFound();
            }
        }


        private HMS_EntityLayer.Entities.Doctor GetDoctorById(Guid id)
        {
            if (id == Guid.Empty) return null;
            return _unitOfWork.Doctors.Get(d => d.DoctorId == id);
        }

        private void LogError(string message, Exception ex)
        {
            _logger.Error(message, ex);
        }

        private void PopulateDoctorUserDropdown()
        {
            var doctorUsers = _unitOfWork.Users.GetAll()
                .Where(u => u.IsActive && u.Role == UserRolesEnum.Doctor)
                .ToList();

            var existingIds = _unitOfWork.Doctors.GetAll()
                .Where(d => d.IsActive)
                .Select(d => d.UserId)
                .ToList();

            var unassigned = doctorUsers
                .Where(u => !existingIds.Contains(u.UserId))
                .ToList();

            ViewBag.DoctorUsers = new SelectList(unassigned, "UserId", "Username");
        }

        private bool TryConvertDepartment(string depart, out DepartmentEnum departmentEnum)
        {
            departmentEnum = default;
            return int.TryParse(depart, out int value) &&
                   Enum.IsDefined(typeof(DepartmentEnum), value) &&
                   (departmentEnum = (DepartmentEnum)value) != null;
        }

        private void SetPendingDoctorCount()
        {
            var users = _unitOfWork.Users.GetAll()
                .Where(u => u.IsActive && u.Role == UserRolesEnum.Doctor)
                .ToList();

            var existing = _unitOfWork.Doctors.GetAll()
                .Where(d => d.IsActive)
                .Select(d => d.UserId)
                .ToList();

            ViewBag.PendingDoctor = users.Count(u => !existing.Contains(u.UserId));
        }
    }
}
