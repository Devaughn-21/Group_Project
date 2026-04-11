using System.ComponentModel.DataAnnotations;

namespace Assignment_1.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Product Name")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 9999.99, ErrorMessage = "Price must be between $0.01 and $9999.99")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Required]
        public ProductCategory Category { get; set; }

        [Range(0, 9999, ErrorMessage = "Stock must be between 0 and 9999")]
        [Display(Name = "Stock Quantity")]
        public int StockQuantity { get; set; }
    }
}
