using System.ComponentModel.DataAnnotations;
using VeterinerKlinigi.Enums;

namespace VeterinerKlinigi.Models
{
    public class Hayvan
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hayvan adý zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Hayvan Adý")]
        public string Ad { get; set; } = string.Empty;

        [Display(Name = "Türü")]
        public HayvanTuru Tur { get; set; }

        [StringLength(50)]
        [Display(Name = "Irký")]
        public string? Irk { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Doðum Tarihi")]
        public DateTime DogumTarihi { get; set; } = DateTime.Today;

        [Range(0, 500, ErrorMessage = "Kilo geçersiz.")]
        [Display(Name = "Kilo (kg)")]
        public double Kilo { get; set; }

        [Display(Name = "Fotoðraf")]
        public string? FotografYolu { get; set; }

        [Display(Name = "Hayvan Sahibi")]
        public int HayvanSahibiId { get; set; }
        public HayvanSahibi? HayvanSahibi { get; set; }

        public List<AsiKaydi> AsiKayitlari { get; set; } = new();
        public List<Randevu> Randevular { get; set; } = new();
    }
}