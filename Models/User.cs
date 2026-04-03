using System.ComponentModel.DataAnnotations;

namespace MuhammedAy1577.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;
        
        [Required]
        public string Password { get; set; } = string.Empty;
        
        public bool IsAdmin { get; set; } = false;
    }
}
