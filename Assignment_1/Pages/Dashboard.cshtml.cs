using Assignment_1.Models;
using Assignment_1.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Assignment_1.Pages
{
    public class DashboardModel : PageModel
    {
        public string CustomerName { get; set; } = string.Empty;
        public List<ProductOrder> Orders { get; set; } = new();
        public List<ServiceBooking> Bookings { get; set; } = new();
        public Dictionary<int, string> ProductNames { get; set; } = new();
        public Dictionary<int, string> ServiceNames { get; set; } = new();

        public IActionResult OnGet()
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
                return RedirectToPage("/Login");

            CustomerName = HttpContext.Session.GetString("CustomerName") ?? "Customer";
            Orders = OrderRepository.GetByCustomerId(customerId.Value);
            Bookings = BookingRepository.GetByCustomerId(customerId.Value);

            ProductNames = ProductRepository.GetAll().ToDictionary(p => p.Id, p => p.Name);
            ServiceNames = ServiceRepository.GetAll().ToDictionary(s => s.Id, s => s.Name);

            return Page();
        }

        public IActionResult OnPostLogout()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Login");
        }
    }
}
