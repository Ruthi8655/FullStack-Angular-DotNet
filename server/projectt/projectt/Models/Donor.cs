using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace projectt.Models
{
    public class Donor
    {
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;


        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }
        public string? LogoURL { get; set; }
    }
}
