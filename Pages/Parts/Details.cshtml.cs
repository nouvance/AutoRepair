using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AutoRepair.Models;

namespace AutoRepair.Pages.Parts
{
    public class DetailsModel : PageModel
    {
        private readonly AutoRepair.Models.AutoRepairDbContext _context;

        public DetailsModel(AutoRepair.Models.AutoRepairDbContext context)
        {
            _context = context;
        }

        public Part Part { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var part = await _context.Parts.FirstOrDefaultAsync(m => m.Id == id);
            if (part == null)
            {
                return NotFound();
            }
            else
            {
                Part = part;
            }
            return Page();
        }
    }
}
