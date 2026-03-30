using HMS_DataAccessLayer.Repository.GenericRepository;
using HMS_EntityLayer.DtoModels;
using HMS_EntityLayer.Entities;
using HMS_EntityLayer.Static.Enums;
using HMS_EntityLayer.ViewModels;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;


namespace HMS_WebApi.Controllers
{
    [Route("api/Admin/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private static readonly log4net.ILog _logger =
            log4net.LogManager.GetLogger(typeof(PatientController));

        public PatientController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("GetAllPatients")]
        public async Task<IActionResult> GetAllPatients([FromQuery] string gender = "", [FromQuery] string search = "" , int pageNumber = 1)
        {
            try
            {
                var patients = _unitOfWork.Patients
                    .GetAll()
                    .Where(p => p.IsActive)
                    .OrderByDescending(o => o.CreatedOn)
                    .AsQueryable();

                int totalPatientCount = patients.Count();

                if (!string.IsNullOrEmpty(search))
                    patients = patients.Where(p => p.PatientName.Contains(search));

                if (!string.IsNullOrEmpty(gender))
                    patients = patients.Where(p => p.Gender == gender);

                IEnumerable<Patient> paginatedPatientList = await PaginatedList<Patient>.CreateAsync(patients, pageNumber, 10);

                return Ok(new
                {
                    paginatedPatientList,
                    totalPatientCount
                });
            }
            catch (Exception ex)
            {
                LogError("Error loading patients", ex);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("GetPatientById/{id}")]
        public IActionResult GetPatientById(Guid id)
        {
            try
            {
                Patient patient = GetPatientByIdInternal(id);
                if (patient == null)
                    return NotFound("Patient not found.");

                return Ok(patient);
            }
            catch (Exception ex)
            {
                LogError("Error loading patient", ex);
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("GetPatientByUserId/{userId}")]
        public IActionResult GetPatientByUserId(Guid userId)
        {
            try
            {
                Patient patient = _unitOfWork.Patients.Get(i => i.UserId == userId);
                if (patient == null)
                    return NotFound("Patient not found.");

                return Ok(patient);
            }
            catch (Exception ex)
            {
                LogError("Error loading patient", ex);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("CreatePatient")]
        public IActionResult CreatePatient([FromBody] CreatePatientDto dto)// Patient patient
        {
            try
            {
                //if (patient == null || !ModelState.IsValid)
                //    return BadRequest(ModelState);

                //patient.PatientId = Guid.NewGuid();
                //patient.CreatedOn = DateTime.UtcNow;

                //_unitOfWork.Patients.Add(patient);
                //_unitOfWork.saveChanges();

                //return CreatedAtAction(nameof(GetPatientById),
                //    new { id = patient.PatientId }, patient);
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var patient = new Patient
                {
                    PatientId = Guid.NewGuid(),
                    UserId = dto.UserId,
                    PatientName = dto.PatientName,
                    DateOfBirth = dto.DateOfBirth,
                    Gender = dto.Gender,
                    Address = dto.Address,
                    PhoneNumber = dto.PhoneNumber,
                    IsInsured = dto.IsInsured,
                    Email = dto.Email,
                    CreatedOn = DateTime.UtcNow,
                    IsActive = true
                };

                _unitOfWork.Patients.Add(patient);
                _unitOfWork.saveChanges();

                return CreatedAtAction(nameof(GetPatientById), new { id = patient.PatientId }, patient);
            }
            catch (Exception ex)
            {
                LogError("Error creating patient", ex);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("UpdatePatient/{id}")]
        public IActionResult UpdatePatient(Guid id, [FromBody] Patient model)
        {
            try
            {
                var existing = GetPatientByIdInternal(id);
                if (existing == null)
                    return NotFound("Patient not found.");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                existing.PatientName = model.PatientName;
                existing.Gender = model.Gender;
                existing.PhoneNumber = model.PhoneNumber;
                existing.Email = model.Email;
                existing.Address = model.Address;
                existing.IsActive = model.IsActive;

                _unitOfWork.Patients.Update(existing);
                _unitOfWork.saveChanges();

                return Ok(existing);
            }
            catch (Exception ex)
            {
                LogError("Error updating patient", ex);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("DeletePatientById/{id}")]
        public IActionResult DeletePatientById(Guid id)
        {
            try
            {
                Patient patient = GetPatientByIdInternal(id);
                if (patient == null)
                    return NotFound("Patient not found.");

                // Soft delete patient
                patient.IsActive = false;
                _unitOfWork.Patients.Update(patient);

                // Also soft delete user
                var user = _unitOfWork.Users.Get(u => u.UserId == patient.UserId);
                if (user != null)
                {
                    user.IsActive = false;
                    _unitOfWork.Users.Update(user);
                }

                _unitOfWork.saveChanges();
                return Ok("Patient deactivated successfully.");
            }
            catch (Exception ex)
            {
                LogError("Error deleting patient", ex);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("GetPendingPatientsData")]
        public IActionResult GetPendingPatientsData()
        {
            try
            {
                IEnumerable<User> usersWhoArePatient = _unitOfWork.Users
                    .GetAll()
                    .Where(a => a.IsActive && a.Role == UserRolesEnum.Patient)
                    .ToList();

                var exsistingPatientUserIds = _unitOfWork.Patients
                        .GetAll()
                        .Where(a => a.IsActive)
                        .Select(id => id.UserId)
                        .ToList();
                IEnumerable<User> pendingList = usersWhoArePatient
                    .Where(u => !exsistingPatientUserIds.Contains(u.UserId))
                    .ToList();

                int pendingCount = pendingList.Count();

                return Ok(new
                {
                    pendingList,
                    pendingCount
                });
            }
            catch(Exception ex)
            {
                LogError("Error getting pending patient list" , ex);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("GetPatientsByDoctorId/{userId}")]
        public async  Task<IActionResult> GetPatientsByDoctorId([FromRoute] Guid userId, string gender = "", string search = "", int pageNumber = 1)
        {
            try
            {
                Doctor doctorObj = _unitOfWork.Doctors.Get(g => g.UserId == userId);
                if (doctorObj == null) return NotFound("Doctor Object not Found");
                Guid doctorId = doctorObj.DoctorId;
                if (doctorId == Guid.Empty) return NotFound("Doctor not found.");

                var appointmentList = _unitOfWork.Appointments
                    .GetAll()
                    .Where(a => a.DoctorId == doctorId)
                    .Select(s => s.PatientId)
                    .Distinct()
                    .ToList();

                IEnumerable<Patient> patients = _unitOfWork.Patients
                    .GetAll()
                    .Where(a => appointmentList.Contains(a.PatientId) && a.IsActive)
                    .OrderByDescending(a => a.CreatedOn)
                    .ToList();
                int totalPatientCount = patients.Count();

                if (!string.IsNullOrEmpty(search))
                    patients = patients.Where(p => p.PatientName.Contains(search));

                if (!string.IsNullOrEmpty(gender))
                    patients = patients.Where(p => p.Gender == gender);

                IEnumerable<Patient> paginatedPatientList = await PaginatedList<Patient>.CreateAsync(patients, pageNumber, 10);
                return Ok(new
                {
                    paginatedPatientList,
                    totalPatientCount
                });

            }
            catch(Exception ex)
            {
                LogError("Error loading patients by Dcotor", ex);
                return StatusCode(500, ex.Message);
            }
        }

        private Patient GetPatientByIdInternal(Guid id)
        {
            if (id == Guid.Empty) return null;
            return _unitOfWork.Patients.Get(p => p.PatientId == id);
        }

        private void LogError(string message, Exception ex)
        {
            _logger.Error(message, ex);
        }
    }
}
