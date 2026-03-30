using HMS_EntityLayer.Static.Enums;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HMS_EntityLayer.Entities
{
    public class User
    {
        [Key]
        public Guid UserId { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Username is required.")]
        [DisplayName("Username")]
        [StringLength(50, MinimumLength = 3,
            ErrorMessage = "Username must be between 3–50 characters.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password hash is required.")]
        [DisplayName("Password Hash")]
        [StringLength(500, ErrorMessage = "Password hash is too long.")]
        public string PasswordHash { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required.")]
        [DisplayName("User Role")]
        public UserRolesEnum Role { get; set; } = UserRolesEnum.Patient;

        [Required]
        [DisplayName("Created On")]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        [Required]
        [DisplayName("Is Active")]
        public bool IsActive { get; set; } = true;
    }
}
