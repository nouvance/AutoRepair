using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AutoRepair.Models;

namespace AutoRepair.Pages.Masters
{
    public class DeleteModel : PageModel
    {
        private readonly AutoRepair.Models.AutoRepairDbContext _context;

        public DeleteModel(AutoRepair.Models.AutoRepairDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Master Master { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var master = await _context.Masters.FirstOrDefaultAsync(m => m.Id == id);

            if (master == null)
            {
                return NotFound();
            }
            else
            {
                Master = master;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var master = await _context.Masters.FindAsync(id);
            if (master != null)
            {
                Master = master;
                _context.Masters.Remove(Master);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
