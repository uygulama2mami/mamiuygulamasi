using System.ComponentModel.DataAnnotations;

namespace MuhammedAy1577.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        [Required]
        public int Stock { get; set; }
        
        public string? ImagePath { get; set; }
    }
}
