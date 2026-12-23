using System;

namespace KatalogKampanyaMotoru.Modeller
{
    public class HacimBazliPromosyon : Kampanya
    {
        private int minimumAdet;

        private decimal indirimOrani;

        public int MinimumAdet
        {
            get
            {
                return minimumAdet;
            }
            set
            {
                if (value < 2)
                {
                    throw new ArgumentException("Hacim bazlı promosyonda minimum adet en az 2 olmalıdır.");
                }
                minimumAdet = value;
            }
        }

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
                    throw new ArgumentException("Promosyon indirim oranı 0 ile 100 arasında olmalıdır.");
                }
                indirimOrani = value;
            }
        }

        public override string KampanyaTuru
        {
            get
            {
                return "Hacim Bazlı Promosyon";
            }
        }

        public HacimBazliPromosyon(int id, string ad, string kuponKodu, bool aktifMi, int minimumAdet, decimal indirimOrani) : base(id, ad, kuponKodu, aktifMi)
        {
            MinimumAdet = minimumAdet;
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
            int toplamAdet = sepet.ToplamUrunAdediGetir();
            if (toplamAdet < minimumAdet)
            {
                return 0m;
            }
            decimal araToplam = sepet.DinamikAraToplamHesapla();
            decimal indirim = araToplam * (indirimOrani / 100m);
            return Math.Round(indirim, 2);
        }

        public override string KampanyaOzetiGetir()
        {
            return string.Format("{0} - {1}+ Üründe %{2:0.##} İndirim", base.KampanyaOzetiGetir(), minimumAdet, indirimOrani);
        }
    }
}
