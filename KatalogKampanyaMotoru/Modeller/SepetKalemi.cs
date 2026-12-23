using System;

namespace KatalogKampanyaMotoru.Modeller
{
    public class SepetKalemi
    {
        private Urun urun;

        private int adet;

        private decimal uygulananBirimFiyat;

        public Urun Urun
        {
            get
            {
                return urun;
            }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Urun", "Sepet kalemi için geçerli bir ürün seçilmelidir.");
                }
                urun = value;
            }
        }

        public int Adet
        {
            get
            {
                return adet;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Ürün adedi en az 1 olmalıdır.");
                }
                adet = value;
            }
        }

        public decimal UygulananBirimFiyat
        {
            get
            {
                return uygulananBirimFiyat;
            }
            set
            {
                if (value < 0m)
                {
                    throw new ArgumentException("Uygulanan birim fiyat negatif olamaz.");
                }
                uygulananBirimFiyat = Math.Round(value, 2);
            }
        }

        public SepetKalemi(Urun urun, int adet)
        {
            Urun = urun;
            Adet = adet;
            UygulananBirimFiyat = urun.Fiyat;
        }

        public decimal StandartSatirTutariHesapla()
        {
            return Math.Round(urun.Fiyat * adet, 2);
        }

        public decimal DinamikSatirTutariHesapla()
        {
            return Math.Round(uygulananBirimFiyat * adet, 2);
        }
    }
}
