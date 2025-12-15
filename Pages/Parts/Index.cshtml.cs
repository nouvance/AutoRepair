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
    public class IndexModel : PageModel
    {
        private readonly AutoRepair.Models.AutoRepairDbContext _context;

        public IndexModel(AutoRepair.Models.AutoRepairDbContext context)
        {
            _context = context;
        }

        public IList<Part> Part { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Part = await _context.Parts.ToListAsync();
        }
    }
}
