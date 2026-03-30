using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HMS_EntityLayer.DtoModels
{
    public class UserDto
    {
        [Required(ErrorMessage = "Username is required.")]
        [DisplayName("User Name")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9._]+$",
            ErrorMessage = "Username can only contain letters, numbers, dot (.) and underscore (_).")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
