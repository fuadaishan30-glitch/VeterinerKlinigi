using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Models.ViewModels;

namespace VeterinerKlinigi.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<Kullanici> _userManager;
        private readonly SignInManager<Kullanici> _signInManager;
        private readonly ApplicationDbContext _context;

        public AccountController(UserManager<Kullanici> userManager,
            SignInManager<Kullanici> signInManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string sifre)
        {
            var result = await _signInManager.PasswordSignInAsync(email, sifre, false, false);
            if (result.Succeeded) return RedirectToAction("Index", "Home");
            ViewBag.Hata = "Giriþ baþarýsýz.";
            return View();
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(string email, string adSoyad, string sifre, string telefon)
        {
            var kullanici = new Kullanici
            {
                UserName = email,
                Email = email,
                AdSoyad = adSoyad
            };
            var result = await _userManager.CreateAsync(kullanici, sifre);
            if (!result.Succeeded)
            {
                ViewBag.Hata = string.Join(" ", result.Errors.Select(e => e.Description));
                return View();
            }
            await _userManager.AddToRoleAsync(kullanici, "Uye");

            // Hayvan sahibi kaydý
            var adlar = adSoyad.Split(' ', 2);
            _context.HayvanSahipleri.Add(new HayvanSahibi
            {
                KullaniciId = kullanici.Id,
                Ad = adlar.Length > 0 ? adlar[0] : adSoyad,
                Soyad = adlar.Length > 1 ? adlar[1] : string.Empty,
                Telefon = telefon
            });
            await _context.SaveChangesAsync();

            await _signInManager.SignInAsync(kullanici, false);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied() => View();
    }
}