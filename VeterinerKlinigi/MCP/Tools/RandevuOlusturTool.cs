using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using System.ComponentModel;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.MCP.Tools
{
    [McpServerToolType]
    public class RandevuOlusturTool
    {
        private readonly IRandevuService _randevuService;
        private readonly ApplicationDbContext _context;

        public RandevuOlusturTool(IRandevuService randevuService, ApplicationDbContext context)
        {
            _randevuService = randevuService;
            _context = context;
        }

        [McpServerTool, Description("Yeni bir randevu oluþturur (durum: Bekliyor). Çakýþma varsa nedenini açýklar.")]
        public async Task<string> RandevuOlustur(
            [Description("Hayvan adý")] string hayvanAdi,
            [Description("Hizmet ID")] int hizmetId,
            [Description("Veteriner ID")] int veterinerId,
            [Description("Tarih ve saat (yyyy-MM-dd HH:mm)")] string tarihSaat)
        {
            var hayvan = await _context.Hayvanlar.FirstOrDefaultAsync(h => h.Ad == hayvanAdi);
            if (hayvan == null) return $"{hayvanAdi} adlý hayvan bulunamadý.";

            if (!DateTime.TryParse(tarihSaat, out var dt))
                return "Geçersiz tarih/saat formatý. Örnek: 2026-12-01 14:30";
             
            var randevu = new Randevu
            {
                HayvanId = hayvan.Id,
                HizmetId = hizmetId,
                VeterinerId = veterinerId,
                TarihSaat = dt
            };

            var (ok, mesaj) = await _randevuService.Olustur(randevu);
            return mesaj;
        }
    }
}