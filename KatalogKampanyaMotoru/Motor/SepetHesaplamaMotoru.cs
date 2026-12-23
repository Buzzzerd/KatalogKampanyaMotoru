using System;
using KatalogKampanyaMotoru.Arayuzler;
using KatalogKampanyaMotoru.Modeller;

namespace KatalogKampanyaMotoru.Motor
{
    public class SepetHesaplamaMotoru
    {
        private const decimal KdvOrani = 0.20m;

        public HesaplamaSonucu Hesapla(Sepet sepet, IFiyatlandirmaKurali fiyatKurali, Kampanya kampanya)
        {
            if (sepet == null)
            {
                throw new ArgumentNullException("sepet", "Hesaplama için geçerli bir sepet gereklidir.");
            }
            if (fiyatKurali == null)
            {
                fiyatKurali = new StandartFiyatKurali();
            }
            foreach (SepetKalemi kalem in sepet.Kalemler)
            {
                decimal dinamikBirimFiyat = fiyatKurali.BirimFiyatHesapla(kalem.Urun, kalem.Adet);
                kalem.UygulananBirimFiyat = dinamikBirimFiyat;
            }
            decimal standartAraToplam = sepet.StandartAraToplamHesapla();
            decimal dinamikAraToplam = sepet.DinamikAraToplamHesapla();
            decimal dinamikFiyatFarki = Math.Round(dinamikAraToplam - standartAraToplam, 2);
            decimal kampanyaIndirimi = 0m;
            string uygulananKampanyaAdi = "Kampanya Uygulanmadı";
            if (kampanya != null && kampanya.AktifMi)
            {
                kampanyaIndirimi = kampanya.IndirimHesapla(sepet);
                if (kampanyaIndirimi > dinamikAraToplam)
                {
                    kampanyaIndirimi = dinamikAraToplam;
                }
                uygulananKampanyaAdi = kampanya.KampanyaOzetiGetir();
            }
            decimal indirimSonrasiTutar = dinamikAraToplam - kampanyaIndirimi;
            if (indirimSonrasiTutar < 0m)
            {
                indirimSonrasiTutar = 0m;
            }
            decimal kdvTutari = Math.Round(indirimSonrasiTutar * KdvOrani, 2);
            decimal genelToplam = Math.Round(indirimSonrasiTutar + kdvTutari, 2);
            HesaplamaSonucu sonuc = new HesaplamaSonucu(standartAraToplam, dinamikAraToplam, dinamikFiyatFarki, kampanyaIndirimi, kdvTutari, genelToplam, fiyatKurali.KuralAdi, uygulananKampanyaAdi);
            return sonuc;
        }
    }
}
