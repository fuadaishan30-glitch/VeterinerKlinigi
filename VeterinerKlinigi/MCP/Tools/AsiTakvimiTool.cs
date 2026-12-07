using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using System.ComponentModel;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.MCP.Tools
{
    [McpServerToolType]
    public class AsiTakvimiTool
    {
        private readonly IHayvanService _hayvanService;
        private readonly ApplicationDbContext _context;

        public AsiTakvimiTool(IHayvanService hayvanService, ApplicationDbContext context)
        {
            _hayvanService = hayvanService;
            _context = context;
        }
         
        [McpServerTool, Description("Bir hayvanın geçmiş ve yaklaşan aşılarını döner.")]
        public async Task<string> AsiTakvimi([Description("Hayvan adı")] string hayvanAdi)
        {
            var hayvan = await _context.Hayvanlar.FirstOrDefaultAsync(h => h.Ad == hayvanAdi);
            if (hayvan == null) return $"{hayvanAdi} adlı hayvan bulunamadı.";

            var asilar = await _hayvanService.AsiKayitlari(hayvan.Id);
            if (!asilar.Any()) return $"{hayvanAdi} için kayıtlı aşı yok.";

            var metin = $"🐾 {hayvanAdi} aşı geçmişi:\n";
            foreach (var a in asilar)
            {
                metin += $"- {a.AsiAdi}: {a.YapilmaTarihi:dd.MM.yyyy}";
                if (a.SonrakiDozTarihi.HasValue)
                    metin += $" (Sonraki doz: {a.SonrakiDozTarihi.Value:dd.MM.yyyy})";
                metin += "\n";
            }
            return metin;
        }
    }
}