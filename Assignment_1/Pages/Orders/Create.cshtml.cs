using Assignment_1.Models;
using Assignment_1.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Assignment_1.Pages.Orders
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Order Order { get; set; } = new();
        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            Order.PricePerUnit = Order.MenuItem switch
            {
                MenuItem.MangoSlushie => 5.00m,
                MenuItem.StrawberrySmoothie => 6.00m,
                MenuItem.LemonTea => 4.00m,
                MenuItem.PineappleSlushie => 5.50m,
                _ => 0m
            };

            OrderRepository.AddOrder(Order);
            return RedirectToPage("Index");
        }
    }
}
