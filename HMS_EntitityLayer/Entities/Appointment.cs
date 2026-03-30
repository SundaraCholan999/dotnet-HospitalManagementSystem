using HMS_EntityLayer.Static.Enums;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HMS_EntityLayer.Entities
{
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }

        [Required(ErrorMessage = "PatientId is required.")]
        [ForeignKey("Patient")]
        public Guid PatientId { get; set; }

        [Required(ErrorMessage = "DoctorId is required.")]
        [ForeignKey("Doctor")]
        public Guid DoctorId { get; set; }

        [Required(ErrorMessage = "Department is required.")]
        [DisplayName("Department")]
        [EnumDataType(typeof(DepartmentEnum), ErrorMessage = "Invalid department selected.")]
        public DepartmentEnum DepartmentId { get; set; } = DepartmentEnum.General;

        [Required(ErrorMessage = "Appointment date is required.")]
        [DisplayName("Appointment Date")]
        [DataType(DataType.DateTime)]
        [CustomValidation(typeof(Appointment), nameof(ValidateAppointmentDate))]
        public DateTime AppointmentDate { get; set; }

        [Required(ErrorMessage = "Reason is required.")]
        [StringLength(250, ErrorMessage = "Reason cannot exceed 250 characters.")]
        public string Reason { get; set; } = string.Empty;

        [Required(ErrorMessage = "Status is required.")]
        [EnumDataType(typeof(AppointmentStatusEnum))]
        public AppointmentStatusEnum Status { get; set; } = AppointmentStatusEnum.Scheduled;

        [Required]
        [DisplayName("Created On")]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        [Required]
        [DisplayName("Is Active")]
        public bool IsActive { get; set; } = true;

        public static ValidationResult? ValidateAppointmentDate(DateTime date, ValidationContext context)
        {
            if (date < DateTime.UtcNow.AddMinutes(-1))
                return new ValidationResult("Appointment date cannot be in the past.");

            // Optional rule: Prevent scheduling too far in advance
            if (date > DateTime.UtcNow.AddMonths(2))
                return new ValidationResult("Appointment date cannot be more than 2 months in the future.");

            return ValidationResult.Success;
        }
    }
}
