using FarmStar.Models;
using HolixCMSDynamic.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace FarmStar.Controllers
{
    public class BookingController : Controller
    {
        private readonly ISharedRepository<Booking> _bookRepo;

        public BookingController(ISharedRepository<Booking> bookRepo)
        {
            _bookRepo = bookRepo;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _bookRepo.ListAsync<Booking>(
                filters: null,
                orderBy: g => g.OrderBy(e => e.Id),
                includes: new Expression<Func<Booking, object>>[]
                { 
                    x => x.Item, 
                    x => x.Service, 
                    x => x.TimesItems.Time
                }
            );

            return View(list);
        }
    }
}
