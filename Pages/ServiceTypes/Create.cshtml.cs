using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using AutoRepair.Models;

namespace AutoRepair.Pages.ServiceTypes
{
    public class CreateModel : PageModel
    {
        private readonly AutoRepair.Models.AutoRepairDbContext _context;

        public CreateModel(AutoRepair.Models.AutoRepairDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Servicetype Servicetype { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Servicetypes.Add(Servicetype);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
