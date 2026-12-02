using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services
{
    public interface IHizmetService
    {
        Task<List<Hizmet>> TumunuGetir();
        Task<Hizmet?> Getir(int id);
        Task Ekle(Hizmet hizmet);
        Task Guncelle(Hizmet hizmet);
        Task Sil(int id);
    }
}