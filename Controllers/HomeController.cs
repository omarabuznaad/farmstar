using System.Diagnostics;
using FarmStar.Data;
using FarmStar.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmStar.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger,
            ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var item = _context.Items.Include(x=>x.Goverate).Include(x=>x.Region);
            ViewBag.farmCount = item
                .Where
                (x => x.Category == "Farm")
                .Count();

            ViewBag.hallCount = item
                .Where
                (x => x.Category == "Hall")
                .Count();

            ViewBag.hotelCount = item
                .Where
                (x => x.Category == "Hotel")
                .Count();

            return View(item);
        }

        public IActionResult Farm()
        {
            var item = _context.Items
                .Where(x=>x.Category == "Farm")
                .Include(x => x.Goverate).Include(x => x.Region);
            return View(item);
        }

        public IActionResult Hall()
        {
            var item = _context.Items
                .Where(x => x.Category == "Hall")
                .Include(x => x.Goverate).Include(x => x.Region);
            return View(item);
        }

        public IActionResult Hotel()
        {
            var item = _context.Items
                .Where(x => x.Category == "Hotel")
                .Include(x => x.Goverate).Include(x => x.Region);
            return View(item);
        }

        public IActionResult Details(int id)
        {
            return View(
                _context.Items
                .Include(g=>g.Goverate)
                .Include(r=>r.Region)
                .Include(s=>s.Services)
                .Include(t=>t.TimesItems)
                .ThenInclude(t=>t.Time)
                .SingleOrDefault(x=>x.Id == id));
        }

        [HttpPost]
        public IActionResult Create(Booking model)
        {
            // not null → null
            var book = _context.Bookings.FirstOrDefault(x=>x.ItemId == model.ItemId && 
            x.TimesItemsId == model.TimesItemsId);
            
            if(book == null)
            {
                if (ModelState.IsValid)
                {
                    _context.Bookings.Add(model);
                    _context.SaveChanges();
                    return Ok();
                }
            }
            else
            { 
                return BadRequest();
            }

            return BadRequest();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
