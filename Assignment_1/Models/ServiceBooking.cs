using System.ComponentModel.DataAnnotations;

namespace Assignment_1.Models
{
    public class ServiceBooking
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int ServiceId { get; set; }

        [Required]
        [Display(Name = "Appointment Date")]
        public DateTime AppointmentDate { get; set; }

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;
    }
}
