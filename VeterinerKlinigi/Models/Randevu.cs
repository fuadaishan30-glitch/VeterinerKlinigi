using System.ComponentModel.DataAnnotations;
using VeterinerKlinigi.Enums;

namespace VeterinerKlinigi.Models
{
    public class Randevu
    {
        public int Id { get; set; }

        [Display(Name = "Hayvan")]
        public int HayvanId { get; set; }
        public Hayvan? Hayvan { get; set; }

        [Display(Name = "Veteriner")]
        public int VeterinerId { get; set; }
        public Veteriner? Veteriner { get; set; }

        [Display(Name = "Hizmet")]
        public int HizmetId { get; set; }
        public Hizmet? Hizmet { get; set; }

        [Display(Name = "Tarih / Saat")]
        public DateTime TarihSaat { get; set; } = DateTime.Now.AddDays(1);

        [Display(Name = "Durum")]
        public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

        [StringLength(500)]
        [Display(Name = "Muayene Notu")]
        public string? MuayeneNotu { get; set; }

        [Display(Name = "Ücret")]
        public decimal Ucret { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    }
} 