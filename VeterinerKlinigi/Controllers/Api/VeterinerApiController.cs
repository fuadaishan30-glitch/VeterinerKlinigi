using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.DTOs;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers.Api
{
    [ApiController]
    [Route("api/veteriner")]
    [Authorize]
    public class VeterinerApiController : ControllerBase
    {
        private readonly IVeterinerService _veterinerService;
        public VeterinerApiController(IVeterinerService veterinerService) => _veterinerService = veterinerService;

        // GET /api/veteriner
        [HttpGet]
        public async Task<ActionResult<List<VeterinerDto>>> Tumunu()
        {
            var liste = await _veterinerService.TumunuGetir();
            var dto = liste.Select(v => new VeterinerDto
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                Uzmanlik = v.Uzmanlik,
                KlinikAdi = v.Klinik?.Ad
            }).ToList();
            return Ok(dto);
        }

        // GET /api/veteriner/5
        [HttpGet("{id}")]
        public async Task<ActionResult<VeterinerDto>> Getir(int id)
        {
            var v = await _veterinerService.Getir(id);
            if (v == null) return NotFound(new { mesaj = "Veteriner bulunamadý." });
            return Ok(new VeterinerDto
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                Uzmanlik = v.Uzmanlik,
                KlinikAdi = v.Klinik?.Ad
            });
        }

        // GET /api/veteriner/hizmet/1
        [HttpGet("hizmet/{hizmetId}")]
        public async Task<ActionResult<List<VeterinerDto>>> HizmetVeterinerleri(int hizmetId)
        {
            var liste = await _veterinerService.HizmetVeterinerleri(hizmetId);
            return Ok(liste.Select(v => new VeterinerDto
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                Uzmanlik = v.Uzmanlik,
                KlinikAdi = v.Klinik?.Ad
            }).ToList());
        }
    }
}