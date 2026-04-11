using System.ComponentModel.DataAnnotations;

namespace Assignment_1.Models
{
    public class ProductOrder
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int ProductId { get; set; }

        [Range(1, 99)]
        public int Quantity { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;
    }
}
