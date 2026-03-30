using HMS_DataAccessLayer.Repository.GenericRepository;
using HMS_EntityLayer.Entities;
using HMS_EntityLayer.Static.Enums;
using HMS_EntityLayer.ViewModels;
using log4net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace HospitalManagementSystem_MiniProject.Areas.Doctor.Controllers
{
    [Area("Doctor")]
    [Authorize(Roles = "Doctor")]
    public class PatientController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private static ILog _logger = LogManager.GetLogger(typeof(PatientController));

        public PatientController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ActionResult> Index(string gender = "", string search = "", int page = 1)
        {
            try
            {
                var doctorId = GetLoggedInDoctorId();
                if (doctorId == Guid.Empty) return NotFound("Doctor not found.");

                var patients = GetPatientsForDoctor(doctorId);

                ViewBag.PatientCount = patients.Count;

                if (!string.IsNullOrEmpty(search))
                    patients = patients.Where(u => u.PatientName.Contains(search)).ToList();

                if (!string.IsNullOrEmpty(gender))
                    patients = patients.Where(u => u.Gender == gender).ToList();

                ViewBag.Search = search;
                ViewBag.Gender = gender;

                var paginatedList = await PaginatedList<HMS_EntityLayer.Entities.Patient>.CreateAsync(patients, page, 5);
                return View(paginatedList);
            }
            catch (Exception ex)
            {
                _logger.Error("Error Occured while rendering patient list for doctor View : " + ex.Message);
                return NotFound(ex.Message);
            }
        }

        private Guid GetLoggedInDoctorId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return _unitOfWork.Doctors
                .GetAll()
                .Where(a => a.IsActive && a.UserId.ToString() == userIdString)
                .Select(p => p.DoctorId)
                .FirstOrDefault();
        }

        private List<HMS_EntityLayer.Entities.Patient> GetPatientsForDoctor(Guid doctorId)
        {
            var appointmentList = _unitOfWork.Appointments
                .GetAll()
                .Where(a => a.DoctorId == doctorId)
                .Select(a => a.PatientId)
                .Distinct()
                .ToList();

            return _unitOfWork.Patients
                .GetAll()
                .Where(p => appointmentList.Contains(p.PatientId) && p.IsActive)
                .OrderByDescending(a => a.CreatedOn)
                .ToList();
        }
    }
}
