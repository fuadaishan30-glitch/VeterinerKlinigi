using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Models.ViewModels
{
    public class RandevuListeViewModel
    {
        public List<Randevu> Randevular { get; set; } = new();
        public string Baslik { get; set; } = "Randevular";
    }
}