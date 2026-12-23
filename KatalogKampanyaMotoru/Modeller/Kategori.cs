using System;

namespace KatalogKampanyaMotoru.Modeller
{
    public class Kategori
    {
        private int id;

        private string ad;

        private int ustKategoriId;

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
                    throw new ArgumentException("Kategori kimlik numarası negatif olamaz.");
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
                    throw new ArgumentException("Kategori adı boş bırakılamaz.");
                }
                ad = value.Trim();
            }
        }

        public int UstKategoriId
        {
            get
            {
                return ustKategoriId;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Üst kategori kimlik numarası negatif olamaz.");
                }
                ustKategoriId = value;
            }
        }

        public Kategori(int id, string ad, int ustKategoriId)
        {
            Id = id;
            Ad = ad;
            UstKategoriId = ustKategoriId;
        }

        public override string ToString()
        {
            return ad;
        }
    }
}
