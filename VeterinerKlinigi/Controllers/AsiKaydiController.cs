using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Uye,Veteriner,Admin")]
    public class AsiKaydiController : Controller
    {
        private readonly IHayvanService _hayvanService;
        private readonly UserManager<Kullanici> _userManager;

        public AsiKaydiController(IHayvanService hayvanService, UserManager<Kullanici> userManager)
        {
            _hayvanService = hayvanService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int hayvanId)
        {
            var h = await _hayvanService.Getir(hayvanId);
            if (h == null) return NotFound();
            if (!User.IsInRole("Admin") && !User.IsInRole("Veteriner"))
            {
                var kullaniciId = _userManager.GetUserId(User)!;
                if (!await _hayvanService.SahipMi(hayvanId, kullaniciId)) return Forbid();
            }
            ViewBag.HayvanAdi = h.Ad;
            ViewBag.HayvanId = hayvanId;
            return View(await _hayvanService.AsiKayitlari(hayvanId));
        }

        public IActionResult Create(int hayvanId)
        {
            ViewBag.HayvanId = hayvanId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AsiKaydi asi)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.HayvanId = asi.HayvanId;
                return View(asi);
            }
            await _hayvanService.AsiEkle(asi);
            return RedirectToAction(nameof(Index), new { hayvanId = asi.HayvanId });
        }

        public async Task<IActionResult> Delete(int id, int hayvanId)
        {
            await _hayvanService.AsiSil(id);
            return RedirectToAction(nameof(Index), new { hayvanId });
        }
    }
}