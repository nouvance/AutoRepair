using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AutoRepair.Models;

namespace AutoRepair.Pages.Vehicles
{
    public class CreateModel : PageModel
    {
        private readonly AutoRepairDbContext _context;

        public CreateModel(AutoRepairDbContext context)
        {
            _context = context;
        }

        // ======= MODEL =======
        [BindProperty]
        public Vehicle Vehicle { get; set; } = new();

        // ======= GET =======
        public async Task<IActionResult> OnGetAsync()
        {
            await LoadSelectListsAsync();
            return Page();
        }

        // ======= POST =======
        public async Task<IActionResult> OnPostAsync()
        {
            Console.WriteLine("POST Vehicles/Create стартовал");
            Console.WriteLine(JsonSerializer.Serialize(Vehicle));

            // ---- Проверка модели ----
            if (!ModelState.IsValid)
            {
                PrintModelErrors();
                await LoadSelectListsAsync();
                return Page();
            }

            // ---- Проверка клиента ----
            bool clientExists = await _context.Clients
                .AnyAsync(c => c.Id == Vehicle.Clientid);

            if (!clientExists)
            {
                ModelState.AddModelError("Vehicle.Clientid", "Выбранный клиент не существует");
                await LoadSelectListsAsync();
                return Page();
            }

            // ---- Проверка уникальности номера ----
            bool licenseExists = await _context.Vehicles
                .AnyAsync(v => v.Licenseplate.ToLower() == Vehicle.Licenseplate.ToLower());

            if (licenseExists)
            {
                ModelState.AddModelError("Vehicle.Licenseplate", "Автомобиль с таким госномером уже существует");
                await LoadSelectListsAsync();
                return Page();
            }

            // ---- Сохранение ----
            try
            {
                Vehicle.Createdat = DateTime.Now;

                _context.Vehicles.Add(Vehicle);
                await _context.SaveChangesAsync();

                Console.WriteLine("Автомобиль успешно сохранён");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("Ошибка сохранения:");
                Console.WriteLine(ex.GetBaseException().Message);

                ModelState.AddModelError(string.Empty,
                    "Ошибка сохранения в базе данных: " + ex.GetBaseException().Message);

                await LoadSelectListsAsync();
                return Page();
            }

            return RedirectToPage("./Index");
        }

        // ======= SELECT LIST =======
        private async Task LoadSelectListsAsync()
        {
            var rawClients = await _context.Clients
                .Select(c => new
                {
                    c.Id,
                    Fullname = c.User.Fullname,
                    Username = c.User.Username,
                    Email = c.User.Email
                })
                .AsNoTracking()
                .ToListAsync();

            var clients = rawClients
                .Select(c => new
                {
                    Id = c.Id,
                    DisplayName = string.IsNullOrWhiteSpace(c.Fullname)
                        ? $"{c.Username} - {c.Email}"
                        : $"{c.Fullname} - {c.Email}"
                })
                .OrderBy(c => c.DisplayName)
                .ToList();

            ViewData["Clientid"] = new SelectList(clients, "Id", "DisplayName");
        }

        // ======= DEBUG =======
        private void PrintModelErrors()
        {
            var errors = ModelState
                .Where(x => x.Value.Errors.Count > 0)
                .Select(x => $"{x.Key}: {string.Join(", ", x.Value.Errors.Select(e => e.ErrorMessage))}");

            Console.WriteLine("Ошибки ModelState:");
            foreach (var err in errors)
                Console.WriteLine(err);
        }
    }
}
