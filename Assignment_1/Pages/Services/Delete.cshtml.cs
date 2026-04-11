using Assignment_1.Models;
using Assignment_1.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Assignment_1.Pages.Services
{
    public class DeleteModel : PageModel
    {
        [BindProperty]
        public Service Service { get; set; } = new();

        public IActionResult OnGet(int id)
        {
            var service = ServiceRepository.GetById(id);
            if (service == null)
                return NotFound();

            Service = service;
            return Page();
        }

        public IActionResult OnPost()
        {
            var service = ServiceRepository.GetById(Service.Id);
            var name = service?.Name ?? "Service";

            ServiceRepository.Delete(Service.Id);
            TempData["SuccessMessage"] = $"\"{name}\" was deleted successfully.";
            return RedirectToPage("Index");
        }
    }
}
