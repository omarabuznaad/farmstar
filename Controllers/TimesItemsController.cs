using FarmStar.Models;
using HolixCMSDynamic.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq.Expressions;

namespace FarmStar.Controllers
{
    public class TimesItemsController : Controller
    {
        private readonly ISharedRepository<Item> _itemRepo;
        private readonly ISharedRepository<Time> _timeRepo;
        private readonly ISharedRepository<TimesItems> _timesItemsRepo;

        public TimesItemsController(ISharedRepository<Item> itemRepo, ISharedRepository<Time> timeRepo, ISharedRepository<TimesItems> timesItemsRepo)
        {
            _itemRepo = itemRepo;
            _timeRepo = timeRepo;
            _timesItemsRepo = timesItemsRepo;
        }

        // ===================== INDEX =======================

        public async Task<IActionResult> Index() // List
        {
            var list = await _timesItemsRepo.ListAsync<TimesItems>(
                filters: null,
                orderBy: g => g.OrderBy(e => e.Id),
                includes: new Expression<Func<TimesItems, object>>[]
                {
                    g => g.Item,
                    g => g.Time 
                }
            );

            return View(list);
        }

        // ===================== CREATE (GET) =======================
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var item = await _itemRepo.ListAsync<Item>(
                orderBy: g => g.OrderBy(e => e.Name)
            );

            ViewBag.ItemId = new SelectList(item, "Id", "Name");

            var time = await _timeRepo.ListAsync<Time>(
                orderBy: g => g.OrderBy(e => e.From)
            );

            ViewBag.TimeId = new SelectList(time, "Id", "From");
            return View();
        }

        // ===================== CREATE (POST) =======================
        
       
        public async Task<IActionResult> Create(TimesItems timesItems)
        {
            var item = await _itemRepo.ListAsync<Item>(
                orderBy: g => g.OrderBy(e => e.Name)
            );
            ViewBag.ItemId = new SelectList(item, "Id", "Name");

            var time = await _timeRepo.ListAsync<Time>(
                orderBy: g => g.OrderBy(e => e.From)
            );
            ViewBag.TimeId = new SelectList(time, "Id", "From");

            if (!ModelState.IsValid)
                return View(timesItems);

            await _timesItemsRepo.CreateAsync(timesItems);

            // بدل ما ترجع على Index، ممكن ترجع نفس الـ View أو JSON
            // return View(timesItems);  // يبقى في صفحة الإضافة
            return Json(new { success = true, message = "TimeItem added successfully" });
        }


        // ===================== EDIT (GET) =======================
        public async Task<IActionResult> Edit(int id)
        {
            var timesItems = await _timesItemsRepo.FindByAsync(
                e => e.Id == id,
                Array.Empty<Expression<Func<TimesItems, object>>>()
            );

            var item = await _itemRepo.ListAsync<Item>(
                  orderBy: g => g.OrderBy(e => e.Name)
              );

            ViewBag.ItemId = new SelectList(item, "Id", "Name");

            var time = await _timeRepo.ListAsync<Time>(
                orderBy: g => g.OrderBy(e => e.From)
            );

            ViewBag.TimeId = new SelectList(time, "Id", "From");
            if (timesItems == null)
                return NotFound();

            return View(timesItems);
        }

        // ===================== EDIT (POST) =======================
        [HttpPost]
        public async Task<IActionResult> Edit(TimesItems timesItems)
        {
            var item = await _itemRepo.ListAsync<Item>(
                  orderBy: g => g.OrderBy(e => e.Name)
              );

            ViewBag.ItemId = new SelectList(item, "Id", "Name");

            var time = await _timeRepo.ListAsync<Time>(
                orderBy: g => g.OrderBy(e => e.From)
            );

            ViewBag.TimeId = new SelectList(time, "Id", "From");

            await _timesItemsRepo.UpdateAsync(timesItems);
            return RedirectToAction("Index");
        }


        // ===================== DELETE (GET) =======================
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _timesItemsRepo.FindByAsync(
                e => e.Id == id,
                Array.Empty<Expression<Func<TimesItems, object>>>()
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
            await _timesItemsRepo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
