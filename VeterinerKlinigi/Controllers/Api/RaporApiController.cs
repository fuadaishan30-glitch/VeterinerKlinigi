using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.DTOs;
using VeterinerKlinigi.Enums;

namespace VeterinerKlinigi.Controllers.Api
{
    [ApiController]
    [Route("api/rapor")]
    [Authorize(Roles = "Admin")]
    public class RaporApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public RaporApiController(ApplicationDbContext context) => _context = context;

        // GET /api/rapor/hizmet
        [HttpGet("hizmet")]
        public async Task<ActionResult<List<HizmetRaporDto>>> HizmetRaporu()
        {
            var rapor = await _context.Randevular
                .Where(r => r.Durum == RandevuDurumu.Tamamlandi || r.Durum == RandevuDurumu.Onaylandi)
                .GroupBy(r => r.Hizmet!.Ad)
                .Select(g => new HizmetRaporDto
                {
                    HizmetAdi = g.Key,
                    RandevuSayisi = g.Count(),
                    ToplamCiro = g.Sum(x => x.Ucret)
                })
                .OrderByDescending(x => x.ToplamCiro)
                .ToListAsync();
            return Ok(rapor);
        }
    }
}