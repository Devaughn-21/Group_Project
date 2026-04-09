using Assignment_1.Models;
using Assignment_1.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Assignment_1.Pages.Orders
{
    public class IndexModel : PageModel
    {
        public List<Order> Orders { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public MenuItem? FilterMenuItem { get; set; }
        public void OnGet()
        {
            Orders = OrderRepository.GetAllOrders()
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            if (FilterMenuItem.HasValue)
            {
                Orders = Orders
                    .Where(o => o.MenuItem == FilterMenuItem.Value)
                    .ToList();
            }
        }
    }
}
