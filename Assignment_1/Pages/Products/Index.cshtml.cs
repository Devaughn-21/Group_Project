using Assignment_1.Models;
using Assignment_1.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Assignment_1.Pages.Products
{
    public class IndexModel : PageModel
    {
        public List<Product> Products { get; set; } = new();
        public string CategoryFilter { get; set; } = string.Empty;

        public void OnGet(string categoryFilter = "")
        {
            CategoryFilter = categoryFilter;

            if (!string.IsNullOrEmpty(categoryFilter) && Enum.TryParse<ProductCategory>(categoryFilter, out var cat))
                Products = ProductRepository.GetByCategory(cat);
            else
                Products = ProductRepository.GetAll();
        }
    }
}
