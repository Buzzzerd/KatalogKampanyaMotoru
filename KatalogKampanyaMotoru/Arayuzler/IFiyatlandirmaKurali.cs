using KatalogKampanyaMotoru.Modeller;

namespace KatalogKampanyaMotoru.Arayuzler
{
    public interface IFiyatlandirmaKurali
    {
        string KuralAdi { get; }

        string KuralAciklamasi { get; }

        decimal BirimFiyatHesapla(Urun urun, int adet);
    }
}
