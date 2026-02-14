using FarmStar.Models;
using HolixCMSDynamic.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace FarmStar.Controllers
{
    public class TimeController : Controller
    {
        private readonly ISharedRepository<Time> _timeRepo;

        public TimeController(ISharedRepository<Time> timeRepo)
        {
            _timeRepo = timeRepo;
        }

        // ===================== INDEX =======================

        public async Task<IActionResult> Index() // List
        {
            var list = await _timeRepo.ListAsync<Time>(
                filters: null,
                orderBy: g => g.OrderBy(e => e.Id),
                includes: Array.Empty<Expression<Func<Time, object>>>()
            );

            return View(list);
        }

        // ===================== CREATE (GET) =======================
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // ===================== CREATE (POST) =======================
        [HttpPost]
        public async Task<IActionResult> Create(Time time)
        {
            if (!ModelState.IsValid)
                return View(time);

            await _timeRepo.CreateAsync(time);
            return RedirectToAction(nameof(Index));
        }

        // ===================== EDIT (GET) =======================
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _timeRepo.FindByAsync(
                e => e.Id == id,
                Array.Empty<Expression<Func<Time, object>>>()
            );

            if (item == null)
                return NotFound();

            return View(item);
        }

        // ===================== EDIT (POST) =======================
        [HttpPost]
        public async Task<IActionResult> Edit(Time time)
        {
            await _timeRepo.UpdateAsync(time);
            return RedirectToAction("Index");
        }


        // ===================== DELETE (GET) =======================
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _timeRepo.FindByAsync(
                e => e.Id == id,
                Array.Empty<Expression<Func<Time, object>>>()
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
            await _timeRepo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
