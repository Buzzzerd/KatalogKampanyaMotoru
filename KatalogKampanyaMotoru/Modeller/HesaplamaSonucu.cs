using System;

namespace KatalogKampanyaMotoru.Modeller
{
    public class HesaplamaSonucu
    {
        private decimal standartAraToplam;

        private decimal dinamikAraToplam;

        private decimal dinamikFiyatFarki;

        private decimal kampanyaIndirimi;

        private decimal kdvTutari;

        private decimal genelToplam;

        private string uygulananKuralAdi;

        private string uygulananKampanyaAdi;

        public decimal StandartAraToplam
        {
            get
            {
                return standartAraToplam;
            }
            set
            {
                if (value < 0m)
                {
                    throw new ArgumentException("Standart ara toplam negatif olamaz.");
                }
                standartAraToplam = value;
            }
        }

        public decimal DinamikAraToplam
        {
            get
            {
                return dinamikAraToplam;
            }
            set
            {
                if (value < 0m)
                {
                    throw new ArgumentException("Dinamik ara toplam negatif olamaz.");
                }
                dinamikAraToplam = value;
            }
        }

        public decimal DinamikFiyatFarki
        {
            get
            {
                return dinamikFiyatFarki;
            }
            set
            {
                dinamikFiyatFarki = value;
            }
        }

        public decimal KampanyaIndirimi
        {
            get
            {
                return kampanyaIndirimi;
            }
            set
            {
                if (value < 0m)
                {
                    throw new ArgumentException("Kampanya indirimi negatif olamaz.");
                }
                kampanyaIndirimi = value;
            }
        }

        public decimal KdvTutari
        {
            get
            {
                return kdvTutari;
            }
            set
            {
                if (value < 0m)
                {
                    throw new ArgumentException("KDV tutarı negatif olamaz.");
                }
                kdvTutari = value;
            }
        }

        public decimal GenelToplam
        {
            get
            {
                return genelToplam;
            }
            set
            {
                if (value < 0m)
                {
                    throw new ArgumentException("Genel toplam negatif olamaz.");
                }
                genelToplam = value;
            }
        }

        public string UygulananKuralAdi
        {
            get
            {
                return uygulananKuralAdi;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    uygulananKuralAdi = "Standart Fiyat Kuralı";
                }
                else
                {
                    uygulananKuralAdi = value.Trim();
                }
            }
        }

        public string UygulananKampanyaAdi
        {
            get
            {
                return uygulananKampanyaAdi;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    uygulananKampanyaAdi = "Kampanya Uygulanmadı";
                }
                else
                {
                    uygulananKampanyaAdi = value.Trim();
                }
            }
        }

        public HesaplamaSonucu(decimal standartAraToplam, decimal dinamikAraToplam, decimal dinamikFiyatFarki, decimal kampanyaIndirimi, decimal kdvTutari, decimal genelToplam, string uygulananKuralAdi, string uygulananKampanyaAdi)
        {
            StandartAraToplam = standartAraToplam;
            DinamikAraToplam = dinamikAraToplam;
            DinamikFiyatFarki = dinamikFiyatFarki;
            KampanyaIndirimi = kampanyaIndirimi;
            KdvTutari = kdvTutari;
            GenelToplam = genelToplam;
            UygulananKuralAdi = uygulananKuralAdi;
            UygulananKampanyaAdi = uygulananKampanyaAdi;
        }

        public string OzetMetinOlustur()
        {
            return string.Format("Kural: {0} | Kampanya: {1} | Ara Toplam: {2:N2} TL | Dinamik Fark: {3:N2} TL | İndirim: {4:N2} TL | KDV: {5:N2} TL | Genel Toplam: {6:N2} TL", uygulananKuralAdi, uygulananKampanyaAdi, standartAraToplam, dinamikFiyatFarki, kampanyaIndirimi, kdvTutari, genelToplam);
        }
    }
}
