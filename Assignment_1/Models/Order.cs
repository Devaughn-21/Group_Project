using System.ComponentModel.DataAnnotations;

namespace Assignment_1.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]

        public MenuItem MenuItem { get; set; }

        [Required]
        [Range(1, 10)]

        public int Quantity { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public decimal PricePerUnit { get; set; }

        public decimal TotalPrice => Quantity * PricePerUnit;
    }
}
