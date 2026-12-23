using System;
using System.Collections.Generic;

namespace KatalogKampanyaMotoru.Modeller
{
    public class Sepet
    {
        private List<SepetKalemi> kalemler;

        public List<SepetKalemi> Kalemler
        {
            get
            {
                return kalemler;
            }
        }

        public Sepet()
        {
            kalemler = new List<SepetKalemi>();
        }

        public void UrunEkle(Urun urun, int adet)
        {
            if (urun == null)
            {
                throw new ArgumentNullException("urun", "Sepete eklenecek ürün seçilmelidir.");
            }
            if (adet <= 0)
            {
                throw new ArgumentException("Eklenecek adet en az 1 olmalıdır.");
            }
            SepetKalemi mevcutKalem = null;
            foreach (SepetKalemi kalem in kalemler)
            {
                if (kalem.Urun.Id == urun.Id)
                {
                    mevcutKalem = kalem;
                    break;
                }
            }
            if (mevcutKalem != null)
            {
                int yeniAdet = mevcutKalem.Adet + adet;
                if (yeniAdet > urun.Stok)
                {
                    throw new InvalidOperationException(string.Format("Yetersiz stok. Mevcut stok: {0} adet.", urun.Stok));
                }
                mevcutKalem.Adet = yeniAdet;
            }
            else
            {
                if (adet > urun.Stok)
                {
                    throw new InvalidOperationException(string.Format("Yetersiz stok. Mevcut stok: {0} adet.", urun.Stok));
                }
                SepetKalemi yeniKalem = new SepetKalemi(urun, adet);
                kalemler.Add(yeniKalem);
            }
        }

        public void UrunCikar(int urunId)
        {
            for (int i = 0; i < kalemler.Count; i++)
            {
                if (kalemler[i].Urun.Id == urunId)
                {
                    kalemler.RemoveAt(i);
                    break;
                }
            }
        }

        public void Temizle()
        {
            kalemler.Clear();
        }

        public int ToplamUrunAdediGetir()
        {
            int toplamAdet = 0;
            foreach (SepetKalemi kalem in kalemler)
            {
                toplamAdet = toplamAdet + kalem.Adet;
            }
            return toplamAdet;
        }

        public decimal StandartAraToplamHesapla()
        {
            decimal toplam = 0m;
            foreach (SepetKalemi kalem in kalemler)
            {
                toplam = toplam + kalem.StandartSatirTutariHesapla();
            }
            return Math.Round(toplam, 2);
        }

        public decimal DinamikAraToplamHesapla()
        {
            decimal toplam = 0m;
            foreach (SepetKalemi kalem in kalemler)
            {
                toplam = toplam + kalem.DinamikSatirTutariHesapla();
            }
            return Math.Round(toplam, 2);
        }
    }
}
