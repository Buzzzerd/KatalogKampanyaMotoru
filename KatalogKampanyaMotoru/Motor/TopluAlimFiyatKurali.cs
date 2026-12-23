using System;
using KatalogKampanyaMotoru.Arayuzler;
using KatalogKampanyaMotoru.Modeller;

namespace KatalogKampanyaMotoru.Motor
{
    public class TopluAlimFiyatKurali : IFiyatlandirmaKurali
    {
        public string KuralAdi
        {
            get
            {
                return "Toplu Alım İndirim Kuralı";
            }
        }

        public string KuralAciklamasi
        {
            get
            {
                return "Aynı üründen 3-4 adet alımda %10, 5 ve üzeri alımda %15 birim fiyat indirimi uygulanır.";
            }
        }

        public decimal BirimFiyatHesapla(Urun urun, int adet)
        {
            if (urun == null)
            {
                throw new ArgumentNullException("urun", "Fiyat hesaplamak için geçerli bir ürün gereklidir.");
            }
            if (adet <= 0)
            {
                throw new ArgumentException("Ürün adedi en az 1 olmalıdır.");
            }
            decimal hesaplananFiyat = urun.Fiyat;
            if (adet >= 5)
            {
                hesaplananFiyat = urun.Fiyat * 0.85m;
            }
            else if (adet >= 3)
            {
                hesaplananFiyat = urun.Fiyat * 0.90m;
            }
            return Math.Round(hesaplananFiyat, 2);
        }

        public override string ToString()
        {
            return KuralAdi;
        }
    }
}
