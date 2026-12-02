using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services
{
    public interface IRandevuService
    {
        Task<List<Randevu>> TumunuGetir();
        Task<List<Randevu>> KullaniciRandevulari(string kullaniciId);
        Task<List<Randevu>> VeterinerRandevulari(int veterinerId);
        Task<Randevu?> Getir(int id);
        Task<(bool Basarili, string Mesaj)> Olustur(Randevu randevu);
        Task<bool> Onayla(int id);
        Task<bool> Reddet(int id);
        Task<bool> MuayeneNotuGuncelle(int id, string not);
        Task<List<string>> UygunSaatleriGetir(int veterinerId, int hizmetId, DateTime tarih);
    }
}