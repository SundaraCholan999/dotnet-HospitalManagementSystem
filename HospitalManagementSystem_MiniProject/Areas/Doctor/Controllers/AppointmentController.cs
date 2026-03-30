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
    public class AppointmentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private static ILog _logger = LogManager.GetLogger(typeof(AppointmentController));

        public AppointmentController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ActionResult> Index(
                string search = "",
                DepartmentEnum? departmentId = null,
                AppointmentStatusEnum? status = null,
                DateTime? fromDate = null,
                DateTime? toDate = null,
                int page = 1)
        {
            try
            {
                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

                var doctorId = _unitOfWork.Doctors
                    .GetAll()
                    .Where(a => a.IsActive && a.UserId.ToString() == userIdString)
                    .Select(p => p.DoctorId)
                    .FirstOrDefault();

                var appointments = _unitOfWork.Appointments
                    .GetAll()
                    .Where(a => a.IsActive && a.DoctorId == doctorId)
                    .OrderByDescending(a => a.CreatedOn)
                    .AsQueryable();

                ViewBag.AppointmentCount = appointments.Count();

                var doctors = _unitOfWork.Doctors.GetAll()
                    .Select(d => new { d.DoctorId, Name = d.FirstName + " " + d.LastName })
                    .ToList();

                var patients = _unitOfWork.Patients.GetAll()
                    .Select(p => new { p.PatientId, p.PatientName })
                    .ToList();

                var doctorMap = doctors.ToDictionary(d => d.DoctorId, d => d.Name);
                var patientMap = patients.ToDictionary(p => p.PatientId, p => p.PatientName);

                if (!string.IsNullOrEmpty(search))
                {
                    var lower = search.ToLower();

                    appointments = appointments.Where(a =>
                           a.Reason.ToLower().Contains(lower)
                        || a.DepartmentId.ToString().ToLower().Contains(lower)
                        || a.Status.ToString().ToLower().Contains(lower)
                        || a.AppointmentDate.ToString().ToLower().Contains(lower)
                        || (patientMap.ContainsKey(a.PatientId) &&
                            patientMap[a.PatientId].ToLower().Contains(lower))
                    );
                }

                if (departmentId != null)
                    appointments = appointments.Where(a => a.DepartmentId == departmentId);

                if (status != null)
                    appointments = appointments.Where(a => a.Status == status);

                if (fromDate != null)
                    appointments = appointments.Where(a => a.AppointmentDate >= fromDate.Value);

                if (toDate != null)
                    appointments = appointments.Where(a => a.AppointmentDate <= toDate.Value);

                ViewBag.DoctorMap = doctorMap;
                ViewBag.PatientMap = patientMap;

                ViewBag.Departments = Enum.GetValues(typeof(DepartmentEnum))
                    .Cast<DepartmentEnum>()
                    .Select(d => new SelectListItem { Value = d.ToString(), Text = d.ToString() })
                    .ToList();

                ViewBag.StatusList = Enum.GetValues(typeof(AppointmentStatusEnum))
                    .Cast<AppointmentStatusEnum>()
                    .Select(s => new SelectListItem { Value = s.ToString(), Text = s.ToString() })
                    .ToList();

                ViewBag.Search = search;
                ViewBag.FilterDepartment = departmentId;
                ViewBag.FilterStatus = status;
                ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
                ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

                var paginatedList = await PaginatedList<Appointment>.CreateAsync(appointments, page, 5);
                return View(paginatedList);
            }
            catch (Exception ex)
            {
                _logger.Error("Error loading appointments: " + ex.Message);
                return NotFound(ex.Message);
            }
        }

        public ActionResult Details(int id)
        {
            try
            {
                if (id == 0) return NotFound();

                var appointment = _unitOfWork.Appointments.Get(a => a.AppointmentId == id);

                var doctors = _unitOfWork.Doctors.GetAll()
                    .Select(d => new SelectListItem { Value = d.DoctorId.ToString(), Text = d.FirstName + " " + d.LastName })
                    .ToList();

                var patients = _unitOfWork.Patients.GetAll()
                    .Select(p => new SelectListItem { Value = p.PatientId.ToString(), Text = p.PatientName })
                    .ToList();

                ViewBag.Doctors = doctors;
                ViewBag.Patients = patients;
                ViewBag.DoctorMap = doctors.ToDictionary(x => x.Value, x => x.Text);
                ViewBag.PatientMap = patients.ToDictionary(x => x.Value, x => x.Text);

                return View(appointment);
            }
            catch (Exception ex)
            {
                _logger.Error("Error in Appointment Details: " + ex.Message);
                return NotFound(ex.Message);
            }
        }
        public ActionResult Create()
        {
            try
            {
                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

                var doctorId = _unitOfWork.Doctors
                    .GetAll()
                    .Where(a => a.IsActive && a.UserId.ToString() == userIdString)
                    .Select(p => p.DoctorId)
                    .FirstOrDefault();

                if (doctorId == Guid.Empty)
                {
                    return RedirectToAction("EnterDetails");
                }

                PopulateDropdowns();

                return View(new Appointment
                {
                    AppointmentDate = DateTime.Now,
                    DepartmentId = (DepartmentEnum)(-1),
                    DoctorId = doctorId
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
        public ActionResult Edit(int id)
        {
            try
            {
                if (id == 0) return NotFound();

                var appointment = _unitOfWork.Appointments.Get(a => a.AppointmentId == id);
                if (appointment == null) return NotFound();

                PopulateDropdowns();
                return View(appointment);
            }
            catch (Exception ex)
            {
                _logger.Error("Error in Appointment Edit GET: " + ex.Message);
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Appointment appointment)
        {
            try
            {
                if (appointment == null) return BadRequest();

                if (!ModelState.IsValid)
                {
                    PopulateDropdowns();
                    return View(appointment);
                }

                _unitOfWork.Appointments.Update(appointment);
                _unitOfWork.saveChanges();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.Error("Error in Appointment Edit POST: " + ex.Message);
                PopulateDropdowns();
                return NotFound();
            }
        }

        public ActionResult EnterDetails()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var model = new HMS_EntityLayer.Entities.Doctor
            {
                UserId = Guid.Parse(userIdString)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EnterDetails(HMS_EntityLayer.Entities.Doctor model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                model.CreatedOn = DateTime.UtcNow;
                model.IsActive = true;

                _unitOfWork.Doctors.Add(model);
                _unitOfWork.saveChanges();

                return RedirectToAction("Create", "Appointment");
            }
            catch (Exception ex)
            {
                _logger.Error("Error saving doctor details: " + ex.Message);
                ModelState.AddModelError("", "Something went wrong.");
                return View(model);
            }
        }
        private void PopulateDropdowns()
        {
            var doctorsFull = _unitOfWork.Doctors.GetAll()
                .Select(d => new
                {
                    Id = d.DoctorId.ToString(),
                    Name = d.FirstName + " " + d.LastName,
                    Specialty = d.Specialty,
                    Department = (int)MapToDepartment(d.Specialty)
                })
                .ToList();

            var patients = _unitOfWork.Patients.GetAll()
                .Select(p => new SelectListItem
                {
                    Value = p.PatientId.ToString(),
                    Text = p.PatientName
                }).ToList();

            var doctorsSelect = doctorsFull
                .Select(d => new SelectListItem
                {
                    Value = d.Id,
                    Text = d.Name
                }).ToList();

            ViewBag.DoctorsFull = doctorsFull;
            ViewBag.Doctors = doctorsSelect;
            ViewBag.Patients = patients;
            ViewBag.DoctorMap = doctorsSelect.ToDictionary(x => x.Value, x => x.Text);
            ViewBag.PatientMap = patients.ToDictionary(x => x.Value, x => x.Text);

            ViewBag.Departments = Enum.GetValues(typeof(DepartmentEnum))
                .Cast<DepartmentEnum>()
                .Select(d => new SelectListItem
                {
                    Value = ((int)d).ToString(),
                    Text = d.ToString()
                })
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
