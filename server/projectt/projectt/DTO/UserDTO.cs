using System.ComponentModel.DataAnnotations;

namespace projectt.DTO
{
    public class UserDTO
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public string? Phone { get; set; }

        [Required]
        public string Role { get; set; } = "User";

        public string Token { get; set; } // השדה החדש
    }
}
