using FarmStar.Data;
using FarmStar.Models;
using HolixCMSDynamic.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace FarmStar.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(User user)
        {
            var usr = _context.Users.FirstOrDefault
                (u => u.Email == user.Email &&
                      u.Password == user.Password);

            if (usr == null)
            {
                return View();
            }

            HttpContext.Session.SetInt32("UserId", usr.Id);
            HttpContext.Session.SetString("UserName", usr.Name);

            return RedirectToAction("Index", "Item");
        }

        [HttpGet]
        public IActionResult Logout()
        {
            // Clear all session values
            HttpContext.Session.Clear();

            // Redirect to Login page
            return RedirectToAction("Login", "Account");
        }
    }
}
