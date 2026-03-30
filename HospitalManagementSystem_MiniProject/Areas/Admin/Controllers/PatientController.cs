using HMS_DataAccessLayer.Repository;
using HMS_DataAccessLayer.Repository.GenericRepository;
using HMS_EntityLayer.Entities;
using HMS_EntityLayer.Static.Enums;
using HMS_EntityLayer.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;

namespace HospitalManagementSystem_MiniProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PatientController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(PatientController));

        public PatientController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ActionResult> Index(string gender = "", string search = "", int page = 1)
        {
            try
            {
                SetPendingPatientCount();

                var patients = _unitOfWork.Patients.GetAll()
                                .Where(p => p.IsActive)
                                .AsQueryable();

                if (!string.IsNullOrEmpty(search))
                    patients = patients.Where(p => p.PatientName.Contains(search));

                if (!string.IsNullOrEmpty(gender))
                    patients = patients.Where(p => p.Gender == gender);

                ViewBag.PatientCount = patients.Count();
                ViewBag.Search = search;
                ViewBag.Gender = gender;

                var paginatedList = await PaginatedList<HMS_EntityLayer.Entities.Patient>
                    .CreateAsync(patients.OrderByDescending(o => o.CreatedOn), page, 5);

                return View(paginatedList);
            }
            catch (Exception ex)
            {
                LogError("Error loading patients", ex);
                return NotFound(ex.Message);
            }
        }
        public ActionResult Create()
        {
            try
            {
                PopulatePatientUserDropdown();
                return View();
            }
            catch (Exception ex)
            {
                LogError("Error loading create patient page", ex);
                ModelState.AddModelError(string.Empty, "An error occurred while loading the page.");
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(HMS_EntityLayer.Entities.Patient patient)
        {
            try
            {
                if (patient == null || !ModelState.IsValid)
                {
                    PopulatePatientUserDropdown();
                    return View(patient);
                }

                _unitOfWork.Patients.Add(patient);
                _unitOfWork.saveChanges();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                LogError("Error creating patient", ex);
                PopulatePatientUserDropdown();
                return View(patient);
            }
        }

        public ActionResult Edit(Guid id)
        {
            try
            {
                var patient = GetPatientById(id);
                if (patient == null) return NotFound();

                return View(patient);
            }
            catch (Exception ex)
            {
                LogError("Error loading edit patient page", ex);
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(HMS_EntityLayer.Entities.Patient patient)
        {
            try
            {
                if (patient == null || !ModelState.IsValid)
                    return View(patient);

                _unitOfWork.Patients.Update(patient);
                _unitOfWork.saveChanges();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                LogError("Error updating patient", ex);
                return View(patient);
            }
        }

        public IActionResult Delete(Guid id)
        {
            try
            {
                var patient = GetPatientById(id);
                if (patient == null) return NotFound();

                return View(patient);
            }
            catch (Exception ex)
            {
                LogError("Error loading delete patient page", ex);
                return NotFound(ex.Message);
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePost(Guid id)
        {
            try
            {
                var patient = GetPatientById(id);
                if (patient == null) return NotFound();

                // Soft delete patient
                patient.IsActive = false;
                _unitOfWork.Patients.Update(patient);

                // Soft delete mapped user also
                var user = _unitOfWork.Users.Get(u => u.UserId == patient.UserId);
                if (user != null)
                {
                    user.IsActive = false;
                    _unitOfWork.Users.Update(user);
                }

                _unitOfWork.saveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                LogError("Error deleting patient", ex);
                return NotFound();
            }
        }

        private HMS_EntityLayer.Entities.Patient GetPatientById(Guid id)
        {
            if (id == Guid.Empty) return null;
            return _unitOfWork.Patients.Get(p => p.PatientId == id);
        }

        private void PopulatePatientUserDropdown()
        {
            var patientUsers = _unitOfWork.Users
                .GetAll()
                .Where(u => u.IsActive && u.Role == UserRolesEnum.Patient)
                .ToList();

            var existingIds = _unitOfWork.Patients
                .GetAll()
                .Where(p => p.IsActive)
                .Select(p => p.UserId)
                .ToList();

            var unassigned = patientUsers
                .Where(u => !existingIds.Contains(u.UserId))
                .OrderByDescending(c => c.CreatedOn)
                .ToList();

            ViewBag.PatientUsers = new SelectList(unassigned, "UserId", "Username");
        }

        private void SetPendingPatientCount()
        {
            var users = _unitOfWork.Users.GetAll()
                .Where(u => u.IsActive && u.Role == UserRolesEnum.Patient)
                .ToList();

            var existing = _unitOfWork.Patients.GetAll()
                .Where(p => p.IsActive)
                .Select(p => p.UserId)
                .ToList();

            ViewBag.PendingPatients = users.Count(u => !existing.Contains(u.UserId));
        }

        private void LogError(string message, Exception ex)
        {
            _logger.Error(message, ex);
        }
    }
}
