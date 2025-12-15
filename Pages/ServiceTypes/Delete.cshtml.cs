using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AutoRepair.Models;

namespace AutoRepair.Pages.ServiceTypes
{
    public class DeleteModel : PageModel
    {
        private readonly AutoRepair.Models.AutoRepairDbContext _context;

        public DeleteModel(AutoRepair.Models.AutoRepairDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Servicetype Servicetype { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var servicetype = await _context.Servicetypes.FirstOrDefaultAsync(m => m.Id == id);

            if (servicetype == null)
            {
                return NotFound();
            }
            else
            {
                Servicetype = servicetype;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var servicetype = await _context.Servicetypes.FindAsync(id);
            if (servicetype != null)
            {
                Servicetype = servicetype;
                _context.Servicetypes.Remove(Servicetype);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
