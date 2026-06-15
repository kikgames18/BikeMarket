using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using BikeMarket.Data;

namespace BikeMarket.Controllers
{
    public class AccountController : Controller
    {
        private readonly BikeMarketDbContext _context;

        public AccountController(BikeMarketDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string login, string password)
        {
            var user = await _context.users
                .FirstOrDefaultAsync(u => u.login == login && u.password == password);

            if (user != null)
            {
                var r = (user.role ?? "").ToLower();
                string roleKey = "guest";
                if (r.Contains("администратор")) roleKey = "admin";
                else if (r.Contains("менеджер")) roleKey = "manager";
                else if (r.Contains("клиент")) roleKey = "client";

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.user_name ?? ""),
                    new Claim(ClaimTypes.Role, roleKey),
                    new Claim("UserId", user.id.ToString())
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

                return RedirectToAction("Index", "Products");
            }

            ViewBag.Error = "Неверный логин или пароль";
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login");
        }

        public IActionResult Guest()
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, "Гость"),
                new Claim(ClaimTypes.Role, "guest")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            return RedirectToAction("Index", "Products");
        }
    }
}