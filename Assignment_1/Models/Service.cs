using System.ComponentModel.DataAnnotations;

namespace Assignment_1.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Service Name")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 9999.99, ErrorMessage = "Price must be between $0.01 and $9999.99")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Required]
        [Range(0.5, 24.0, ErrorMessage = "Duration must be between 0.5 and 24 hours")]
        [Display(Name = "Duration (hours)")]
        public decimal DurationHours { get; set; }

        [Required]
        public ServiceCategory Category { get; set; }
    }
}
