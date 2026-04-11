using Assignment_1.Models;
using Assignment_1.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Assignment_1.Pages.Services
{
    public class IndexModel : PageModel
    {
        public List<Service> Services { get; set; } = new();
        public string CategoryFilter { get; set; } = string.Empty;

        public void OnGet(string categoryFilter = "")
        {
            CategoryFilter = categoryFilter;

            if (!string.IsNullOrEmpty(categoryFilter) && Enum.TryParse<ServiceCategory>(categoryFilter, out var cat))
                Services = ServiceRepository.GetByCategory(cat);
            else
                Services = ServiceRepository.GetAll();
        }
    }
}
