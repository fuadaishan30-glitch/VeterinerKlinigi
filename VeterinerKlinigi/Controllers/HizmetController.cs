using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers
{
    [Authorize]
    public class HizmetController : Controller
    {
        private readonly IHizmetService _hizmetService;
        private readonly ApplicationDbContext _context;

        public HizmetController(IHizmetService hizmetService, ApplicationDbContext context)
        {
            _hizmetService = hizmetService;
            _context = context;
        }

        public async Task<IActionResult> Index() =>
            View(await _hizmetService.TumunuGetir());

        public async Task<IActionResult> Details(int id)
        {
            var h = await _hizmetService.Getir(id);
            if (h == null) return NotFound();
            return View(h);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Hizmet hizmet)
        {
            if (!ModelState.IsValid) return View(hizmet);
            await _hizmetService.Ekle(hizmet);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var h = await _hizmetService.Getir(id);
            if (h == null) return NotFound();
            return View(h);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Hizmet hizmet)
        {
            if (id != hizmet.Id) return BadRequest();
            if (!ModelState.IsValid) return View(hizmet);
            await _hizmetService.Guncelle(hizmet);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var h = await _hizmetService.Getir(id);
            if (h == null) return NotFound();
            return View(h);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _hizmetService.Sil(id);
            return RedirectToAction(nameof(Index));
        }
    }
}