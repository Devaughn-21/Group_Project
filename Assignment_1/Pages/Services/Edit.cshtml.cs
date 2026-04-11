using Assignment_1.Models;
using Assignment_1.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Assignment_1.Pages.Services
{
    public class EditModel : PageModel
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
            if (!ModelState.IsValid)
                return Page();

            ServiceRepository.Update(Service);
            TempData["SuccessMessage"] = $"Service \"{Service.Name}\" was updated successfully.";
            return RedirectToPage("Index");
        }
    }
}
