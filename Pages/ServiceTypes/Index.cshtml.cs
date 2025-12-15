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
    public class IndexModel : PageModel
    {
        private readonly AutoRepair.Models.AutoRepairDbContext _context;

        public IndexModel(AutoRepair.Models.AutoRepairDbContext context)
        {
            _context = context;
        }

        public IList<Servicetype> Servicetype { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Servicetype = await _context.Servicetypes.ToListAsync();
        }
    }
}
