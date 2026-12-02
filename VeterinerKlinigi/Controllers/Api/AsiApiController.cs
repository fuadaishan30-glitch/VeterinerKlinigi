using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.DTOs;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers.Api
{
    [ApiController]
    [Route("api/asi")]
    [Authorize]
    public class AsiApiController : ControllerBase
    {
        private readonly IHayvanService _hayvanService;
        public AsiApiController(IHayvanService hayvanService) => _hayvanService = hayvanService;

        // GET /api/asi/5
        [HttpGet("{hayvanId}")]
        public async Task<ActionResult<List<AsiKaydiDto>>> HayvanAsilari(int hayvanId)
        {
            var hayvan = await _hayvanService.Getir(hayvanId);
            if (hayvan == null) return NotFound(new { mesaj = "Hayvan bulunamadý." });

            var asilar = await _hayvanService.AsiKayitlari(hayvanId);
            var dto = asilar.Select(a => new AsiKaydiDto
            {
                Id = a.Id,
                AsiAdi = a.AsiAdi,
                YapilmaTarihi = a.YapilmaTarihi,
                SonrakiDozTarihi = a.SonrakiDozTarihi,
                Yaklasan = a.SonrakiDozTarihi.HasValue && a.SonrakiDozTarihi.Value >= DateTime.Today
            }).ToList();
            return Ok(dto);
        }
    }
}