using System.ComponentModel.DataAnnotations;

namespace jwt_practice.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        public string? UserName { get; set; }
        [Required]  
        public string? Email { get; set; }
        [Required]
        public string? Password { get; set; }
        public string? Role { get; set; } // Optional role field for user roles
    }
}
