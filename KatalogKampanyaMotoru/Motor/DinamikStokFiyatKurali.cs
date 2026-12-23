using System;
using KatalogKampanyaMotoru.Arayuzler;
using KatalogKampanyaMotoru.Modeller;

namespace KatalogKampanyaMotoru.Motor
{
    public class DinamikStokFiyatKurali : IFiyatlandirmaKurali
    {
        public string KuralAdi
        {
            get
            {
                return "Dinamik Stok Fiyat Kuralı";
            }
        }

        public string KuralAciklamasi
        {
            get
            {
                return "Stok 5 ve altındaysa %10 talep artışı, 30 ve üzerindeyse %5 stok eritme indirimi uygulanır.";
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
            if (urun.Stok <= 5)
            {
                hesaplananFiyat = urun.Fiyat * 1.10m;
            }
            else if (urun.Stok >= 30)
            {
                hesaplananFiyat = urun.Fiyat * 0.95m;
            }
            return Math.Round(hesaplananFiyat, 2);
        }

        public override string ToString()
        {
            return KuralAdi;
        }
    }
}
