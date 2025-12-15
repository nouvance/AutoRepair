using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using AutoRepair.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace AutoRepair.Pages.Auth
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly AutoRepairDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public RegisterModel(AutoRepairDbContext context, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        [BindProperty]
        public RegisterInput Input { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? ReturnUrl { get; set; }

        public class RegisterInput
        {
            [Required, StringLength(100, MinimumLength = 3)]
            public string Username { get; set; } = "";

            [Required, EmailAddress]
            public string Email { get; set; } = "";

            [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 6)]
            public string Password { get; set; } = "";

            [Required, DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
            public string ConfirmPassword { get; set; } = "";

            [Required, StringLength(255)]
            public string FullName { get; set; } = "";

            [Phone]
            public string? Phone { get; set; }

            public string? Address { get; set; }
        }

        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            // Уникальность Username/Email
            if (_context.Users.Any(u => u.Username == Input.Username))
            {
                ModelState.AddModelError(string.Empty, "Имя пользователя уже занято");
                return Page();
            }

            if (_context.Users.Any(u => u.Email == Input.Email))
            {
                ModelState.AddModelError(string.Empty, "Пользователь с таким email уже зарегистрирован");
                return Page();
            }

            var user = new User
            {
                Username = Input.Username,
                Email = Input.Email,
                Fullname = Input.FullName,
                Phone = Input.Phone,
                Role = "Client",
                Isactive = true,
                Createdat = DateTime.UtcNow
            };

            // Хэшируем пароль
            user.Passwordhash = _passwordHasher.HashPassword(user, Input.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Создаём запись в Clients
            var client = new Client
            {
                Userid = user.Id,
                Address = Input.Address,
                Createdat = DateTime.UtcNow
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            // Авто-логин после регистрации (опционально; можно редиректить на Login)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(ClaimTypes.Role, user.Role ?? string.Empty)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
            {
                return LocalRedirect(ReturnUrl);
            }

            return RedirectToPage("/Index");
        }
    }
}
