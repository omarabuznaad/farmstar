using FarmStar.Models;
using HolixCMSDynamic.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using System.Security.Cryptography;

namespace FarmStar.Controllers
{
    public class GovernanteController : Controller
    {
        private readonly ISharedRepository<Goverate> _governateRepo;

        public GovernanteController(ISharedRepository<Goverate> governateRepo)
        {
            _governateRepo = governateRepo;
        }

        // ===================== INDEX =======================

        public async Task<IActionResult> Index() // List
        {
            var list = await _governateRepo.ListAsync<Goverate>(
                filters: null,
                orderBy: g => g.OrderBy(e => e.Id),
                includes: Array.Empty<Expression<Func<Goverate, object>>>()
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
        public async Task<IActionResult> Create(Goverate goverate)
        {
            if (!ModelState.IsValid)
                return View(goverate);

            await _governateRepo.CreateAsync(goverate);
            return RedirectToAction(nameof(Index));
        }

        // ===================== EDIT (GET) =======================
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _governateRepo.FindByAsync(
                e => e.Id == id,
                Array.Empty<Expression<Func<Goverate, object>>>()
            );

            if (item == null)
                return NotFound();

            return View(item);
        }

        // ===================== EDIT (POST) =======================
        [HttpPost]
        public async Task<IActionResult> Edit(Goverate goverate)
        {
            await _governateRepo.UpdateAsync(goverate);
            return RedirectToAction("Index");
        }


        // ===================== DELETE (GET) =======================
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _governateRepo.FindByAsync(
                e => e.Id == id,
                Array.Empty<Expression<Func<Goverate, object>>>()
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
            await _governateRepo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
