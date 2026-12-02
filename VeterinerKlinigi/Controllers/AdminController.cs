using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminController(ApplicationDbContext context) => _context = context;

        public IActionResult Index()
        {
            ViewBag.HayvanSayisi = _context.Hayvanlar.Count();
            ViewBag.RandevuSayisi = _context.Randevular.Count();
            ViewBag.VeterinerSayisi = _context.Veterinerler.Count();
            ViewBag.KullaniciSayisi = _context.Users.Count();
            return View();
        }

        public IActionResult Kullanicilar() => View(_context.Users.ToList());
    }
}