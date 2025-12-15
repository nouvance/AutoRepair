using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AutoRepair.Models;

namespace AutoRepair.Pages.Orders
{
    public class CreateModel : PageModel
    {
        private readonly AutoRepair.Models.AutoRepairDbContext _context;
        private readonly string[] _allowedStatuses = new[] { "Created", "InProgress", "WaitingForParts", "WaitingForApproval", "Completed", "Cancelled" };

        public CreateModel(AutoRepair.Models.AutoRepairDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            LoadSelectLists();
            Order = new Order
            {
                Status = "Created",
                Createdat = DateTime.UtcNow,
                Updatedat = DateTime.UtcNow
            };
            return Page();
        }

        [BindProperty]
        public Order Order { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                LoadSelectLists();
                return Page();
            }

            if (!_allowedStatuses.Contains(Order.Status))
            {
                ModelState.AddModelError("Order.Status", "Недопустимый статус");
                LoadSelectLists();
                return Page();
            }

            Order.Createdat = DateTime.UtcNow;
            Order.Updatedat = DateTime.UtcNow;
            if (Order.Status == "InProgress" && Order.Startdate == null)
                Order.Startdate = DateTime.UtcNow;
            if (Order.Status == "Completed" && Order.Enddate == null)
                Order.Enddate = DateTime.UtcNow;

            _context.Orders.Add(Order);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private void LoadSelectLists()
        {
            // Requests без созданного заказа
            var orderedRequestIds = _context.Orders.Select(o => o.Requestid).ToList();
            var requests = _context.Requests
                .Include(r => r.Client)
                .Include(r => r.Vehicle)
                .Where(r => !orderedRequestIds.Contains(r.Id))
                .Select(r => new
                {
                    r.Id,
                    DisplayName = $"#{r.Id}: {r.Description} / {r.Vehicle.Brand} {r.Vehicle.Model} ({r.Vehicle.Licenseplate})"
                })
                .ToList();

            var masters = _context.Masters
                .Include(m => m.User)
                .Select(m => new
                {
                    m.Id,
                    DisplayName = $"#{m.Id}: {m.User.Fullname} ({m.Specialization})"
                })
                .ToList();

            ViewData["Masterid"] = new SelectList(masters, "Id", "DisplayName");
            ViewData["Requestid"] = new SelectList(requests, "Id", "DisplayName");
            ViewData["Statuses"] = new SelectList(_allowedStatuses);
        }
    }
}
