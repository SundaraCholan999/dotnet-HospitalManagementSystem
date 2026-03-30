using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HMS_EntityLayer.Entities
{
    public class Patient
    {
        [Key]
        public Guid PatientId { get; set; } = Guid.NewGuid();

        [Required]
        [ForeignKey("User")]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "Patient name is required.")]
        [DisplayName("Full Name")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2–100 characters.")]
        public string PatientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required.")]
        [DisplayName("Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        [StringLength(20)]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Address must be between 5–200 characters.")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [DisplayName("Contact Number")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        [StringLength(15, MinimumLength = 8)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [DisplayName("Health Insurance")]
        public bool IsInsured { get; set; } = false;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email is not valid - Karthi.")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        [Required]
        public bool IsActive { get; set; } = true;
    }
}
