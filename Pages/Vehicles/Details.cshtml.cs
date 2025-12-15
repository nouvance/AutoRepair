using System.Threading.Tasks;
using AutoRepair.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoRepair.Pages.Vehicles
{
    public class DetailsModel : PageModel
    {
        private readonly AutoRepairDbContext _context;
        public DetailsModel(AutoRepairDbContext context) => _context = context;

        public Vehicle Vehicle { get; set; } = default!;
        public string ClientName { get; set; } = "";

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var vehicle = await _context.Vehicles
                .Include(v => v.Client).ThenInclude(c => c.User)
                .Include(v => v.Requests)
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vehicle == null) return NotFound();

            Vehicle = vehicle;
            ClientName = vehicle.Client?.User?.Fullname ?? vehicle.Client?.User?.Username ?? "—";

            return Page();
        }
    }
}
