namespace VeterinerKlinigi.DTOs
{
    public class AsiKaydiDto
    {
        public int Id { get; set; }
        public string AsiAdi { get; set; } = string.Empty;
        public DateTime YapilmaTarihi { get; set; }
        public DateTime? SonrakiDozTarihi { get; set; }
        public bool Yaklasan { get; set; }
    }
}