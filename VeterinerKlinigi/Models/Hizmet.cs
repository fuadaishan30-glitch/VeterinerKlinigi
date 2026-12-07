using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models
{
    public class Hizmet
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hizmet adý zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Hizmet Adý")]
        public string Ad { get; set; } = string.Empty;

        [Range(5, 300, ErrorMessage = "Süre 5-300 dakika arasýnda olmalýdýr.")]
        [Display(Name = "Süre (Dakika)")]
        public int SureDakika { get; set; } = 30;

        [Range(0, 100000, ErrorMessage = "Ücret geçersiz.")]
        [Display(Name = "Ücret (TL)")]
        public decimal Ucret { get; set; }

        [Display(Name = "Klinik")]
        public int KlinikId { get; set; }
        public Klinik? Klinik { get; set; }

        public List<Randevu> Randevular { get; set; } = new();
    }
}  