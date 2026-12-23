using System;
using KatalogKampanyaMotoru.Arayuzler;
using KatalogKampanyaMotoru.Modeller;

namespace KatalogKampanyaMotoru.Motor
{
    public class StandartFiyatKurali : IFiyatlandirmaKurali
    {
        public string KuralAdi
        {
            get
            {
                return "Standart Fiyat Kuralı";
            }
        }

        public string KuralAciklamasi
        {
            get
            {
                return "Ürünler katalogdaki standart birim fiyatından hesaplanır.";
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
            return Math.Round(urun.Fiyat, 2);
        }

        public override string ToString()
        {
            return KuralAdi;
        }
    }
}
