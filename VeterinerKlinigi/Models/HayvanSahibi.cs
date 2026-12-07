using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models
{
    public class HayvanSahibi
    {
        public int Id { get; set; }

        [Display(Name = "Kullanýcý")]
        public string KullaniciId { get; set; } = string.Empty;
        public Kullanici? Kullanici { get; set; }

        [Required(ErrorMessage = "Ad zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Ad")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Soyad")]
        public string Soyad { get; set; } = string.Empty;

        [StringLength(20)]
        [Display(Name = "Telefon")]
        public string? Telefon { get; set; }

        public List<Hayvan> Hayvanlar { get; set; } = new();
    }
}  