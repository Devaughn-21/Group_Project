using Assignment_1.Models;
using Assignment_1.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Assignment_1.Pages.Products
{
    public class DeleteModel : PageModel
    {
        [BindProperty]
        public Product Product { get; set; } = new();

        public IActionResult OnGet(int id)
        {
            var product = ProductRepository.GetById(id);
            if (product == null)
                return NotFound();

            Product = product;
            return Page();
        }

        public IActionResult OnPost()
        {
            var product = ProductRepository.GetById(Product.Id);
            var name = product?.Name ?? "Product";

            ProductRepository.Delete(Product.Id);
            TempData["SuccessMessage"] = $"\"{name}\" was deleted successfully.";
            return RedirectToPage("Index");
        }
    }
}
