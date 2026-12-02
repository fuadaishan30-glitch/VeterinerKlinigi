using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers
{
    [Authorize]
    public class VeterinerController : Controller
    {
        private readonly IVeterinerService _veterinerService;
        public VeterinerController(IVeterinerService veterinerService) => _veterinerService = veterinerService;

        public async Task<IActionResult> Index() => View(await _veterinerService.TumunuGetir());

        public async Task<IActionResult> Details(int id)
        {
            var v = await _veterinerService.Getir(id);
            if (v == null) return NotFound();
            return View(v);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Veteriner veteriner)
        {
            if (!ModelState.IsValid) return View(veteriner);
            await _veterinerService.Ekle(veteriner);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var v = await _veterinerService.Getir(id);
            if (v == null) return NotFound();
            return View(v);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Veteriner veteriner)
        {
            if (id != veteriner.Id) return BadRequest();
            if (!ModelState.IsValid) return View(veteriner);
            await _veterinerService.Guncelle(veteriner);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var v = await _veterinerService.Getir(id);
            if (v == null) return NotFound();
            return View(v);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _veterinerService.Sil(id);
            return RedirectToAction(nameof(Index));
        }
    }
}