using HMS_DataAccessLayer.Repository.GenericRepository;
using HMS_EntityLayer.Entities;
using HMS_EntityLayer.Static.Enums;
using HMS_EntityLayer.ViewModels;
using log4net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace HospitalManagementSystem_MiniProject.Areas.Patient.Controllers
{
    [Area("Patient")]
    [Authorize(Roles = "Patient")]
    public class AppointmentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private static readonly ILog _logger = LogManager.GetLogger(typeof(AppointmentController));

        public AppointmentController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ActionResult> Index(int page = 1)
        {
            try
            {
                var patientId = GetLoggedInPatientId();
                if (patientId == Guid.Empty) return NotFound();

                var appointments = _unitOfWork.Appointments
                    .GetAll()
                    .Where(a => a.IsActive && a.PatientId == patientId)
                    .OrderByDescending(a => a.CreatedOn)
                    .AsQueryable();

                LoadDoctorPatientMaps();

                ViewBag.Departments = Enum.GetValues(typeof(DepartmentEnum))
                    .Cast<DepartmentEnum>()
                    .Select(d => new SelectListItem { Value = d.ToString(), Text = d.ToString() })
                    .ToList();

                ViewBag.StatusList = Enum.GetValues(typeof(AppointmentStatusEnum))
                    .Cast<AppointmentStatusEnum>()
                    .Select(s => new SelectListItem { Value = s.ToString(), Text = s.ToString() })
                    .ToList();

                var paginatedList = await PaginatedList<Appointment>.CreateAsync(appointments, page, 5);
                return View(paginatedList);
            }
            catch (Exception ex)
            {
                _logger.Error("Error occurred while fetching appointments", ex);
                return View("Error");
            }
        }

        public ActionResult Create()
        {
            try
            {
                var patientId = GetLoggedInPatientId();
                if (patientId == Guid.Empty) return RedirectToAction("EnterDetails");

                PopulateDropdowns();

                return View(new Appointment
                {
                    AppointmentDate = DateTime.Now,
                    DepartmentId = (DepartmentEnum)(-1),
                    PatientId = patientId
                });
            }
            catch (Exception ex)
            {
                _logger.Error("Error in Appointment Create GET: " + ex.Message);
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Appointment appointment)
        {
            try
            {
                if (appointment == null) return View();

                appointment.PatientId = GetLoggedInPatientId();

                if (!ModelState.IsValid)
                {
                    PopulateDropdowns();
                    return View(appointment);
                }

                _unitOfWork.Appointments.Add(appointment);
                _unitOfWork.saveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                _logger.Error("Error in Appointment Create POST");
                PopulateDropdowns();
                return View(appointment);
            }
        }

        public ActionResult Details(int id)
        {
            try
            {
                if (id == 0) return NotFound();

                var patientId = GetLoggedInPatientId();
                var patientObj = _unitOfWork.Patients.Get(o => o.PatientId == patientId);
                ViewBag.PatientName = patientObj.PatientName;

                var appointment = _unitOfWork.Appointments.Get(a => a.AppointmentId == id);

                var doctors = _unitOfWork.Doctors.GetAll()
                    .Select(d => new SelectListItem { Value = d.DoctorId.ToString(), Text = d.FirstName + " " + d.LastName })
                    .ToList();

                ViewBag.Doctors = doctors;
                ViewBag.DoctorMap = doctors.ToDictionary(x => x.Value, x => x.Text);

                return View(appointment);
            }
            catch (Exception ex)
            {
                _logger.Error("Error in Appointment Details: " + ex.Message);
                return NotFound(ex.Message);
            }
        }

        [HttpGet]
        public ActionResult EnterDetails()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return View(new HMS_EntityLayer.Entities.Patient
            {
                UserId = Guid.Parse(userIdString)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EnterDetails(HMS_EntityLayer.Entities.Patient model)
        {
            try
            {
                if (!ModelState.IsValid) return View(model);

                model.CreatedOn = DateTime.UtcNow;
                model.IsActive = true;

                _unitOfWork.Patients.Add(model);
                _unitOfWork.saveChanges();

                return RedirectToAction("Create", "Appointment");
            }
            catch (Exception ex)
            {
                _logger.Error("Error saving patient details: " + ex.Message);
                ModelState.AddModelError("", "Something went wrong.");
                return View(model);
            }
        }

        private Guid GetLoggedInPatientId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return _unitOfWork.Patients
                .GetAll()
                .Where(p => p.IsActive && p.UserId.ToString() == userIdString)
                .Select(p => p.PatientId)
                .FirstOrDefault();
        }

        private void LoadDoctorPatientMaps()
        {
            var doctors = _unitOfWork.Doctors.GetAll()
                .Select(d => new { d.DoctorId, Name = d.FirstName + " " + d.LastName })
                .ToList();

            var patients = _unitOfWork.Patients.GetAll()
                .Select(p => new { p.PatientId, p.PatientName })
                .ToList();

            ViewBag.DoctorMap = doctors.ToDictionary(d => d.DoctorId, d => d.Name);
            ViewBag.PatientMap = patients.ToDictionary(p => p.PatientId, p => p.PatientName);
        }

        private void PopulateDropdowns()
        {
            var doctorsFull = _unitOfWork.Doctors.GetAll().Select(d => new
            {
                Id = d.DoctorId.ToString(),
                Name = d.FirstName + " " + d.LastName,
                Specialty = d.Specialty,
                Department = (int)MapToDepartment(d.Specialty)
            }).ToList();

            var patients = _unitOfWork.Patients.GetAll()
                .Select(p => new SelectListItem { Value = p.PatientId.ToString(), Text = p.PatientName })
                .ToList();

            var doctorsSelect = doctorsFull
                .Select(d => new SelectListItem { Value = d.Id, Text = d.Name })
                .ToList();

            ViewBag.DoctorsFull = doctorsFull;
            ViewBag.Doctors = doctorsSelect;
            ViewBag.Patients = patients;
            ViewBag.DoctorMap = doctorsSelect.ToDictionary(x => x.Value, x => x.Text);
            ViewBag.PatientMap = patients.ToDictionary(x => x.Value, x => x.Text);

            ViewBag.Departments = Enum.GetValues(typeof(DepartmentEnum))
                .Cast<DepartmentEnum>()
                .Select(d => new SelectListItem { Value = ((int)d).ToString(), Text = d.ToString() })
                .ToList();
        }

        private DepartmentEnum MapToDepartment(string specialty)
        {
            if (string.IsNullOrWhiteSpace(specialty)) return DepartmentEnum.General;
            var s = specialty.ToLowerInvariant();
            if (s.Contains("cardio")) return DepartmentEnum.Cardiology;
            if (s.Contains("neuro")) return DepartmentEnum.Neurology;
            if (s.Contains("ortho")) return DepartmentEnum.Orthopedics;
            if (s.Contains("pediat")) return DepartmentEnum.Pediatrics;
            return DepartmentEnum.General;
        }
    }
}
