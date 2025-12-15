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
    public class DetailsModel : PageModel
    {
        private readonly AutoRepair.Models.AutoRepairDbContext _context;

        public DetailsModel(AutoRepair.Models.AutoRepairDbContext context)
        {
            _context = context;
        }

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
    }
}
