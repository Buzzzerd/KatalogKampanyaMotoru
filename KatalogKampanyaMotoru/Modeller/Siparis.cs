using System;

namespace KatalogKampanyaMotoru.Modeller
{
    public class Siparis
    {
        private int id;

        private string tarih;

        private string fiyatKuraliAdi;

        private string kampanyaAdi;

        private decimal araToplam;

        private decimal dinamikFark;

        private decimal indirimTutari;

        private decimal kdvTutari;

        private decimal genelToplam;

        private string detayMetni;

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
                    throw new ArgumentException("Sipariş kimlik numarası negatif olamaz.");
                }
                id = value;
            }
        }

        public string Tarih
        {
            get
            {
                return tarih;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    tarih = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
                }
                else
                {
                    tarih = value.Trim();
                }
            }
        }

        public string FiyatKuraliAdi
        {
            get
            {
                return fiyatKuraliAdi;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    fiyatKuraliAdi = "Standart Fiyat Kuralı";
                }
                else
                {
                    fiyatKuraliAdi = value.Trim();
                }
            }
        }

        public string KampanyaAdi
        {
            get
            {
                return kampanyaAdi;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    kampanyaAdi = "Kampanya Uygulanmadı";
                }
                else
                {
                    kampanyaAdi = value.Trim();
                }
            }
        }

        public decimal AraToplam
        {
            get
            {
                return araToplam;
            }
            set
            {
                if (value < 0m)
                {
                    throw new ArgumentException("Sipariş ara toplamı negatif olamaz.");
                }
                araToplam = value;
            }
        }

        public decimal DinamikFark
        {
            get
            {
                return dinamikFark;
            }
            set
            {
                dinamikFark = value;
            }
        }

        public decimal IndirimTutari
        {
            get
            {
                return indirimTutari;
            }
            set
            {
                if (value < 0m)
                {
                    throw new ArgumentException("İndirim tutarı negatif olamaz.");
                }
                indirimTutari = value;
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

        public string DetayMetni
        {
            get
            {
                return detayMetni;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    detayMetni = "Sipariş kalemi detayı bulunamadı.";
                }
                else
                {
                    detayMetni = value.Trim();
                }
            }
        }

        public Siparis(int id, string tarih, string fiyatKuraliAdi, string kampanyaAdi, decimal araToplam, decimal dinamikFark, decimal indirimTutari, decimal kdvTutari, decimal genelToplam, string detayMetni)
        {
            Id = id;
            Tarih = tarih;
            FiyatKuraliAdi = fiyatKuraliAdi;
            KampanyaAdi = kampanyaAdi;
            AraToplam = araToplam;
            DinamikFark = dinamikFark;
            IndirimTutari = indirimTutari;
            KdvTutari = kdvTutari;
            GenelToplam = genelToplam;
            DetayMetni = detayMetni;
        }
    }
}
