using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Enums;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services
{
    public class RandevuService : IRandevuService
    {
        private readonly ApplicationDbContext _context;
        public RandevuService(ApplicationDbContext context) => _context = context;

        public Task<List<Randevu>> TumunuGetir() =>
            _context.Randevular
                .Include(r => r.Hayvan)
                .Include(r => r.Veteriner)
                .Include(r => r.Hizmet)
                .OrderByDescending(r => r.TarihSaat)
                .ToListAsync();

        public async Task<List<Randevu>> KullaniciRandevulari(string kullaniciId)
        {
            var sahip = await _context.HayvanSahipleri
                .FirstOrDefaultAsync(s => s.KullaniciId == kullaniciId);
            if (sahip == null) return new List<Randevu>();

            return await _context.Randevular
                .Include(r => r.Hayvan)
                .Include(r => r.Veteriner)
                .Include(r => r.Hizmet)
                .Where(r => r.Hayvan!.HayvanSahibiId == sahip.Id)
                .OrderByDescending(r => r.TarihSaat)
                .ToListAsync();
        }

        public Task<List<Randevu>> VeterinerRandevulari(int veterinerId) =>
            _context.Randevular
                .Include(r => r.Hayvan).ThenInclude(h => h!.HayvanSahibi)
                .Include(r => r.Hizmet)
                .Where(r => r.VeterinerId == veterinerId)
                .OrderByDescending(r => r.TarihSaat)
                .ToListAsync();

        public Task<Randevu?> Getir(int id) =>
            _context.Randevular
                .Include(r => r.Hayvan)
                .Include(r => r.Veteriner)
                .Include(r => r.Hizmet)
                .FirstOrDefaultAsync(r => r.Id == id);

        public async Task<(bool Basarili, string Mesaj)> Olustur(Randevu randevu)
        {
            var hizmet = await _context.Hizmetler.FindAsync(randevu.HizmetId);
            if (hizmet == null) return (false, "Hizmet bulunamadı.");

            var veteriner = await _context.Veterinerler.FindAsync(randevu.VeterinerId);
            if (veteriner == null) return (false, "Veteriner bulunamadı.");

            // ✅ Uygunluk kontrolü - veriyi çek, C# tarafında filtrele
            var gun = randevu.TarihSaat.DayOfWeek;
            var saat = randevu.TarihSaat.TimeOfDay;

            var tumUygunluklar = await _context.VeterinerUygunluklari
                .Where(u => u.VeterinerId == randevu.VeterinerId)
                .ToListAsync();

            var uygunluk = tumUygunluklar.FirstOrDefault(u =>
                u.Gun == gun &&
                saat >= u.BaslangicSaati &&
                saat < u.BitisSaati);

            if (uygunluk == null)
                return (false, "Seçilen saat veterinerin çalışma saatleri dışında.");

            // ✅ Çakışma kontrolü
            var bitis = randevu.TarihSaat.AddMinutes(hizmet.SureDakika);
            var cakisanlar = await _context.Randevular
                .Include(r => r.Hizmet)
                .Where(r => r.VeterinerId == randevu.VeterinerId
                         && r.Durum != RandevuDurumu.Reddedildi
                         && r.Durum != RandevuDurumu.Tamamlandi)
                .ToListAsync();

            foreach (var c in cakisanlar)
            {
                var cBitis = c.TarihSaat.AddMinutes(c.Hizmet!.SureDakika);
                if (randevu.TarihSaat < cBitis && bitis > c.TarihSaat)
                    return (false, $"Bu saatte çakışan randevu var ({c.TarihSaat:HH:mm}).");
            }

            randevu.Ucret = hizmet.Ucret;
            randevu.Durum = RandevuDurumu.Bekliyor;
            _context.Randevular.Add(randevu);
            await _context.SaveChangesAsync();
            return (true, "Randevu başarıyla oluşturuldu. Onay bekleniyor.");
        }

        public async Task<bool> Onayla(int id)
        {
            var r = await _context.Randevular.FindAsync(id);
            if (r == null) return false;
            r.Durum = RandevuDurumu.Onaylandi;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Reddet(int id)
        {
            var r = await _context.Randevular.FindAsync(id);
            if (r == null) return false;
            r.Durum = RandevuDurumu.Reddedildi;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MuayeneNotuGuncelle(int id, string not)
        {
            var r = await _context.Randevular.FindAsync(id);
            if (r == null) return false;
            r.MuayeneNotu = not;
            r.Durum = RandevuDurumu.Tamamlandi;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<string>> UygunSaatleriGetir(int veterinerId, int hizmetId, DateTime tarih)
        {
            var sonuc = new List<string>();
            var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
            if (hizmet == null) return sonuc;

            // ✅ Çalışma saatlerini C# tarafında filtrele
            var gun = tarih.DayOfWeek;
            var tumUygunluklar = await _context.VeterinerUygunluklari
                .Where(u => u.VeterinerId == veterinerId)
                .ToListAsync();

            var uygunluk = tumUygunluklar.FirstOrDefault(u => u.Gun == gun);
            if (uygunluk == null) return sonuc;

            // ✅ O günkü mevcut randevuları çek
            var mevcut = await _context.Randevular
                .Include(r => r.Hizmet)
                .Where(r => r.VeterinerId == veterinerId
                         && r.Durum != RandevuDurumu.Reddedildi
                         && r.Durum != RandevuDurumu.Tamamlandi)
                .ToListAsync();

            // Tarih filtresi C# tarafında
            mevcut = mevcut.Where(r => r.TarihSaat.Date == tarih.Date).ToList();

            var baslangic = tarih.Date + uygunluk.BaslangicSaati;
            var bitis = tarih.Date + uygunluk.BitisSaati;

            for (var t = baslangic; t.AddMinutes(hizmet.SureDakika) <= bitis; t = t.AddMinutes(30))
            {
                var tBitis = t.AddMinutes(hizmet.SureDakika);
                bool cakisma = mevcut.Any(m =>
                {
                    var mBitis = m.TarihSaat.AddMinutes(m.Hizmet!.SureDakika);
                    return t < mBitis && tBitis > m.TarihSaat;
                });
                if (!cakisma) sonuc.Add(t.ToString("HH:mm"));
            }
            return sonuc;
        }
    }
}