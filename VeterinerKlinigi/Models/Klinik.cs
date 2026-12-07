using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models
{
    public class Klinik
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Klinik adý zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Klinik Adý")]
        public string Ad { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Adres")]
        public string? Adres { get; set; }

        [StringLength(20)]
        [Display(Name = "Telefon")]
        public string? Telefon { get; set; }

        [Display(Name = "Açýlýþ Saati")]
        public TimeSpan AcilisSaati { get; set; } = new TimeSpan(9, 0, 0);

        [Display(Name = "Kapanýþ Saati")]
        public TimeSpan KapanisSaati { get; set; } = new TimeSpan(18, 0, 0);

        public List<Hizmet> Hizmetler { get; set; } = new();
        public List<Veteriner> Veterinerler { get; set; } = new();
    }
}  