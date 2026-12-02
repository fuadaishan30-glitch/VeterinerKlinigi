namespace VeterinerKlinigi.DTOs
{
    public class HizmetRaporDto
    {
        public string HizmetAdi { get; set; } = string.Empty;
        public int RandevuSayisi { get; set; }
        public decimal ToplamCiro { get; set; }
    }
}