using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoRepair.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AutoRepair.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AutoRepairDbContext _context;
        public IndexModel(AutoRepairDbContext context) => _context = context;

        public int ClientsCount { get; set; }
        public int VehiclesCount { get; set; }
        public int OpenRequestsCount { get; set; }
        public int OrdersInProgressCount { get; set; }

        public List<VehicleDto> RecentVehicles { get; set; } = new();
        public List<RequestDto> RecentRequests { get; set; } = new();

        public async Task OnGetAsync()
        {
            ClientsCount = await _context.Clients.CountAsync();
            VehiclesCount = await _context.Vehicles.CountAsync();
            OpenRequestsCount = await _context.Requests.CountAsync(r => r.Status == "New" || r.Status == "Confirmed" || r.Status == "InProgress");
            OrdersInProgressCount = await _context.Orders.CountAsync(o => o.Status == "InProgress");

            // recent vehicles with client names
            var recentVeh = await _context.Vehicles
                .Include(v => v.Client)
                    .ThenInclude(c => c.User)
                .AsNoTracking()
                .OrderByDescending(v => v.Createdat)
                .Take(6)
                .ToListAsync();

            RecentVehicles = recentVeh.Select(v => new VehicleDto
            {
                Id = v.Id,
                Brand = v.Brand,
                Model = v.Model,
                Licenseplate = v.Licenseplate,
                ClientId = v.Clientid,
                ClientName = v.Client?.User?.Fullname ?? v.Client?.User?.Username ?? "—"
            }).ToList();

            var recentReq = await _context.Requests
                .Include(r => r.Client).ThenInclude(c => c.User)
                .AsNoTracking()
                .OrderByDescending(r => r.Createdat)
                .Take(6)
                .ToListAsync();

            RecentRequests = recentReq.Select(r => new RequestDto
            {
                Id = r.Id,
                Description = r.Description,
                Status = r.Status,
                ClientName = r.Client?.User?.Fullname ?? r.Client?.User?.Username ?? "—"
            }).ToList();
        }

        public class VehicleDto
        {
            public int Id { get; set; }
            public string? Brand { get; set; }
            public string? Model { get; set; }
            public string? Licenseplate { get; set; }
            public int ClientId { get; set; }
            public string ClientName { get; set; } = "";
        }

        public class RequestDto
        {
            public int Id { get; set; }
            public string? Description { get; set; }
            public string Status { get; set; } = "";
            public string ClientName { get; set; } = "";
        }
    }
}
