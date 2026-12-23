using System;

namespace KatalogKampanyaMotoru.Modeller
{
    public class SabitTutarKuponu : Kampanya
    {
        private decimal indirimTutari;

        private decimal minimumSepetTutari;

        public decimal IndirimTutari
        {
            get
            {
                return indirimTutari;
            }
            set
            {
                if (value <= 0m)
                {
                    throw new ArgumentException("Sabit indirim tutarı sıfırdan büyük olmalıdır.");
                }
                indirimTutari = value;
            }
        }

        public decimal MinimumSepetTutari
        {
            get
            {
                return minimumSepetTutari;
            }
            set
            {
                if (value < 0m)
                {
                    throw new ArgumentException("Minimum sepet tutarı negatif olamaz.");
                }
                minimumSepetTutari = value;
            }
        }

        public override string KampanyaTuru
        {
            get
            {
                return "Sabit Tutar Kuponu";
            }
        }

        public SabitTutarKuponu(int id, string ad, string kuponKodu, bool aktifMi, decimal indirimTutari, decimal minimumSepetTutari) : base(id, ad, kuponKodu, aktifMi)
        {
            IndirimTutari = indirimTutari;
            MinimumSepetTutari = minimumSepetTutari;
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
            if (araToplam < minimumSepetTutari)
            {
                return 0m;
            }
            if (indirimTutari > araToplam)
            {
                return Math.Round(araToplam, 2);
            }
            return Math.Round(indirimTutari, 2);
        }

        public override string KampanyaOzetiGetir()
        {
            return string.Format("{0} - {1:N2} TL İndirim (Min: {2:N2} TL)", base.KampanyaOzetiGetir(), indirimTutari, minimumSepetTutari);
        }
    }
}
