using System;

namespace KatalogKampanyaMotoru.Modeller
{
    public abstract class Kampanya
    {
        private int id;

        private string ad;

        private string kuponKodu;

        private bool aktifMi;

        public int Id
        {
            get
            {
                return id;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Kampanya kimlik numarası negatif olamaz.");
                }
                id = value;
            }
        }

        public string Ad
        {
            get
            {
                return ad;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Kampanya adı boş bırakılamaz.");
                }
                ad = value.Trim();
            }
        }

        public string KuponKodu
        {
            get
            {
                return kuponKodu;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Kupon kodu boş bırakılamaz.");
                }
                kuponKodu = value.Trim().ToUpperInvariant();
            }
        }

        public bool AktifMi
        {
            get
            {
                return aktifMi;
            }
            set
            {
                aktifMi = value;
            }
        }

        public abstract string KampanyaTuru { get; }

        protected Kampanya(int id, string ad, string kuponKodu, bool aktifMi)
        {
            Id = id;
            Ad = ad;
            KuponKodu = kuponKodu;
            AktifMi = aktifMi;
        }

        public abstract decimal IndirimHesapla(Sepet sepet);

        public virtual string KampanyaOzetiGetir()
        {
            string durumMetni;
            if (aktifMi)
            {
                durumMetni = "Aktif";
            }
            else
            {
                durumMetni = "Pasif";
            }
            return string.Format("{0} [{1}] ({2})", ad, kuponKodu, durumMetni);
        }

        public override string ToString()
        {
            return KampanyaOzetiGetir();
        }
    }
}
