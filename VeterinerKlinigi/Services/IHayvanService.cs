using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services
{
    public interface IHayvanService
    {
        Task<List<Hayvan>> KullaniciHayvanlari(string kullaniciId);
        Task<Hayvan?> Getir(int id);
        Task Ekle(Hayvan hayvan);
        Task Guncelle(Hayvan hayvan);
        Task Sil(int id);
        Task<bool> SahipMi(int hayvanId, string kullaniciId);
        Task<List<AsiKaydi>> AsiKayitlari(int hayvanId);
        Task AsiEkle(AsiKaydi asi);
        Task AsiSil(int asiId);
    }
}