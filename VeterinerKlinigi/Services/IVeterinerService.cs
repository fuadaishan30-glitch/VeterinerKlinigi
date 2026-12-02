using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services
{
    public interface IVeterinerService
    {
        Task<List<Veteriner>> TumunuGetir();
        Task<Veteriner?> Getir(int id);
        Task Ekle(Veteriner veteriner);
        Task Guncelle(Veteriner veteriner);
        Task Sil(int id);
        Task<List<Veteriner>> HizmetVeterinerleri(int hizmetId);
    }
}