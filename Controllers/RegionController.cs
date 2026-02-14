using FarmStar.Models;
using HolixCMSDynamic.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq.Expressions;

namespace FarmStar.Controllers
{
    public class RegionController : Controller
    {
        private readonly ISharedRepository<Region> _regionRepo;
        private readonly ISharedRepository<Goverate> _governanteRepo;

        public RegionController(ISharedRepository<Region> regionRepo, ISharedRepository<Goverate> governanteRepo)
        {
            _regionRepo = regionRepo;
            _governanteRepo = governanteRepo;
        }

        // ===================== INDEX =======================

        public async Task<IActionResult> Index() // List
        {
            var list = await _regionRepo.ListAsync<Region>(
                filters: null,
                orderBy: g => g.OrderBy(e => e.Id),
                includes: g=>g.Goverate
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

            ViewBag.GoverateId = new SelectList(goverates, "Id", "Name");

            return View();
        }

        // ===================== CREATE (POST) =======================
        [HttpPost]
        public async Task<IActionResult> Create(Region region)
        {

            var goverates = await _governanteRepo.ListAsync<Goverate>(
                orderBy: g => g.OrderBy(e => e.Name)
            );

            ViewBag.GoverateId = new SelectList(goverates, "Id", "Name");

            if (!ModelState.IsValid)
                return View(region);

            await _regionRepo.CreateAsync(region);

            return RedirectToAction(nameof(Index));
        }

        // ===================== EDIT (GET) =======================
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _regionRepo.FindByAsync(
                e => e.Id == id,
                Array.Empty<Expression<Func<Region, object>>>()
            );

            var goverates = await _governanteRepo.ListAsync<Goverate>(
                orderBy: g => g.OrderBy(e => e.Name)
            );

            ViewBag.GoverateId = new SelectList(goverates, "Id", "Name");
            if (item == null)
                return NotFound();

            return View(item);
        }

        // ===================== EDIT (POST) =======================
        [HttpPost]
        public async Task<IActionResult> Edit(Region region)
        {
            var goverates = await _governanteRepo.ListAsync<Goverate>(
                orderBy: g => g.OrderBy(e => e.Name)
            );

            ViewBag.GoverateId = new SelectList(goverates, "Id", "Name");

            await _regionRepo.UpdateAsync(region);
            return RedirectToAction("Index");
        }


        // ===================== DELETE (GET) =======================
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _regionRepo.FindByAsync(
                e => e.Id == id,
                Array.Empty<Expression<Func<Region, object>>>()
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
            await _regionRepo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
