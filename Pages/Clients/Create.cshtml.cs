using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AutoRepair.Models;

namespace AutoRepair.Pages.Clients
{
    public class CreateModel : PageModel
    {
        private readonly AutoRepair.Models.AutoRepairDbContext _context;

        public CreateModel(AutoRepair.Models.AutoRepairDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            // Загружаем только пользователей с ролью Client, которые еще не являются клиентами
            var existingClientUserIds = _context.Clients.Select(c => c.Userid).ToList();
            var availableUsers = _context.Users
                .Where(u => u.Role == "Client" && !existingClientUserIds.Contains(u.Id))
                .Select(u => new { u.Id, DisplayName = $"{u.Fullname} ({u.Email})" })
                .ToList();

            ViewData["Userid"] = new SelectList(availableUsers, "Id", "DisplayName");
            return Page();
        }

        [BindProperty]
        public Client Client { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Перезагружаем список пользователей при ошибке валидации
                var existingClientUserIds = _context.Clients.Select(c => c.Userid).ToList();
                var availableUsers = _context.Users
                    .Where(u => u.Role == "Client" && !existingClientUserIds.Contains(u.Id))
                    .Select(u => new { u.Id, DisplayName = $"{u.Fullname} ({u.Email})" })
                    .ToList();
                ViewData["Userid"] = new SelectList(availableUsers, "Id", "DisplayName");
                return Page();
            }

            _context.Clients.Add(Client);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
