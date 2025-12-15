using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using AutoRepair.Models;

namespace AutoRepair.Pages.Masters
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
            LoadSelectLists();
            return Page();
        }

        [BindProperty]
        public Master Master { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                LoadSelectLists();
                return Page();
            }

            _context.Masters.Add(Master);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private void LoadSelectLists()
        {
            ViewData["Userid"] = new SelectList(_context.Users, "Id", "Id");
        }
    }
}
