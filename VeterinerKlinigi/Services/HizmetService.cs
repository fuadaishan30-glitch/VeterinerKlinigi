using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services
{
    public class HizmetService : IHizmetService
    {
        private readonly ApplicationDbContext _context;
        public HizmetService(ApplicationDbContext context) => _context = context;

        public Task<List<Hizmet>> TumunuGetir() =>
            _context.Hizmetler.Include(h => h.Klinik).ToListAsync();

        public Task<Hizmet?> Getir(int id) =>
            _context.Hizmetler.Include(h => h.Klinik).FirstOrDefaultAsync(h => h.Id == id);

        public async Task Ekle(Hizmet hizmet)
        {
            _context.Hizmetler.Add(hizmet);
            await _context.SaveChangesAsync();
        }

        public async Task Guncelle(Hizmet hizmet)
        {
            _context.Hizmetler.Update(hizmet);
            await _context.SaveChangesAsync();
        }

        public async Task Sil(int id)
        {
            var h = await _context.Hizmetler.FindAsync(id);
            if (h != null)
            {
                _context.Hizmetler.Remove(h);
                await _context.SaveChangesAsync();
            }
        }
    }
}