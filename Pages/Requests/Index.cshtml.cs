using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AutoRepair.Models;

namespace AutoRepair.Pages.Requests
{
    public class IndexModel : PageModel
    {
        private readonly AutoRepair.Models.AutoRepairDbContext _context;

        public IndexModel(AutoRepair.Models.AutoRepairDbContext context)
        {
            _context = context;
        }

        public new IList<Request> Request { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Request = await _context.Requests
                .Include(r => r.Client)
                .Include(r => r.Servicetype)
                .Include(r => r.Vehicle).ToListAsync();
        }
    }
}
