using HMS_DataAccessLayer.Repository.GenericRepository;
using HMS_EntityLayer.DtoModels;
using HMS_EntityLayer.Entities;
using HMS_EntityLayer.Static.Enums;
using log4net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HMS_WebApi.Controllers
{
    [ApiController]
    [Route("api/admin/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private static readonly ILog _logger = LogManager.GetLogger(typeof(AppointmentsController));

        public AppointmentsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("GetAllAppointments")]
        public IActionResult GetAllAppointments(
            string? search = "",
            DepartmentEnum? departmentId = null,
            AppointmentStatusEnum? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int page = 1,
            int pageSize = 10)
        {
            try
            {
                var query = _unitOfWork.Appointments
                    .GetAll()
                    .Where(a => a.IsActive)
                    .AsQueryable();

                var doctorMap = GetDoctorMap();
                var patientMap = GetPatientMap();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    string lower = search.ToLower();
                    query = query.Where(a =>
                        a.Reason.ToLower().Contains(lower) ||
                        a.Status.ToString().ToLower().Contains(lower) ||
                        (doctorMap.ContainsKey(a.DoctorId) && doctorMap[a.DoctorId].ToLower().Contains(lower)) ||
                        (patientMap.ContainsKey(a.PatientId) && patientMap[a.PatientId].ToLower().Contains(lower))
                    );
                }

                if (departmentId.HasValue)
                    query = query.Where(a => a.DepartmentId == departmentId);

                if (status.HasValue)
                    query = query.Where(a => a.Status == status);

                if (fromDate.HasValue)
                    query = query.Where(a => a.AppointmentDate >= fromDate);

                if (toDate.HasValue)
                    query = query.Where(a => a.AppointmentDate <= toDate);

                // Pagination
                var total = query.Count();
                //var results = query
                //    .OrderByDescending(a => a.CreatedOn)
                //    .Skip((page - 1) * pageSize)
                //    .Take(pageSize)
                //    .ToList();
                IEnumerable<AppointmentListDto> results = query
                    .OrderByDescending(a => a.CreatedOn)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(a => new AppointmentListDto
                    {
                        AppointmentId = a.AppointmentId,

                        PatientId = a.PatientId,
                        PatientName = patientMap.ContainsKey(a.PatientId)
                            ? patientMap[a.PatientId]
                            : "Unknown",

                        DoctorId = a.DoctorId,
                        DoctorName = doctorMap.ContainsKey(a.DoctorId)
                            ? doctorMap[a.DoctorId]
                            : "Unknown",

                        DepartmentId = a.DepartmentId,
                        AppointmentDate = a.AppointmentDate,
                        Reason = a.Reason,
                        Status = a.Status
                    })
                    .ToList();

                return Ok(new
                {
                    totalCount = total,
                    page,
                    pageSize,
                    data = results
                });
            }
            catch (Exception ex)
            {
                _logger.Error("Error loading appointments", ex);
                return StatusCode(500, new { message = "Server error occurred" });
            }
        }

        [HttpGet("GetAppointmentById/{id}")]
        public IActionResult GetAppointmentById(int id)
        {
            try
            {
                Appointment appointment = _unitOfWork.Appointments.Get(a => a.AppointmentId == id);

                if (appointment == null)
                    return NotFound(new { message = "Appointment not found" });

                return Ok(appointment);
            }
            catch (Exception ex)
            {
                _logger.Error("Error loading appointment", ex);
                return StatusCode(500, new { message = "Server error occurred" });
            }
        }

        [HttpGet("GetAppointmentDetailsById/{id}")]
        public IActionResult GetAppointmentDetailsById(int id)
        {
            try
            {
                Appointment appointmentObj = _unitOfWork.Appointments.Get(a => a.AppointmentId == id);
                if (appointmentObj == null)
                    return NotFound(new { message = "Appointment not found" });

                var doctorMap = GetDoctorMap();
                var patientMap = GetPatientMap();

                AppointmentListDto appointmentDeatils = new AppointmentListDto
                {
                    AppointmentId = appointmentObj.AppointmentId,

                    PatientId = appointmentObj.PatientId,
                    PatientName = patientMap.ContainsKey(appointmentObj.PatientId)
                            ? patientMap[appointmentObj.PatientId]
                            : "Unknown",

                    DoctorId = appointmentObj.DoctorId,
                    DoctorName = doctorMap.ContainsKey(appointmentObj.DoctorId)
                            ? doctorMap[appointmentObj.DoctorId]
                            : "Unknown",

                    DepartmentId = appointmentObj.DepartmentId,
                    AppointmentDate = appointmentObj.AppointmentDate,
                    Reason = appointmentObj.Reason,
                    Status = appointmentObj.Status
                };

                return Ok(appointmentDeatils);
            }
            catch(Exception ex)
            {
                _logger.Error("Error loading appointment", ex);
                return StatusCode(500, new { message = "Server error occurred" });
            }
        }

        [HttpPost("CreateAppointment")]
        public IActionResult CreateAppointment([FromBody] CreateAppointmentDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var appointment = new Appointment
                {
                    PatientId = dto.PatientId,
                    DoctorId = dto.DoctorId,
                    DepartmentId = dto.DepartmentId,
                    AppointmentDate = dto.AppointmentDate,
                    Reason = dto.Reason,
                    Status = dto.Status,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                };

                _unitOfWork.Appointments.Add(appointment);
                _unitOfWork.saveChanges();

                return Ok(new CreateAppointmentResponseDto
                {
                    AppointmentId = appointment.AppointmentId,
                    Message = "Appointment created successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.Error("Error creating appointment", ex);
                return StatusCode(500, "Server error");
            }
        }


        [HttpPut("UpdateAppointment/{id}")]
        public IActionResult UpdateAppointment(int id, [FromBody] Appointment appointment)
        {
            try
            {
                var existing = _unitOfWork.Appointments.Get(a => a.AppointmentId == id);

                if (existing == null)
                    return NotFound(new { message = "Appointment not found" });

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Copy incoming values
                existing.Reason = appointment.Reason;
                existing.AppointmentDate = appointment.AppointmentDate;
                existing.Status = appointment.Status;
                existing.DepartmentId = appointment.DepartmentId;
                existing.DoctorId = appointment.DoctorId;
                existing.PatientId = appointment.PatientId;

                _unitOfWork.Appointments.Update(existing);
                _unitOfWork.saveChanges();

                return Ok(new { message = "Appointment updated" });
            }
            catch (Exception ex)
            {
                _logger.Error("Error updating appointment", ex);
                return StatusCode(500);
            }
        }

        [HttpDelete("DeleteAppointment/{id}")]
        public IActionResult DeleteAppointment(int id)
        {
            try
            {
                var appointment = _unitOfWork.Appointments.Get(a => a.AppointmentId == id);

                if (appointment == null)
                    return NotFound(new { message = "Appointment not found" });

                appointment.IsActive = false;
                _unitOfWork.Appointments.Update(appointment); 
                _unitOfWork.saveChanges();

                return Ok(new { message = "Appointment deleted" });
            }
            catch (Exception ex)
            {
                _logger.Error("Error deleting appointment", ex);
                return StatusCode(500);
            }
        }

        [HttpGet("GetDoctorsList")]
        public IActionResult GetDoctorsList()
        {
            var doctors = _unitOfWork.Doctors
                .GetAll()
                .Select(d => new
                {
                    id = d.DoctorId,
                    name = $"{d.FirstName} {d.LastName}",
                    specialty = d.Specialty
                })
                .ToList();

            return Ok(doctors);
        }

        [HttpGet("GetPatientsList")]
        public IActionResult GetPatientsList()
        {
            var patients = _unitOfWork.Patients
                .GetAll()
                .Select(p => new
                {
                    id = p.PatientId,
                    name = p.PatientName
                });

            return Ok(patients);
        }

        [HttpGet("getAppointmentsByDoctorId/{userId}")]
        public IActionResult getAppointmentsByDoctorId(
            [FromRoute] Guid userId,
            string? search = "",
            DepartmentEnum? departmentId = null,
            AppointmentStatusEnum? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int page = 1,
            int pageSize = 10)
        {
            try
            {
                var doctorObj = _unitOfWork.Doctors
                    .GetAll()
                    .FirstOrDefault(d => d.IsActive && d.UserId == userId);

                if (doctorObj == null)
                    return NotFound("Doctor not found");

                var doctorId = doctorObj.DoctorId;

                var query = _unitOfWork.Appointments
                    .GetAll()
                    .Where(a => a.IsActive && a.DoctorId == doctorId)
                    .AsQueryable();

                var doctorMap = GetDoctorMap();
                var patientMap = GetPatientMap();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var lower = search.ToLower();
                    query = query.Where(a =>
                        a.Reason.ToLower().Contains(lower) ||
                        a.Status.ToString().ToLower().Contains(lower) ||
                        a.DepartmentId.ToString().ToLower().Contains(lower) ||
                        (patientMap.ContainsKey(a.PatientId) && patientMap[a.PatientId].ToLower().Contains(lower))
                    );
                }

                if (departmentId.HasValue)
                    query = query.Where(a => a.DepartmentId == departmentId);

                if (status.HasValue)
                    query = query.Where(a => a.Status == status);

                if (fromDate.HasValue)
                    query = query.Where(a => a.AppointmentDate >= fromDate.Value);

                if (toDate.HasValue)
                    query = query.Where(a => a.AppointmentDate <= toDate.Value);

                var total = query.Count();

                var results = query
                    .OrderByDescending(a => a.CreatedOn)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(a => new AppointmentListDto
                    {
                        AppointmentId = a.AppointmentId,

                        PatientId = a.PatientId,
                        PatientName = patientMap.ContainsKey(a.PatientId)
                            ? patientMap[a.PatientId]
                            : "Unknown",

                        DoctorId = a.DoctorId,
                        DoctorName = doctorMap.ContainsKey(a.DoctorId)
                            ? doctorMap[a.DoctorId]
                            : "Unknown",

                        DepartmentId = a.DepartmentId,
                        AppointmentDate = a.AppointmentDate,
                        Reason = a.Reason,
                        Status = a.Status
                    })
                    .ToList();

                return Ok(new
                {
                    totalCount = total,
                    page,
                    pageSize,
                    data = results
                });
            }
            catch (Exception ex)
            {
                _logger.Error("Error fetching doctor appointments", ex);
                return StatusCode(500, new { message = "Server error occurred" });
            }
        }


        [HttpGet("getAppointmentsByPatientId/{userId}")]
        public IActionResult getAppointmentsByPatientId(
            [FromRoute] Guid userId,
            string? search = "",
            DepartmentEnum? departmentId = null,
            AppointmentStatusEnum? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int page = 1,
            int pageSize = 10)
        {
            try
            {
                var patientObj = _unitOfWork.Patients
                    .GetAll()
                    .FirstOrDefault(p => p.IsActive && p.UserId == userId);

                if (patientObj == null)
                    return NotFound("Patient not found");

                var patientId = patientObj.PatientId;

                var query = _unitOfWork.Appointments
                    .GetAll()
                    .Where(a => a.IsActive && a.PatientId == patientId)
                    .AsQueryable();

                var doctorMap = GetDoctorMap();
                var patientMap = GetPatientMap();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var lower = search.ToLower();
                    query = query.Where(a =>
                        a.Reason.ToLower().Contains(lower) ||
                        a.Status.ToString().ToLower().Contains(lower) ||
                        a.DepartmentId.ToString().ToLower().Contains(lower) ||
                        (doctorMap.ContainsKey(a.DoctorId) && doctorMap[a.DoctorId].ToLower().Contains(lower))
                    );
                }

                if (departmentId.HasValue)
                    query = query.Where(a => a.DepartmentId == departmentId);

                if (status.HasValue)
                    query = query.Where(a => a.Status == status);

                if (fromDate.HasValue)
                    query = query.Where(a => a.AppointmentDate >= fromDate.Value);

                if (toDate.HasValue)
                    query = query.Where(a => a.AppointmentDate <= toDate.Value);

                var total = query.Count();

                var results = query
                    .OrderByDescending(a => a.CreatedOn)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(a => new AppointmentListDto
                    {
                        AppointmentId = a.AppointmentId,

                        PatientId = a.PatientId,
                        PatientName = patientMap.ContainsKey(a.PatientId)
                            ? patientMap[a.PatientId]
                            : "Unknown",

                        DoctorId = a.DoctorId,
                        DoctorName = doctorMap.ContainsKey(a.DoctorId)
                            ? doctorMap[a.DoctorId]
                            : "Unknown",

                        DepartmentId = a.DepartmentId,
                        AppointmentDate = a.AppointmentDate,
                        Reason = a.Reason,
                        Status = a.Status
                    })
                    .ToList();

                return Ok(new
                {
                    totalCount = total,
                    page,
                    pageSize,
                    data = results
                });
            }
            catch (Exception ex)
            {
                _logger.Error("Error fetching patient appointments", ex);
                return StatusCode(500, new { message = "Server error occurred" });
            }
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
    }
    

}
