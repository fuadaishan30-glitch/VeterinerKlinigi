using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Enums;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<Kullanici>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await context.Database.MigrateAsync();

            // Roller
            string[] roller = { "Admin", "Veteriner", "Uye" };
            foreach (var rol in roller)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                    await roleManager.CreateAsync(new IdentityRole(rol));
            }

            // Admin kullanýcýsý
            string adminEmail = "G201210562@sakarya.edu.tr";
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                admin = new Kullanici
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    AdSoyad = "Sistem Yöneticisi"
                };
                await userManager.CreateAsync(admin, "sau");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            // Klinik
            if (!context.Klinikler.Any())
            {
                var klinik = new Klinik
                {
                    Ad = "Merkez Veteriner Kliniði",
                    Adres = "Sakarya Üniversitesi Kampüsü",
                    Telefon = "0264 000 00 00",
                    AcilisSaati = new TimeSpan(9, 0, 0),
                    KapanisSaati = new TimeSpan(18, 0, 0)
                };
                context.Klinikler.Add(klinik);
                await context.SaveChangesAsync();

                // Hizmetler
                var hizmetler = new List<Hizmet>
                {
                    new() { Ad = "Genel Muayene", SureDakika = 30, Ucret = 250, KlinikId = klinik.Id },
                    new() { Ad = "Aþý Uygulama", SureDakika = 15, Ucret = 150, KlinikId = klinik.Id },
                    new() { Ad = "Kýsýrlaþtýrma", SureDakika = 90, Ucret = 1500, KlinikId = klinik.Id },
                    new() { Ad = "Diþ Temizliði", SureDakika = 45, Ucret = 800, KlinikId = klinik.Id },
                    new() { Ad = "Týraþ ve Bakým", SureDakika = 60, Ucret = 400, KlinikId = klinik.Id }
                };
                context.Hizmetler.AddRange(hizmetler);

                // Veterinerler
                var v1 = new Veteriner { Ad = "Ahmet", Soyad = "Yýlmaz", Uzmanlik = "Küçük Hayvan", KlinikId = klinik.Id };
                var v2 = new Veteriner { Ad = "Ayþe", Soyad = "Kaya", Uzmanlik = "Cerrahi", KlinikId = klinik.Id };
                var v3 = new Veteriner { Ad = "Mehmet", Soyad = "Demir", Uzmanlik = "Dermatoloji", KlinikId = klinik.Id };
                context.Veterinerler.AddRange(v1, v2, v3);
                await context.SaveChangesAsync();

                // Uygunluklar (hafta içi 09-17)
                foreach (var v in new[] { v1, v2, v3 })
                {
                    for (int i = 1; i <= 5; i++)
                    {
                        context.VeterinerUygunluklari.Add(new VeterinerUygunluk
                        {
                            VeterinerId = v.Id,
                            Gun = (DayOfWeek)i,
                            BaslangicSaati = new TimeSpan(9, 0, 0),
                            BitisSaati = new TimeSpan(17, 0, 0)
                        });
                    }
                }
                await context.SaveChangesAsync();
            }
        }
    }
}