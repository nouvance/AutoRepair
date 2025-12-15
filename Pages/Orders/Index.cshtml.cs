using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AutoRepair.Models;

namespace AutoRepair.Pages.Orders
{
    public class IndexModel : PageModel
    {
        private readonly AutoRepair.Models.AutoRepairDbContext _context;

        public IndexModel(AutoRepair.Models.AutoRepairDbContext context)
        {
            _context = context;
        }

        public IList<Order> Order { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Order = await _context.Orders
                .Include(o => o.Master)
                .Include(o => o.Request).ToListAsync();
        }
    }
}
