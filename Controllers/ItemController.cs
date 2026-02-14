using FarmStar.Models;
using HolixCMSDynamic.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq.Expressions;

namespace FarmStar.Controllers
{
    public class ItemController : Controller
    {
        private readonly ISharedRepository<Region> _regionRepo;
        private readonly ISharedRepository<Goverate> _governanteRepo;
        private readonly ISharedRepository<Item> _itemRepo;

        public ItemController(ISharedRepository<Region> regionRepo
            , ISharedRepository<Goverate> governanteRepo
            , ISharedRepository<Item> itemRepo)
        {
            _regionRepo = regionRepo;
            _governanteRepo = governanteRepo;
            _itemRepo = itemRepo;
        }

        // ===================== INDEX =======================

        public async Task<IActionResult> Index() // List
        {
            var list = await _itemRepo.ListAsync<Item>(
                filters: null,
                orderBy: g => g.OrderBy(e => e.Id),
                includes: new Expression<Func<Item, object>>[]
                {
                    g => g.Goverate,
                    g => g.Region
                }
            );

            return View(list);
        }

        // ===================== CREATE (GET) =======================
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var goverates = await _governanteRepo.ListAsync<Goverate>(
                orderBy: g => g.OrderBy(e => e.Name)
            );
            var region = await _regionRepo.ListAsync<Region>(
                orderBy: g => g.OrderBy(e => e.Name)
            );

            ViewBag.GoverateId = new SelectList(goverates, "Id", "Name");
            ViewBag.RegionId = new SelectList(region, "Id", "Name");

            return View();
        }

        // ===================== CREATE (POST) =======================
        [HttpPost]
        public async Task<IActionResult> Create(Item item)
        {

            var goverates = await _governanteRepo.ListAsync<Goverate>(
                orderBy: g => g.OrderBy(e => e.Name)
            );
            var region = await _regionRepo.ListAsync<Region>(
                orderBy: g => g.OrderBy(e => e.Name)
            );

            ViewBag.GoverateId = new SelectList(goverates, "Id", "Name");
            ViewBag.RegionId = new SelectList(region, "Id", "Name");

            if (!ModelState.IsValid) // اذا عندي داتا فاضية نفذ الجملة
                return View(item);

            await _itemRepo.CreateAsync(item);

            return RedirectToAction(nameof(Index));
        }

        // ===================== EDIT (GET) =======================
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _itemRepo.FindByAsync(
                e => e.Id == id,
                r=>r.Goverate, r => r.Region
            );

            var goverates = await _governanteRepo.ListAsync<Goverate>(
                orderBy: g => g.OrderBy(e => e.Name)
            );
            var region = await _regionRepo.ListAsync<Region>(
                orderBy: g => g.OrderBy(e => e.Name)
            );

            ViewBag.GoverateId = new SelectList(goverates, "Id", "Name");
            ViewBag.RegionId = new SelectList(region, "Id", "Name");

            if (item == null)
                return NotFound();

            return View(item);
        }

        // ===================== EDIT (POST) =======================
        [HttpPost]
        public async Task<IActionResult> Edit(Item item)
        {
            var goverates = await _governanteRepo.ListAsync<Goverate>(
                orderBy: g => g.OrderBy(e => e.Name)
            );
            var region = await _regionRepo.ListAsync<Region>(
                orderBy: g => g.OrderBy(e => e.Name)
            );

            ViewBag.GoverateId = new SelectList(goverates, "Id", "Name");
            ViewBag.RegionId = new SelectList(region, "Id", "Name");

            await _itemRepo.UpdateAsync(item);
            return RedirectToAction("Index");
        }


        // ===================== DELETE (GET) =======================
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _itemRepo.FindByAsync(
                e => e.Id == id,
                Array.Empty<Expression<Func<Item, object>>>()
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
            await _itemRepo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
