using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models.ViewModels
{
    public class RandevuOlusturViewModel
    {
        [Required(ErrorMessage = "Hayvan seçiniz.")]
        [Display(Name = "Hayvan")]
        public int HayvanId { get; set; }

        [Required(ErrorMessage = "Hizmet seçiniz.")]
        [Display(Name = "Hizmet")]
        public int HizmetId { get; set; }

        [Required(ErrorMessage = "Veteriner seçiniz.")]
        [Display(Name = "Veteriner")]
        public int VeterinerId { get; set; }

        [Required(ErrorMessage = "Tarih seçiniz.")]
        [Display(Name = "Tarih")]
        [DataType(DataType.Date)]
        public DateTime Tarih { get; set; } = DateTime.Today.AddDays(1);

        [Required(ErrorMessage = "Saat seçiniz.")]
        [Display(Name = "Saat")]
        public string Saat { get; set; } = string.Empty;

        public SelectList? Hayvanlar { get; set; }
        public SelectList? Hizmetler { get; set; }
        public SelectList? Veterinerler { get; set; }
    }
}