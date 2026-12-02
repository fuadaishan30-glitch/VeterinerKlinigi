using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services
{
    public class HayvanService : IHayvanService
    {
        private readonly ApplicationDbContext _context;
        public HayvanService(ApplicationDbContext context) => _context = context;

        public async Task<List<Hayvan>> KullaniciHayvanlari(string kullaniciId)
        {
            var sahip = await _context.HayvanSahipleri
                .FirstOrDefaultAsync(s => s.KullaniciId == kullaniciId);
            if (sahip == null) return new List<Hayvan>();
            return await _context.Hayvanlar
                .Where(h => h.HayvanSahibiId == sahip.Id)
                .Include(h => h.AsiKayitlari)
                .ToListAsync();
        }

        public Task<Hayvan?> Getir(int id) =>
            _context.Hayvanlar
                .Include(h => h.HayvanSahibi)
                .Include(h => h.AsiKayitlari)
                .FirstOrDefaultAsync(h => h.Id == id);

        public async Task Ekle(Hayvan hayvan)
        {
            _context.Hayvanlar.Add(hayvan);
            await _context.SaveChangesAsync();
        }

        public async Task Guncelle(Hayvan hayvan)
        {
            _context.Hayvanlar.Update(hayvan);
            await _context.SaveChangesAsync();
        }

        public async Task Sil(int id)
        {
            var h = await _context.Hayvanlar.FindAsync(id);
            if (h != null)
            {
                _context.Hayvanlar.Remove(h);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> SahipMi(int hayvanId, string kullaniciId)
        {
            var h = await _context.Hayvanlar
                .Include(x => x.HayvanSahibi)
                .FirstOrDefaultAsync(x => x.Id == hayvanId);
            return h != null && h.HayvanSahibi!.KullaniciId == kullaniciId;
        }

        public Task<List<AsiKaydi>> AsiKayitlari(int hayvanId) =>
            _context.AsiKayitlari
                .Where(a => a.HayvanId == hayvanId)
                .OrderByDescending(a => a.YapilmaTarihi)
                .ToListAsync();

        public async Task AsiEkle(AsiKaydi asi)
        {
            _context.AsiKayitlari.Add(asi);
            await _context.SaveChangesAsync();
        }

        public async Task AsiSil(int asiId)
        {
            var a = await _context.AsiKayitlari.FindAsync(asiId);
            if (a != null)
            {
                _context.AsiKayitlari.Remove(a);
                await _context.SaveChangesAsync();
            }
        }
    }
}