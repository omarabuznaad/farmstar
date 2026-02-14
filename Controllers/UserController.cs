using FarmStar.Models;
using HolixCMSDynamic.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace FarmStar.Controllers
{
    public class UserController : Controller
    {
        private readonly ISharedRepository<User> _userRepo;

        public UserController(ISharedRepository<User> userRepo)
        {
            _userRepo = userRepo;
        }

        // ===================== INDEX =======================

        public async Task<IActionResult> Index() // List
        {
            var list = await _userRepo.ListAsync<User>(
                filters: null,
                orderBy: g => g.OrderBy(e => e.Id),
                includes: Array.Empty<Expression<Func<User, object>>>()
            );

            return View(list);
        }

        // ===================== CREATE (GET) =======================
        [HttpGet]
        public IActionResult Create() // show create form
        {
            return View();
        }

        // ===================== CREATE (POST) =======================
        [HttpPost]
        public async Task<IActionResult> Create(User user)
        {
            if (!ModelState.IsValid)
                return View(user);

            await _userRepo.CreateAsync(user);
            return RedirectToAction(nameof(Index));
        }

        // ===================== EDIT (GET) =======================
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _userRepo.FindByAsync(
                e => e.Id == id,
                Array.Empty<Expression<Func<User, object>>>()
            );

            if (item == null)
                return NotFound();

            return View(item);
        }

        // ===================== EDIT (POST) =======================
        [HttpPost]
        public async Task<IActionResult> Edit(User user)
        {
            await _userRepo.UpdateAsync(user);
            return RedirectToAction("Index");
        }


        // ===================== DELETE (GET) =======================
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _userRepo.FindByAsync(
                e => e.Id == id,
                Array.Empty<Expression<Func<User, object>>>()
            );

            if (item == null)
                return NotFound();

            return View(item);
        }

        // ===================== DELETE (POST) =======================
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(int id)
        {
            await _userRepo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
