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
    public class EditModel : PageModel
    {
        private readonly AutoRepair.Models.AutoRepairDbContext _context;
        private readonly string[] _allowedStatuses = new[] { "Created", "InProgress", "WaitingForParts", "WaitingForApproval", "Completed", "Cancelled" };

        public EditModel(AutoRepair.Models.AutoRepairDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Order Order { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Master)
                .Include(o => o.Request)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null)
            {
                return NotFound();
            }
            Order = order;
            LoadSelectLists(Order.Masterid, Order.Requestid);
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                LoadSelectLists(Order.Masterid, Order.Requestid);
                return Page();
            }

            if (!_allowedStatuses.Contains(Order.Status))
            {
                ModelState.AddModelError("Order.Status", "Недопустимый статус");
                LoadSelectLists(Order.Masterid, Order.Requestid);
                return Page();
            }

            _context.Attach(Order).State = EntityState.Modified;

            try
            {
                Order.Updatedat = DateTime.UtcNow;
                if (Order.Status == "InProgress" && Order.Startdate == null)
                    Order.Startdate = DateTime.UtcNow;
                if (Order.Status == "Completed" && Order.Enddate == null)
                    Order.Enddate = DateTime.UtcNow;

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrderExists(Order.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.Id == id);
        }

        private void LoadSelectLists(int? masterId = null, int? requestId = null)
        {
            var masters = _context.Masters
                .Include(m => m.User)
                .Select(m => new
                {
                    m.Id,
                    DisplayName = $"#{m.Id}: {m.User.Fullname} ({m.Specialization})"
                })
                .ToList();

            var requests = _context.Requests
                .Include(r => r.Vehicle)
                .Select(r => new
                {
                    r.Id,
                    DisplayName = $"#{r.Id}: {r.Description} / {r.Vehicle.Brand} {r.Vehicle.Model} ({r.Vehicle.Licenseplate})"
                })
                .ToList();

            ViewData["Masterid"] = new SelectList(masters, "Id", "DisplayName", masterId);
            ViewData["Requestid"] = new SelectList(requests, "Id", "DisplayName", requestId);
            ViewData["Statuses"] = new SelectList(_allowedStatuses, Order?.Status);
        }
    }
}
