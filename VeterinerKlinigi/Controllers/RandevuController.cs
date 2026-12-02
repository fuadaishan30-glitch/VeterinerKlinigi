using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Enums;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Models.ViewModels;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers
{
    [Authorize]
    public class RandevuController : Controller
    {
        private readonly IRandevuService _randevuService;
        private readonly IHayvanService _hayvanService;
        private readonly IHizmetService _hizmetService;
        private readonly IVeterinerService _veterinerService;
        private readonly UserManager<Kullanici> _userManager;
        private readonly ApplicationDbContext _context;

        public RandevuController(IRandevuService randevuService,
            IHayvanService hayvanService,
            IHizmetService hizmetService,
            IVeterinerService veterinerService,
            UserManager<Kullanici> userManager,
            ApplicationDbContext context)
        {
            _randevuService = randevuService;
            _hayvanService = hayvanService;
            _hizmetService = hizmetService;
            _veterinerService = veterinerService;
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var kullaniciId = _userManager.GetUserId(User)!;
            if (User.IsInRole("Admin"))
                return View(await _randevuService.TumunuGetir());
            if (User.IsInRole("Veteriner"))
            {
                var v = _context.Veterinerler.FirstOrDefault(x => x.KullaniciId == kullaniciId);
                if (v == null) return View(new List<Randevu>());
                return View(await _randevuService.VeterinerRandevulari(v.Id));
            }
            return View(await _randevuService.KullaniciRandevulari(kullaniciId));
        }

        public async Task<IActionResult> Olustur()
        {
            var kullaniciId = _userManager.GetUserId(User)!;
            var hayvanlar = await _hayvanService.KullaniciHayvanlari(kullaniciId);
            var hizmetler = await _hizmetService.TumunuGetir();
            var veterinerler = await _veterinerService.TumunuGetir();

            var vm = new RandevuOlusturViewModel
            {
                Hayvanlar = new SelectList(hayvanlar, "Id", "Ad"),
                Hizmetler = new SelectList(hizmetler, "Id", "Ad"),
                Veterinerler = new SelectList(veterinerler, "Id", "AdSoyad")
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Olustur(RandevuOlusturViewModel vm)
        {
            var kullaniciId = _userManager.GetUserId(User)!;
            if (!await _hayvanService.SahipMi(vm.HayvanId, kullaniciId))
                return Forbid();

            var saat = TimeSpan.Parse(vm.Saat);
            var tarihSaat = vm.Tarih.Date + saat;

            var randevu = new Randevu
            {
                HayvanId = vm.HayvanId,
                HizmetId = vm.HizmetId,
                VeterinerId = vm.VeterinerId,
                TarihSaat = tarihSaat
            };
            var (basarili, mesaj) = await _randevuService.Olustur(randevu);
            if (!basarili)
            {
                TempData["Hata"] = mesaj;
                var hayvanlar = await _hayvanService.KullaniciHayvanlari(kullaniciId);
                var hizmetler = await _hizmetService.TumunuGetir();
                var veterinerler = await _veterinerService.TumunuGetir();
                vm.Hayvanlar = new SelectList(hayvanlar, "Id", "Ad");
                vm.Hizmetler = new SelectList(hizmetler, "Id", "Ad");
                vm.Veterinerler = new SelectList(veterinerler, "Id", "AdSoyad");
                return View(vm);
            }
            TempData["Basari"] = mesaj;
            return RedirectToAction(nameof(Index));
        }

        // AJAX: uygun saatleri getir
        [HttpGet]
        public async Task<IActionResult> UygunSaatler(int veterinerId, int hizmetId, DateTime tarih)
        {
            var saatler = await _randevuService.UygunSaatleriGetir(veterinerId, hizmetId, tarih);
            return Json(saatler);
        }

        public async Task<IActionResult> Detay(int id)
        {
            var r = await _randevuService.Getir(id);
            if (r == null) return NotFound();
            return View(r);
        }

        [Authorize(Roles = "Admin,Veteriner")]
        [HttpPost]
        public async Task<IActionResult> Onayla(int id)
        {
            await _randevuService.Onayla(id);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin,Veteriner")]
        [HttpPost]
        public async Task<IActionResult> Reddet(int id)
        {
            await _randevuService.Reddet(id);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Veteriner,Admin")]
        [HttpPost]
        public async Task<IActionResult> MuayeneNotu(int id, string not)
        {
            await _randevuService.MuayeneNotuGuncelle(id, not);
            return RedirectToAction(nameof(Detay), new { id });
        }
    }
}