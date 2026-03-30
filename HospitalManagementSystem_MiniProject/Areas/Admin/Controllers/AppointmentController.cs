using HMS_DataAccessLayer.Repository;
using HMS_DataAccessLayer.Repository.GenericRepository;
using HMS_EntityLayer.Entities;
using HMS_EntityLayer.Static.Enums;
using HMS_EntityLayer.ViewModels;
using log4net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospitalManagementSystem_MiniProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AppointmentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private static readonly ILog _logger = LogManager.GetLogger(typeof(AppointmentController));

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
                var appointments = _unitOfWork.Appointments
                    .GetAll()
                    .Where(a => a.IsActive)
                    .AsQueryable();

                var doctorMap = GetDoctorMap();
                var patientMap = GetPatientMap();

                // SEARCH
                if (!string.IsNullOrEmpty(search))
                {
                    string lower = search.ToLower();
                    appointments = appointments.Where(a =>
                        a.Reason.ToLower().Contains(lower) ||
                        a.DepartmentId.ToString().ToLower().Contains(lower) ||
                        a.Status.ToString().ToLower().Contains(lower) ||
                        a.AppointmentDate.ToString().Contains(lower) ||
                        (patientMap.ContainsKey(a.PatientId) &&
                         patientMap[a.PatientId].ToLower().Contains(lower)) ||
                        (doctorMap.ContainsKey(a.DoctorId) &&
                         doctorMap[a.DoctorId].ToLower().Contains(lower))
                    );
                }
                if (departmentId.HasValue)
                    appointments = appointments.Where(a => a.DepartmentId == departmentId);

                if (status.HasValue)
                    appointments = appointments.Where(a => a.Status == status);

                if (fromDate.HasValue)
                    appointments = appointments.Where(a => a.AppointmentDate >= fromDate);

                if (toDate.HasValue)
                    appointments = appointments.Where(a => a.AppointmentDate <= toDate);
                SetCommonViewBags(
                    search,
                    departmentId,
                    status,
                    fromDate,
                    toDate,
                    doctorMap,
                    patientMap,
                    appointments.Count()
                );

                var paginatedList = await PaginatedList<Appointment>.CreateAsync(
                    appointments.OrderByDescending(a => a.CreatedOn), page, 5);

                return View(paginatedList);
            }
            catch (Exception ex)
            {
                LogError("Error loading appointments", ex);
                return NotFound(ex.Message);
            }
        }
        public ActionResult Details(int id)
        {
            try
            {
                if (id == 0) return NotFound();

                var appointment = _unitOfWork.Appointments.Get(a => a.AppointmentId == id);
                if (appointment == null) return NotFound();

                LoadDoctorPatientDropdowns();

                return View(appointment);
            }
            catch (Exception ex)
            {
                LogError("Error loading appointment details", ex);
                return NotFound(ex.Message);
            }
        }
        public ActionResult Create()
        {
            try
            {
                PopulateDropdowns();
                return View(new Appointment
                {
                    AppointmentDate = DateTime.Now,
                    DepartmentId = (DepartmentEnum)(-1)
                });
            }
            catch (Exception ex)
            {
                LogError("Error loading create appointment view", ex);
                return NotFound(ex.Message);
            }
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Create(Appointment appointment)
        {
            try
            {
                if (appointment == null || !ModelState.IsValid)
                {
                    PopulateDropdowns();
                    return View(appointment);
                }

                _unitOfWork.Appointments.Add(appointment);
                Save();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                LogError("Error creating appointment", ex);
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
                LogError("Error loading appointment edit view", ex);
                return NotFound(ex.Message);
            }
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Edit(Appointment appointment)
        {
            try
            {
                if (appointment == null || !ModelState.IsValid)
                {
                    PopulateDropdowns();
                    return View(appointment);
                }

                _unitOfWork.Appointments.Update(appointment);
                Save();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                LogError("Error updating appointment", ex);
                PopulateDropdowns();
                return NotFound();
            }
        }
        public IActionResult Delete(int id)
        {
            try
            {
                if (id == 0) return NotFound();

                var appointment = _unitOfWork.Appointments.Get(a => a.AppointmentId == id);
                if (appointment == null) return NotFound();

                LoadDoctorPatientDropdowns();

                return View(appointment);
            }
            catch (Exception ex)
            {
                LogError("Error loading delete appointment view", ex);
                return NotFound(ex.Message);
            }
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public IActionResult DeletePost(int id)
        {
            try
            {
                if (id == 0) return NotFound();

                var appointment = _unitOfWork.Appointments.Get(a => a.AppointmentId == id);
                if (appointment == null) return NotFound();

                _unitOfWork.Appointments.Remove(appointment);
                Save();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                LogError("Error deleting appointment", ex);
                return NotFound(ex.Message);
            }
        }

        private void Save() => _unitOfWork.saveChanges();

        private void LogError(string message, Exception ex)
        {
            _logger.Error(message, ex);
        }

        private Dictionary<Guid, string> GetDoctorMap() =>
            _unitOfWork.Doctors
                .GetAll()
                .ToDictionary(
                    d => d.DoctorId,
                    d => $"{d.FirstName} {d.LastName}"
                );

        private Dictionary<Guid, string> GetPatientMap() =>
            _unitOfWork.Patients
                .GetAll()
                .ToDictionary(
                    p => p.PatientId,
                    p => p.PatientName
                );

        private void SetCommonViewBags(
            string search,
            DepartmentEnum? department,
            AppointmentStatusEnum? status,
            DateTime? from,
            DateTime? to,
            object doctorMap,
            object patientMap,
            int count)
        {
            ViewBag.Search = search;
            ViewBag.FilterDepartment = department;
            ViewBag.FilterStatus = status;
            ViewBag.FromDate = from?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = to?.ToString("yyyy-MM-dd");
            ViewBag.CountAppointment = count;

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
        }

        private void LoadDoctorPatientDropdowns()
        {
            var doctors = _unitOfWork.Doctors.GetAll()
                .Select(d => new SelectListItem
                {
                    Value = d.DoctorId.ToString(),
                    Text = d.FirstName + " " + d.LastName
                }).ToList();

            var patients = _unitOfWork.Patients.GetAll()
                .Select(p => new SelectListItem
                {
                    Value = p.PatientId.ToString(),
                    Text = p.PatientName
                }).ToList();

            ViewBag.Doctors = doctors;
            ViewBag.Patients = patients;
            ViewBag.DoctorMap = doctors.ToDictionary(x => x.Value, x => x.Text);
            ViewBag.PatientMap = patients.ToDictionary(x => x.Value, x => x.Text);
        }

        private void PopulateDropdowns()
        {
            LoadDoctorPatientDropdowns();

            ViewBag.DoctorsFull = _unitOfWork.Doctors.GetAll()
                .Select(d => new
                {
                    Id = d.DoctorId.ToString(),
                    Name = d.FirstName + " " + d.LastName,
                    Department = (int)MapToDepartment(d.Specialty)
                }).ToList();

            ViewBag.Departments = Enum.GetValues(typeof(DepartmentEnum))
                .Cast<DepartmentEnum>()
                .Select(d => new SelectListItem { Value = ((int)d).ToString(), Text = d.ToString() })
                .ToList();
        }

        private DepartmentEnum MapToDepartment(string specialty)
        {
            if (string.IsNullOrWhiteSpace(specialty)) return DepartmentEnum.General;

            var s = specialty.ToLower();
            if (s.Contains("cardio")) return DepartmentEnum.Cardiology;
            if (s.Contains("neuro")) return DepartmentEnum.Neurology;
            if (s.Contains("ortho")) return DepartmentEnum.Orthopedics;
            if (s.Contains("pediat")) return DepartmentEnum.Pediatrics;

            return DepartmentEnum.General;
        }
    }
}
