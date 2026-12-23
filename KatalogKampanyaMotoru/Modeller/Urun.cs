using System;

namespace KatalogKampanyaMotoru.Modeller
{
    public class Urun
    {
        private int id;

        private string ad;

        private int kategoriId;

        private string kategoriAdi;

        private decimal fiyat;

        private int stok;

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
                    throw new ArgumentException("Ürün kimlik numarası negatif olamaz.");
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
                    throw new ArgumentException("Ürün adı boş bırakılamaz.");
                }
                ad = value.Trim();
            }
        }

        public int KategoriId
        {
            get
            {
                return kategoriId;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Ürün mutlaka geçerli bir kategoriye bağlı olmalıdır.");
                }
                kategoriId = value;
            }
        }

        public string KategoriAdi
        {
            get
            {
                return kategoriAdi;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    kategoriAdi = "Belirtilmedi";
                }
                else
                {
                    kategoriAdi = value.Trim();
                }
            }
        }

        public decimal Fiyat
        {
            get
            {
                return fiyat;
            }
            set
            {
                if (value < 0m)
                {
                    throw new ArgumentException("Ürün fiyatı sıfırdan küçük olamaz.");
                }
                fiyat = value;
            }
        }

        public int Stok
        {
            get
            {
                return stok;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Stok miktarı negatif olamaz.");
                }
                stok = value;
            }
        }

        public Urun(int id, string ad, int kategoriId, string kategoriAdi, decimal fiyat, int stok)
        {
            Id = id;
            Ad = ad;
            KategoriId = kategoriId;
            KategoriAdi = kategoriAdi;
            Fiyat = fiyat;
            Stok = stok;
        }

        public string UrunEtiketiOlustur()
        {
            return string.Format("{0} - {1:N2} TL (Stok: {2})", ad, fiyat, stok);
        }

        public override string ToString()
        {
            return UrunEtiketiOlustur();
        }
    }
}
