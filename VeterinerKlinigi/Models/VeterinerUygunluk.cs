using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models
{
    public class VeterinerUygunluk
    {
        public int Id { get; set; }

        [Display(Name = "Veteriner")]
        public int VeterinerId { get; set; }
        public Veteriner? Veteriner { get; set; }

        [Display(Name = "Gün")]
        public DayOfWeek Gun { get; set; }

        [Display(Name = "Baþlangýç Saati")]
        public TimeSpan BaslangicSaati { get; set; } = new TimeSpan(9, 0, 0);

        [Display(Name = "Bitiþ Saati")]
        public TimeSpan BitisSaati { get; set; } = new TimeSpan(17, 0, 0);
    }
} 