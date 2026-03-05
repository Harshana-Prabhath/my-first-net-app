using System.ComponentModel.DataAnnotations;

namespace my_first_app.DTO
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [StringLength(100, MinimumLength =8, ErrorMessage ="Password must contain at least 8 characters")]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; }
    }
}
