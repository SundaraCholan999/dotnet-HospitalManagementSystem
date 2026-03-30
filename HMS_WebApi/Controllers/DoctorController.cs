using HMS_DataAccessLayer.Repository.GenericRepository;
using HMS_EntityLayer.Entities;
using HMS_EntityLayer.Static.Enums;
using HMS_EntityLayer.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HMS_WebApi.Controllers
{
    [Route("api/Admin/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(PatientController));

        public DoctorsController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        [HttpGet("GetAllDoctors")]
        public async Task<IActionResult> GetAllDoctors([FromQuery] string department = "" , string search = "" , int pageNumber = 1 )
        {
            try
            {
                IEnumerable<Doctor> doctors = _uow.Doctors
                    .GetAll()
                    .Where(p => p.IsActive)
                    .OrderByDescending(o => o.CreatedOn)
                    .AsQueryable();

                int totalDoctorCount = doctors.Count();
                if (!string.IsNullOrEmpty(search))
                    doctors = doctors.Where(p => p.FirstName.Contains(search) || p.LastName.Contains(search));
                if (!string.IsNullOrEmpty(department))
                    doctors = doctors.Where(p => p.Specialty.Contains(department));

                IEnumerable<Doctor> paginatedDoctorList = await PaginatedList<Doctor>.CreateAsync(doctors, pageNumber, 10);

                return Ok(new
                {
                    paginatedDoctorList,
                    totalDoctorCount

                });
            }
            catch(Exception ex)
            {
                LogError("Error loading doctors ", ex);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("GetDoctorById/{id}")]
        public IActionResult GetDoctorById(Guid id)
        {
            try
            {
                Doctor doctor = _uow.Doctors.Get(d => d.DoctorId == id);

                if (doctor == null)
                    return NotFound(new { message = "Doctor not found." });

                return Ok(doctor);
            }
            catch(Exception ex)
            {
                _logger.Error("Error fetching Doctor by Doctor ID");
                return StatusCode(500);
            }
        }

        [HttpPost("CreateDoctor")]
        public IActionResult CreateDoctor([FromBody] Doctor model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                model.DoctorId = Guid.NewGuid();
                model.CreatedOn = DateTime.UtcNow;
                model.IsActive = true;

                _uow.Doctors.Add(model);
                _uow.saveChanges();

                return CreatedAtAction(nameof(GetDoctorById), new { id = model.DoctorId }, model);
            }
            catch (Exception ex)
            {
                LogError("Error Creating new Doctor" , ex);
                return StatusCode(500, ex.Message);

            }
        }

        [HttpPut("UpdateDoctor/{id}")]
        public IActionResult UpdateDoctor(Guid id, [FromBody] Doctor model)
        {
            var existing = _uow.Doctors.Get(d => d.DoctorId == id);

            if (existing == null)
                return NotFound(new { message = "Doctor not found." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            existing.FirstName = model.FirstName;
            existing.LastName = model.LastName;
            existing.Specialty = model.Specialty;
            existing.Email = model.Email;
            existing.PhoneNumber = model.PhoneNumber;
            existing.IsActive = model.IsActive;

            _uow.Doctors.Update(existing);
            _uow.saveChanges();

            return Ok(existing);
        }

        [HttpDelete("DeleteDoctor/{id}")]
        public IActionResult DeleteDoctor(Guid id)
        {
            var doctor = _uow.Doctors.Get(d => d.DoctorId == id);

            if (doctor == null)
                return NotFound(new { message = "Doctor not found." });

            // Soft delete
            doctor.IsActive = false;

            _uow.Doctors.Update(doctor);
            _uow.saveChanges();

            return Ok(new { message = "Doctor deactivated successfully." });
        }

        [HttpGet("GetDoctorByUserId/{userId}")]
        public IActionResult GetDoctorByUserId([FromRoute] Guid userId)
        {
            try
            {
                Doctor doctorObj = _uow.Doctors.Get(i => i.UserId == userId);
                if (doctorObj == null) return NotFound(new { message = "Doctor not found" });
                return Ok(doctorObj);
            }
            catch
            {
                _logger.Error("Error fetching Doctor by User ID");
                return StatusCode(500);
            }
        }

        [HttpGet("GetPendingDoctorsData")]
        public IActionResult GetPendingDoctorsData() 
        {
            try
            {
                IEnumerable<User> usersWhoAreDoctors = _uow.Users
                    .GetAll()
                    .Where(a => a.IsActive && a.Role == UserRolesEnum.Doctor)
                    .ToList();

                var exsistingDoctorsUserIds = _uow.Doctors
                        .GetAll()
                        .Where(a => a.IsActive)
                        .Select(id => id.UserId)
                        .ToList();
                IEnumerable<User> pendingList = usersWhoAreDoctors
                    .Where(u => !exsistingDoctorsUserIds.Contains(u.UserId))
                    .ToList();

                int pendingCount = pendingList.Count();

                return Ok(new
                {
                    pendingList,
                    pendingCount
                });
            }
            catch (Exception ex)
            {
                LogError("Error getting pending patient list", ex);
                return StatusCode(500, ex.Message);
            }
        }

        private void LogError(string message, Exception ex)
        {
            _logger.Error(message, ex);
        }
    }
}
