using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TRPZ.DEVICE_CATALOG.Models;

namespace TRPZ.DEVICE_CATALOG.Controllers
{
    public class AccountController : Controller
    {
        private readonly DevicecatalogContext _context;

        public AccountController(DevicecatalogContext context)
        {
            _context = context;
        }

        // GET: Сторінка входу
        public IActionResult Login()
        {
            return View();
        }

        // POST: Обробка входу
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            // Шукаємо користувача в базі
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                // Користувача знайдено. Створюємо йому паспорт
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Email),
                    new Claim(ClaimTypes.Role, user.Role) // Записуємо роль 
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                // Видаємо Cookie (входимо в систему)
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                return RedirectToAction("Index", "Product");
            }

            // Якщо не знайшли
            ViewBag.Error = "Невірний Email або пароль";
            return View();
        }

        // Вихід із системи
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        // GET: Сторінка реєстрації
        public IActionResult Register()
        {
            return View();
        }

        // POST: Обробка реєстрації
        [HttpPost]
        public async Task<IActionResult> Register(string email, string password, string confirmPassword)
        {
            // Перевірка чи співпадають паролі
            if (password != confirmPassword)
            {
                ViewBag.Error = "Паролі не співпадають!";
                return View();
            }

            // Перевірка чи існує вже такий користувач
            if (await _context.Users.AnyAsync(u => u.Email == email))
            {
                ViewBag.Error = "Цей Email вже зайнятий!";
                return View();
            }

            // Створення нового користувача
            var newUser = new User
            {
                Email = email,
                Password = password,
                Role = "User" // Усім новим даємо роль звичайного юзера
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            // Одразу автоматично входимо в систему 
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, newUser.Email),
                new Claim(ClaimTypes.Role, newUser.Role)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction("Index", "Product");
        }
    }
}