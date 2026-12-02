using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models
{
    public class AsiKaydi
    {
        public int Id { get; set; }

        [Display(Name = "Hayvan")]
        public int HayvanId { get; set; }
        public Hayvan? Hayvan { get; set; }

        [Required(ErrorMessage = "Aþý adý zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Aþý Adý")]
        public string AsiAdi { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Yapýlma Tarihi")]
        public DateTime YapilmaTarihi { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Sonraki Doz Tarihi")]
        public DateTime? SonrakiDozTarihi { get; set; }
    }
}