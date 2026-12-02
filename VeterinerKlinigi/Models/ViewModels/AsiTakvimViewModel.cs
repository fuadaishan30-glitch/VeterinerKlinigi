namespace VeterinerKlinigi.Models.ViewModels
{
    public class AsiTakvimViewModel
    {
        public string HayvanAdi { get; set; } = string.Empty;
        public List<AsiSatiri> Gecmis { get; set; } = new();
        public List<AsiSatiri> Yaklasan { get; set; } = new();

        public class AsiSatiri
        {
            public string AsiAdi { get; set; } = string.Empty;
            public DateTime Tarih { get; set; }
        }
    }
}