using Assignment_1.Models;
using Assignment_1.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Assignment_1.Pages.Services
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Service Service { get; set; } = new();

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            ServiceRepository.Add(Service);
            TempData["SuccessMessage"] = $"Service \"{Service.Name}\" was added successfully.";
            return RedirectToPage("Index");
        }
    }
}
