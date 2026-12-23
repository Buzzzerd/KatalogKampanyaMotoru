using System;

namespace KatalogKampanyaMotoru.Modeller
{
    public class YuzdeIndirimKuponu : Kampanya
    {
        private decimal indirimOrani;

        public decimal IndirimOrani
        {
            get
            {
                return indirimOrani;
            }
            set
            {
                if (value <= 0m || value > 100m)
                {
                    throw new ArgumentException("İndirim oranı 0 ile 100 arasında olmalıdır.");
                }
                indirimOrani = value;
            }
        }

        public override string KampanyaTuru
        {
            get
            {
                return "Yüzde İndirim Kuponu";
            }
        }

        public YuzdeIndirimKuponu(int id, string ad, string kuponKodu, bool aktifMi, decimal indirimOrani) : base(id, ad, kuponKodu, aktifMi)
        {
            IndirimOrani = indirimOrani;
        }

        public override decimal IndirimHesapla(Sepet sepet)
        {
            if (sepet == null)
            {
                return 0m;
            }
            if (!AktifMi)
            {
                return 0m;
            }
            decimal araToplam = sepet.DinamikAraToplamHesapla();
            decimal indirim = araToplam * (indirimOrani / 100m);
            return Math.Round(indirim, 2);
        }

        public override string KampanyaOzetiGetir()
        {
            return string.Format("{0} - %{1:0.##} İndirim", base.KampanyaOzetiGetir(), indirimOrani);
        }
    }
}
