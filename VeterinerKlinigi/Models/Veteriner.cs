using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models
{
    public class Veteriner
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Ad")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Soyad")]
        public string Soyad { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Uzmanlýk Alaný")]
        public string? Uzmanlik { get; set; }

        [Display(Name = "Klinik")]
        public int KlinikId { get; set; }
        public Klinik? Klinik { get; set; }

        [Display(Name = "Kullanýcý")]
        public string? KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }

        public List<VeterinerUygunluk> Uygunluklar { get; set; } = new();
        public List<Randevu> Randevular { get; set; } = new();

        public string AdSoyad => $"{Ad} {Soyad}";
    }
} 