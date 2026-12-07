using ModelContextProtocol.Server;
using System.ComponentModel;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.MCP.Tools
{
    [McpServerToolType]
    public class UygunSaatlerTool
    {
        private readonly IRandevuService _randevuService;
        public UygunSaatlerTool(IRandevuService randevuService) => _randevuService = randevuService;

        [McpServerTool, Description("Belirli bir günde, seçilen hizmet için veterinerin uygun saatlerini listeler.")]
        public async Task<string> UygunSaatler(
            [Description("Hizmet ID")] int hizmetId,
            [Description("Veteriner ID")] int veterinerId,
            [Description("Tarih (yyyy-MM-dd)")] string tarih)
        {
            if (!DateTime.TryParse(tarih, out var dt))
                return "Geçersiz tarih formatý. Örnek: 2026-12-01";
            var saatler = await _randevuService.UygunSaatleriGetir(veterinerId, hizmetId, dt);
            if (!saatler.Any()) return $"{tarih} tarihinde uygun saat bulunamadý.";
            return $"Uygun saatler: {string.Join(", ", saatler)}";
        }
    }
}   