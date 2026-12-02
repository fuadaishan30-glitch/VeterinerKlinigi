using VeterinerKlinigi.Enums;

namespace VeterinerKlinigi.DTOs
{
    public class RandevuDto
    {
        public int Id { get; set; }
        public string HayvanAdi { get; set; } = string.Empty;
        public string VeterinerAdSoyad { get; set; } = string.Empty;
        public string HizmetAdi { get; set; } = string.Empty;
        public DateTime TarihSaat { get; set; }
        public RandevuDurumu Durum { get; set; }
        public decimal Ucret { get; set; }
    }
}