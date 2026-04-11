using Assignment_1.Models;
using Assignment_1.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Assignment_1.Pages.Products
{
    public class DetailsModel : PageModel
    {
        public Product Product { get; set; } = new();

        public IActionResult OnGet(int id)
        {
            var product = ProductRepository.GetById(id);
            if (product == null)
                return NotFound();

            Product = product;
            return Page();
        }
    }
}
