using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services
{
    public class VeterinerService : IVeterinerService
    {
        private readonly ApplicationDbContext _context;
        public VeterinerService(ApplicationDbContext context) => _context = context;

        public Task<List<Veteriner>> TumunuGetir() =>
            _context.Veterinerler.Include(v => v.Klinik).ToListAsync();

        public Task<Veteriner?> Getir(int id) =>
            _context.Veterinerler.Include(v => v.Klinik)
                .Include(v => v.Uygunluklar)
                .FirstOrDefaultAsync(v => v.Id == id);

        public async Task Ekle(Veteriner veteriner)
        {
            _context.Veterinerler.Add(veteriner);
            await _context.SaveChangesAsync();
        }

        public async Task Guncelle(Veteriner veteriner)
        {
            _context.Veterinerler.Update(veteriner);
            await _context.SaveChangesAsync();
        }

        public async Task Sil(int id)
        {
            var v = await _context.Veterinerler.FindAsync(id);
            if (v != null)
            {
                _context.Veterinerler.Remove(v);
                await _context.SaveChangesAsync();
            }
        }

        public Task<List<Veteriner>> HizmetVeterinerleri(int hizmetId) =>
            _context.Veterinerler
                .Include(v => v.Klinik)
                .Where(v => v.Klinik!.Hizmetler.Any(h => h.Id == hizmetId))
                .ToListAsync();
    }
}