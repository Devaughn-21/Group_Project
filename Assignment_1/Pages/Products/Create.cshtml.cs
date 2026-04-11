using Assignment_1.Models;
using Assignment_1.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Assignment_1.Pages.Products
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Product Product { get; set; } = new();

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            ProductRepository.Add(Product);
            TempData["SuccessMessage"] = $"Product \"{Product.Name}\" was added successfully.";
            return RedirectToPage("Index");
        }
    }
}
