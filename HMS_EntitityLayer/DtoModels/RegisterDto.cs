using HMS_EntityLayer.Entities;
using HMS_EntityLayer.Static.Enums;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HMS_EntityLayer.DtoModels
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Username is required.")]
        [DisplayName("User Name")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9._]+$",
            ErrorMessage = "Username can only contain letters, numbers, dot (.), and underscore (_).")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DisplayName("Password")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{6,}$",
            ErrorMessage = "Password must contain at least one uppercase letter, one number, and one symbol.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm Password is required.")]
        [DisplayName("Confirm Password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required.")]
        [EnumDataType(typeof(UserRolesEnum))]
        public UserRolesEnum Role { get; set; } = UserRolesEnum.Patient;
    }
}
