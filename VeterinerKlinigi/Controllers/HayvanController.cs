using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Uye,Admin")]
    public class HayvanController : Controller
    {
        private readonly IHayvanService _hayvanService;
        private readonly UserManager<Kullanici> _userManager;
        private readonly ApplicationDbContext _context;

        public HayvanController(IHayvanService hayvanService,
            UserManager<Kullanici> userManager,
            ApplicationDbContext context)
        {
            _hayvanService = hayvanService;
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var kullaniciId = _userManager.GetUserId(User)!;
            if (User.IsInRole("Admin"))
            {
                // Admin tüm hayvanlarý görsün (basitçe)
                var tumu = _context.Hayvanlar.ToList();
                return View(tumu);
            }
            return View(await _hayvanService.KullaniciHayvanlari(kullaniciId));
        }

        public async Task<IActionResult> Details(int id)
        {
            var h = await _hayvanService.Getir(id);
            if (h == null) return NotFound();

            // Ownership check
            if (!User.IsInRole("Admin"))
            {
                var kullaniciId = _userManager.GetUserId(User)!;
                if (!await _hayvanService.SahipMi(id, kullaniciId))
                    return Forbid();
            }
            return View(h);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Hayvan hayvan)
        {
            if (!ModelState.IsValid) return View(hayvan);
            var kullaniciId = _userManager.GetUserId(User)!;
            var sahip = _context.HayvanSahipleri.FirstOrDefault(s => s.KullaniciId == kullaniciId);
            if (sahip == null)
            {
                sahip = new HayvanSahibi { KullaniciId = kullaniciId, Ad = "Sahip", Soyad = "" };
                _context.HayvanSahipleri.Add(sahip);
                await _context.SaveChangesAsync();
            }
            hayvan.HayvanSahibiId = sahip.Id;
            await _hayvanService.Ekle(hayvan);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var h = await _hayvanService.Getir(id);
            if (h == null) return NotFound();
            if (!User.IsInRole("Admin"))
            {
                var kullaniciId = _userManager.GetUserId(User)!;
                if (!await _hayvanService.SahipMi(id, kullaniciId)) return Forbid();
            }
            return View(h);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Hayvan hayvan)
        {
            if (id != hayvan.Id) return BadRequest();
            if (!ModelState.IsValid) return View(hayvan);
            if (!User.IsInRole("Admin"))
            {
                var kullaniciId = _userManager.GetUserId(User)!;
                if (!await _hayvanService.SahipMi(id, kullaniciId)) return Forbid();
            }
            await _hayvanService.Guncelle(hayvan);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var h = await _hayvanService.Getir(id);
            if (h == null) return NotFound();
            if (!User.IsInRole("Admin"))
            {
                var kullaniciId = _userManager.GetUserId(User)!;
                if (!await _hayvanService.SahipMi(id, kullaniciId)) return Forbid();
            }
            return View(h);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!User.IsInRole("Admin"))
            {
                var kullaniciId = _userManager.GetUserId(User)!;
                if (!await _hayvanService.SahipMi(id, kullaniciId)) return Forbid();
            }
            await _hayvanService.Sil(id);
            return RedirectToAction(nameof(Index));
        }
    }
}