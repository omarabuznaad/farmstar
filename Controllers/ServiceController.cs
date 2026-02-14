using FarmStar.Models;
using HolixCMSDynamic.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq.Expressions;

namespace FarmStar.Controllers
{
    public class ServiceController : Controller
    {
        private readonly ISharedRepository<Item> _itemRepo;
        private readonly ISharedRepository<Service> _serviceRepo;

        public ServiceController(
            ISharedRepository<Item> itemRepo,
            ISharedRepository<Service> serviceRepo)
        {
            _itemRepo = itemRepo;
            _serviceRepo = serviceRepo;
        }

        // ===================== INDEX =======================

        public async Task<IActionResult> Index() // List
        {
            var list = await _serviceRepo.ListAsync<Service>(
                filters: null,
                orderBy: g => g.OrderBy(e => e.Id),
                includes: g => g.Item
            );

            return View(list);
        }

        // ===================== CREATE (GET) =======================
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var item = await _itemRepo.ListAsync<Item>(
                orderBy: g => g.OrderBy(e => e.Id)
            );

            ViewBag.ItemId = new SelectList(item, "Id", "Name");

            return View();
        }

        // ===================== CREATE (POST) =======================
        [HttpPost]
        public async Task<IActionResult> Create(Service service)
        {
            var item = await _itemRepo.ListAsync<Item>(
                orderBy: g => g.OrderBy(e => e.Id)
            );

            ViewBag.ItemId = new SelectList(item, "Id", "Name");

            if (!ModelState.IsValid)
                return View(service);

            await _serviceRepo.CreateAsync(service);

            return RedirectToAction(nameof(Index));
        }

        // ===================== EDIT (GET) =======================
        public async Task<IActionResult> Edit(int id)
        {
            var service = await _serviceRepo.FindByAsync(
                e => e.Id == id,
                Array.Empty<Expression<Func<Service, object>>>()
            );

            var item = await _itemRepo.ListAsync<Item>(
                orderBy: g => g.OrderBy(e => e.Id)
            );

            ViewBag.ItemId = new SelectList(item, "Id", "Name");

            if (service == null)
                return NotFound();

            return View(service);
        }

        // ===================== EDIT (POST) =======================
        [HttpPost]
        public async Task<IActionResult> Edit(Service service)
        {
            var item = await _itemRepo.ListAsync<Item>(
                orderBy: g => g.OrderBy(e => e.Id)
            );

            ViewBag.ItemId = new SelectList(item, "Id", "Name");

            await _serviceRepo.UpdateAsync(service);
            return RedirectToAction("Index");
        }


        // ===================== DELETE (GET) =======================
        public async Task<IActionResult> Delete(int id)
        {
            var service = await _serviceRepo.FindByAsync(
                e => e.Id == id,
                Array.Empty<Expression<Func<Service, object>>>()
            );

            if (service == null)
                return NotFound();

            return View(service);
        }

        // ===================== DELETE (POST) =======================
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(int id)
        {
            await _serviceRepo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
