using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using KatalogKampanyaMotoru.Modeller;

namespace KatalogKampanyaMotoru.Veritabani
{
    public class VeritabaniYoneticisi
    {
        private string veritabaniYolu;

        private string baglantiCumlesi;

        public VeritabaniYoneticisi()
        {
            veritabaniYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "KatalogVeritabani.db");
            baglantiCumlesi = string.Format("Data Source={0};Version=3;Foreign Keys=True;", veritabaniYolu);
        }

        private SQLiteConnection BaglantiOlustur()
        {
            SQLiteConnection baglanti = new SQLiteConnection(baglantiCumlesi);
            return baglanti;
        }

        public void VeritabaniniHazirla()
        {
            if (!File.Exists(veritabaniYolu))
            {
                SQLiteConnection.CreateFile(veritabaniYolu);
            }
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                TablolariOlustur(baglanti);
                OrnekVerileriYukle(baglanti);
            }
        }

        private void TablolariOlustur(SQLiteConnection baglanti)
        {
            string sqlKategoriler = "CREATE TABLE IF NOT EXISTS Kategoriler (Id INTEGER PRIMARY KEY AUTOINCREMENT, Ad TEXT NOT NULL, UstKategoriId INTEGER NOT NULL DEFAULT 0);";
            KomutCalistir(baglanti, sqlKategoriler);

            string sqlUrunler = "CREATE TABLE IF NOT EXISTS Urunler (Id INTEGER PRIMARY KEY AUTOINCREMENT, Ad TEXT NOT NULL, KategoriId INTEGER NOT NULL, Fiyat REAL NOT NULL, Stok INTEGER NOT NULL, FOREIGN KEY (KategoriId) REFERENCES Kategoriler(Id));";
            KomutCalistir(baglanti, sqlUrunler);

            string sqlKampanyalar = "CREATE TABLE IF NOT EXISTS Kampanyalar (Id INTEGER PRIMARY KEY AUTOINCREMENT, Ad TEXT NOT NULL, KuponKodu TEXT NOT NULL UNIQUE, Tur TEXT NOT NULL, Deger1 REAL NOT NULL, Deger2 REAL NOT NULL, AktifMi INTEGER NOT NULL);";
            KomutCalistir(baglanti, sqlKampanyalar);

            string sqlSiparisler = "CREATE TABLE IF NOT EXISTS Siparisler (Id INTEGER PRIMARY KEY AUTOINCREMENT, Tarih TEXT NOT NULL, FiyatKuraliAdi TEXT NOT NULL, KampanyaAdi TEXT NOT NULL, AraToplam REAL NOT NULL, DinamikFark REAL NOT NULL, IndirimTutari REAL NOT NULL, KdvTutari REAL NOT NULL, GenelToplam REAL NOT NULL, DetayMetni TEXT NOT NULL);";
            KomutCalistir(baglanti, sqlSiparisler);
        }

        private void KomutCalistir(SQLiteConnection baglanti, string sql)
        {
            using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
            {
                komut.ExecuteNonQuery();
            }
        }

        private void OrnekVerileriYukle(SQLiteConnection baglanti)
        {
            int kategoriSayisi = TekSayiGetir(baglanti, "SELECT COUNT(*) FROM Kategoriler;");
            if (kategoriSayisi == 0)
            {
                int elektronikId = OrnekKategoriEkle(baglanti, "Elektronik", 0);
                int bilgisayarId = OrnekKategoriEkle(baglanti, "Bilgisayar", elektronikId);
                int aksesuarId = OrnekKategoriEkle(baglanti, "Aksesuar", elektronikId);
                int giyimId = OrnekKategoriEkle(baglanti, "Giyim", 0);
                int ustGiyimId = OrnekKategoriEkle(baglanti, "Üst Giyim", giyimId);
                int ayakkabiId = OrnekKategoriEkle(baglanti, "Ayakkabı", giyimId);

                OrnekUrunEkle(baglanti, "Dizüstü Bilgisayar Pro 15", bilgisayarId, 28500m, 4);
                OrnekUrunEkle(baglanti, "Oyuncu Bilgisayarı X1", bilgisayarId, 36000m, 3);
                OrnekUrunEkle(baglanti, "Kablosuz Optik Mouse", aksesuarId, 750m, 40);
                OrnekUrunEkle(baglanti, "Mekanik Klavye RGB", aksesuarId, 1850m, 12);
                OrnekUrunEkle(baglanti, "Pamuklu Oversize Tişört", ustGiyimId, 450m, 50);
                OrnekUrunEkle(baglanti, "Kapüşonlu Sweatshirt", ustGiyimId, 950m, 18);
                OrnekUrunEkle(baglanti, "Koşu Ayakkabısı Air", ayakkabiId, 2400m, 5);
            }

            int kampanyaSayisi = TekSayiGetir(baglanti, "SELECT COUNT(*) FROM Kampanyalar;");
            if (kampanyaSayisi == 0)
            {
                OrnekKampanyaEkle(baglanti, "Hoş Geldin %15 İndirim", "HOSGELDIN15", "YUZDE", 15m, 0m, 1);
                OrnekKampanyaEkle(baglanti, "Sepette 250 TL İndirim", "INDIRIM250", "SABIT", 250m, 1500m, 1);
                OrnekKampanyaEkle(baglanti, "3+ Üründe %20 Hacim İndirimi", "HACIM20", "HACIM", 20m, 3m, 1);
            }
        }

        private int OrnekKategoriEkle(SQLiteConnection baglanti, string ad, int ustKategoriId)
        {
            string sql = "INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES (@ad, @ustId); SELECT last_insert_rowid();";
            using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@ad", ad);
                komut.Parameters.AddWithValue("@ustId", ustKategoriId);
                object sonuc = komut.ExecuteScalar();
                return Convert.ToInt32(sonuc);
            }
        }

        private void OrnekUrunEkle(SQLiteConnection baglanti, string ad, int kategoriId, decimal fiyat, int stok)
        {
            string sql = "INSERT INTO Urunler (Ad, KategoriId, Fiyat, Stok) VALUES (@ad, @kategoriId, @fiyat, @stok);";
            using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@ad", ad);
                komut.Parameters.AddWithValue("@kategoriId", kategoriId);
                komut.Parameters.AddWithValue("@fiyat", fiyat);
                komut.Parameters.AddWithValue("@stok", stok);
                komut.ExecuteNonQuery();
            }
        }

        private void OrnekKampanyaEkle(SQLiteConnection baglanti, string ad, string kod, string tur, decimal deger1, decimal deger2, int aktifMi)
        {
            string sql = "INSERT INTO Kampanyalar (Ad, KuponKodu, Tur, Deger1, Deger2, AktifMi) VALUES (@ad, @kod, @tur, @deger1, @deger2, @aktifMi);";
            using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@ad", ad);
                komut.Parameters.AddWithValue("@kod", kod);
                komut.Parameters.AddWithValue("@tur", tur);
                komut.Parameters.AddWithValue("@deger1", deger1);
                komut.Parameters.AddWithValue("@deger2", deger2);
                komut.Parameters.AddWithValue("@aktifMi", aktifMi);
                komut.ExecuteNonQuery();
            }
        }

        private int TekSayiGetir(SQLiteConnection baglanti, string sql)
        {
            using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
            {
                object sonuc = komut.ExecuteScalar();
                return Convert.ToInt32(sonuc);
            }
        }

        public List<Kategori> KategorileriGetir()
        {
            List<Kategori> kategoriler = new List<Kategori>();
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sql = "SELECT Id, Ad, UstKategoriId FROM Kategoriler ORDER BY UstKategoriId, Ad;";
                using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
                {
                    using (SQLiteDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            int id = Convert.ToInt32(okuyucu["Id"]);
                            string ad = Convert.ToString(okuyucu["Ad"]);
                            int ustKategoriId = Convert.ToInt32(okuyucu["UstKategoriId"]);
                            Kategori kategori = new Kategori(id, ad, ustKategoriId);
                            kategoriler.Add(kategori);
                        }
                    }
                }
            }
            return kategoriler;
        }

        public void KategoriEkle(Kategori kategori)
        {
            if (kategori == null)
            {
                throw new ArgumentNullException("kategori", "Eklenecek kategori bilgisi boş olamaz.");
            }
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sql = "INSERT INTO Kategoriler (Ad, UstKategoriId) VALUES (@ad, @ustKategoriId);";
                using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", kategori.Ad);
                    komut.Parameters.AddWithValue("@ustKategoriId", kategori.UstKategoriId);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public void KategoriSil(int kategoriId)
        {
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string altKontrolSql = "SELECT COUNT(*) FROM Kategoriler WHERE UstKategoriId = @id;";
                using (SQLiteCommand altKomut = new SQLiteCommand(altKontrolSql, baglanti))
                {
                    altKomut.Parameters.AddWithValue("@id", kategoriId);
                    int altSayisi = Convert.ToInt32(altKomut.ExecuteScalar());
                    if (altSayisi > 0)
                    {
                        throw new InvalidOperationException("Bu kategorinin altında alt kategoriler bulunuyor. Önce alt kategorileri siliniz.");
                    }
                }
                string urunKontrolSql = "SELECT COUNT(*) FROM Urunler WHERE KategoriId = @id;";
                using (SQLiteCommand urunKomut = new SQLiteCommand(urunKontrolSql, baglanti))
                {
                    urunKomut.Parameters.AddWithValue("@id", kategoriId);
                    int urunSayisi = Convert.ToInt32(urunKomut.ExecuteScalar());
                    if (urunSayisi > 0)
                    {
                        throw new InvalidOperationException("Bu kategoriye bağlı ürünler var. Önce ürünleri siliniz veya başka kategoriye taşıyınız.");
                    }
                }
                string silSql = "DELETE FROM Kategoriler WHERE Id = @id;";
                using (SQLiteCommand silKomut = new SQLiteCommand(silSql, baglanti))
                {
                    silKomut.Parameters.AddWithValue("@id", kategoriId);
                    silKomut.ExecuteNonQuery();
                }
            }
        }

        public List<Urun> UrunleriGetir()
        {
            List<Urun> urunler = new List<Urun>();
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sql = "SELECT u.Id, u.Ad, u.KategoriId, k.Ad AS KategoriAdi, u.Fiyat, u.Stok FROM Urunler u INNER JOIN Kategoriler k ON u.KategoriId = k.Id ORDER BY u.Id;";
                using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
                {
                    using (SQLiteDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            int id = Convert.ToInt32(okuyucu["Id"]);
                            string ad = Convert.ToString(okuyucu["Ad"]);
                            int kategoriId = Convert.ToInt32(okuyucu["KategoriId"]);
                            string kategoriAdi = Convert.ToString(okuyucu["KategoriAdi"]);
                            decimal fiyat = Convert.ToDecimal(okuyucu["Fiyat"]);
                            int stok = Convert.ToInt32(okuyucu["Stok"]);
                            Urun urun = new Urun(id, ad, kategoriId, kategoriAdi, fiyat, stok);
                            urunler.Add(urun);
                        }
                    }
                }
            }
            return urunler;
        }

        public void UrunEkle(Urun urun)
        {
            if (urun == null)
            {
                throw new ArgumentNullException("urun", "Eklenecek ürün nesnesi boş olamaz.");
            }
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sql = "INSERT INTO Urunler (Ad, KategoriId, Fiyat, Stok) VALUES (@ad, @kategoriId, @fiyat, @stok);";
                using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", urun.Ad);
                    komut.Parameters.AddWithValue("@kategoriId", urun.KategoriId);
                    komut.Parameters.AddWithValue("@fiyat", urun.Fiyat);
                    komut.Parameters.AddWithValue("@stok", urun.Stok);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public void UrunGuncelle(Urun urun)
        {
            if (urun == null)
            {
                throw new ArgumentNullException("urun", "Güncellenecek ürün nesnesi boş olamaz.");
            }
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sql = "UPDATE Urunler SET Ad = @ad, KategoriId = @kategoriId, Fiyat = @fiyat, Stok = @stok WHERE Id = @id;";
                using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", urun.Ad);
                    komut.Parameters.AddWithValue("@kategoriId", urun.KategoriId);
                    komut.Parameters.AddWithValue("@fiyat", urun.Fiyat);
                    komut.Parameters.AddWithValue("@stok", urun.Stok);
                    komut.Parameters.AddWithValue("@id", urun.Id);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public void UrunSil(int urunId)
        {
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sql = "DELETE FROM Urunler WHERE Id = @id;";
                using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", urunId);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public List<Kampanya> KampanyalariGetir()
        {
            List<Kampanya> kampanyalar = new List<Kampanya>();
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sql = "SELECT Id, Ad, KuponKodu, Tur, Deger1, Deger2, AktifMi FROM Kampanyalar ORDER BY Id;";
                using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
                {
                    using (SQLiteDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            Kampanya kampanya = SatirdanKampanyaOlustur(okuyucu);
                            if (kampanya != null)
                            {
                                kampanyalar.Add(kampanya);
                            }
                        }
                    }
                }
            }
            return kampanyalar;
        }

        private Kampanya SatirdanKampanyaOlustur(SQLiteDataReader okuyucu)
        {
            int id = Convert.ToInt32(okuyucu["Id"]);
            string ad = Convert.ToString(okuyucu["Ad"]);
            string kod = Convert.ToString(okuyucu["KuponKodu"]);
            string tur = Convert.ToString(okuyucu["Tur"]);
            decimal deger1 = Convert.ToDecimal(okuyucu["Deger1"]);
            decimal deger2 = Convert.ToDecimal(okuyucu["Deger2"]);
            bool aktifMi = Convert.ToInt32(okuyucu["AktifMi"]) == 1;
            if (tur == "YUZDE")
            {
                return new YuzdeIndirimKuponu(id, ad, kod, aktifMi, deger1);
            }
            else if (tur == "SABIT")
            {
                return new SabitTutarKuponu(id, ad, kod, aktifMi, deger1, deger2);
            }
            else if (tur == "HACIM")
            {
                return new HacimBazliPromosyon(id, ad, kod, aktifMi, Convert.ToInt32(deger2), deger1);
            }
            return null;
        }

        public Kampanya KuponKoduIleKampanyaBul(string kuponKodu)
        {
            if (string.IsNullOrWhiteSpace(kuponKodu))
            {
                return null;
            }
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sql = "SELECT Id, Ad, KuponKodu, Tur, Deger1, Deger2, AktifMi FROM Kampanyalar WHERE UPPER(KuponKodu) = @kod;";
                using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@kod", kuponKodu.Trim().ToUpperInvariant());
                    using (SQLiteDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            return SatirdanKampanyaOlustur(okuyucu);
                        }
                    }
                }
            }
            return null;
        }

        private void KampanyaParametreleriniCoz(Kampanya kampanya, out string tur, out decimal deger1, out decimal deger2)
        {
            if (kampanya is YuzdeIndirimKuponu)
            {
                YuzdeIndirimKuponu yuzdeKupon = (YuzdeIndirimKuponu)kampanya;
                tur = "YUZDE";
                deger1 = yuzdeKupon.IndirimOrani;
                deger2 = 0m;
            }
            else if (kampanya is SabitTutarKuponu)
            {
                SabitTutarKuponu sabitKupon = (SabitTutarKuponu)kampanya;
                tur = "SABIT";
                deger1 = sabitKupon.IndirimTutari;
                deger2 = sabitKupon.MinimumSepetTutari;
            }
            else if (kampanya is HacimBazliPromosyon)
            {
                HacimBazliPromosyon hacimPromosyon = (HacimBazliPromosyon)kampanya;
                tur = "HACIM";
                deger1 = hacimPromosyon.IndirimOrani;
                deger2 = hacimPromosyon.MinimumAdet;
            }
            else
            {
                throw new ArgumentException("Desteklenmeyen kampanya türü.");
            }
        }

        public void KampanyaEkle(Kampanya kampanya)
        {
            if (kampanya == null)
            {
                throw new ArgumentNullException("kampanya", "Eklenecek kampanya bilgisi boş olamaz.");
            }
            string tur;
            decimal deger1;
            decimal deger2;
            KampanyaParametreleriniCoz(kampanya, out tur, out deger1, out deger2);

            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string kontrolSql = "SELECT COUNT(*) FROM Kampanyalar WHERE UPPER(KuponKodu) = @kod;";
                using (SQLiteCommand kontrolKomut = new SQLiteCommand(kontrolSql, baglanti))
                {
                    kontrolKomut.Parameters.AddWithValue("@kod", kampanya.KuponKodu);
                    int mevcutSayi = Convert.ToInt32(kontrolKomut.ExecuteScalar());
                    if (mevcutSayi > 0)
                    {
                        throw new InvalidOperationException("Bu kupon kodu zaten kullanılıyor. Lütfen farklı bir kupon kodu giriniz.");
                    }
                }
                string sql = "INSERT INTO Kampanyalar (Ad, KuponKodu, Tur, Deger1, Deger2, AktifMi) VALUES (@ad, @kod, @tur, @deger1, @deger2, @aktifMi);";
                using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", kampanya.Ad);
                    komut.Parameters.AddWithValue("@kod", kampanya.KuponKodu);
                    komut.Parameters.AddWithValue("@tur", tur);
                    komut.Parameters.AddWithValue("@deger1", deger1);
                    komut.Parameters.AddWithValue("@deger2", deger2);
                    int aktifSayi = 0;
                    if (kampanya.AktifMi)
                    {
                        aktifSayi = 1;
                    }
                    komut.Parameters.AddWithValue("@aktifMi", aktifSayi);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public void KampanyaGuncelle(Kampanya kampanya)
        {
            if (kampanya == null)
            {
                throw new ArgumentNullException("kampanya", "Güncellenecek kampanya bilgisi boş olamaz.");
            }
            if (kampanya.Id <= 0)
            {
                throw new ArgumentException("Güncellenecek kampanyanın geçerli bir kimlik numarası olmalıdır.");
            }
            string tur;
            decimal deger1;
            decimal deger2;
            KampanyaParametreleriniCoz(kampanya, out tur, out deger1, out deger2);

            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string kontrolSql = "SELECT COUNT(*) FROM Kampanyalar WHERE UPPER(KuponKodu) = @kod AND Id <> @id;";
                using (SQLiteCommand kontrolKomut = new SQLiteCommand(kontrolSql, baglanti))
                {
                    kontrolKomut.Parameters.AddWithValue("@kod", kampanya.KuponKodu);
                    kontrolKomut.Parameters.AddWithValue("@id", kampanya.Id);
                    int mevcutSayi = Convert.ToInt32(kontrolKomut.ExecuteScalar());
                    if (mevcutSayi > 0)
                    {
                        throw new InvalidOperationException("Bu kupon kodu başka bir kampanyada kullanılıyor. Lütfen farklı bir kupon kodu giriniz.");
                    }
                }
                string sql = "UPDATE Kampanyalar SET Ad = @ad, KuponKodu = @kod, Tur = @tur, Deger1 = @deger1, Deger2 = @deger2, AktifMi = @aktifMi WHERE Id = @id;";
                using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", kampanya.Ad);
                    komut.Parameters.AddWithValue("@kod", kampanya.KuponKodu);
                    komut.Parameters.AddWithValue("@tur", tur);
                    komut.Parameters.AddWithValue("@deger1", deger1);
                    komut.Parameters.AddWithValue("@deger2", deger2);
                    int aktifSayi = 0;
                    if (kampanya.AktifMi)
                    {
                        aktifSayi = 1;
                    }
                    komut.Parameters.AddWithValue("@aktifMi", aktifSayi);
                    komut.Parameters.AddWithValue("@id", kampanya.Id);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public void KampanyaDurumDegistir(int kampanyaId, bool aktifMi)
        {
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sql = "UPDATE Kampanyalar SET AktifMi = @aktifMi WHERE Id = @id;";
                using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
                {
                    int aktifSayi = 0;
                    if (aktifMi)
                    {
                        aktifSayi = 1;
                    }
                    komut.Parameters.AddWithValue("@aktifMi", aktifSayi);
                    komut.Parameters.AddWithValue("@id", kampanyaId);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public void KampanyaSil(int kampanyaId)
        {
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sql = "DELETE FROM Kampanyalar WHERE Id = @id;";
                using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", kampanyaId);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public void SiparisKaydet(Siparis siparis, Sepet sepet)
        {
            if (siparis == null)
            {
                throw new ArgumentNullException("siparis", "Kaydedilecek sipariş bilgisi boş olamaz.");
            }
            if (sepet == null || sepet.Kalemler.Count == 0)
            {
                throw new InvalidOperationException("Boş sepet sipariş olarak kaydedilemez.");
            }
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                using (SQLiteTransaction islem = baglanti.BeginTransaction())
                {
                    try
                    {
                        string siparisSql = "INSERT INTO Siparisler (Tarih, FiyatKuraliAdi, KampanyaAdi, AraToplam, DinamikFark, IndirimTutari, KdvTutari, GenelToplam, DetayMetni) VALUES (@tarih, @kural, @kampanya, @araToplam, @dinamikFark, @indirim, @kdv, @genelToplam, @detay);";
                        using (SQLiteCommand komut = new SQLiteCommand(siparisSql, baglanti, islem))
                        {
                            komut.Parameters.AddWithValue("@tarih", siparis.Tarih);
                            komut.Parameters.AddWithValue("@kural", siparis.FiyatKuraliAdi);
                            komut.Parameters.AddWithValue("@kampanya", siparis.KampanyaAdi);
                            komut.Parameters.AddWithValue("@araToplam", siparis.AraToplam);
                            komut.Parameters.AddWithValue("@dinamikFark", siparis.DinamikFark);
                            komut.Parameters.AddWithValue("@indirim", siparis.IndirimTutari);
                            komut.Parameters.AddWithValue("@kdv", siparis.KdvTutari);
                            komut.Parameters.AddWithValue("@genelToplam", siparis.GenelToplam);
                            komut.Parameters.AddWithValue("@detay", siparis.DetayMetni);
                            komut.ExecuteNonQuery();
                        }
                        foreach (SepetKalemi kalem in sepet.Kalemler)
                        {
                            string stokSql = "UPDATE Urunler SET Stok = Stok - @adet WHERE Id = @urunId AND Stok >= @adet;";
                            using (SQLiteCommand stokKomut = new SQLiteCommand(stokSql, baglanti, islem))
                            {
                                stokKomut.Parameters.AddWithValue("@adet", kalem.Adet);
                                stokKomut.Parameters.AddWithValue("@urunId", kalem.Urun.Id);
                                int etkilenen = stokKomut.ExecuteNonQuery();
                                if (etkilenen == 0)
                                {
                                    throw new InvalidOperationException(string.Format("{0} ürünü için yeterli stok kalmadı.", kalem.Urun.Ad));
                                }
                            }
                        }
                        islem.Commit();
                    }
                    catch
                    {
                        islem.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<Siparis> SiparisleriGetir()
        {
            List<Siparis> siparisler = new List<Siparis>();
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sql = "SELECT Id, Tarih, FiyatKuraliAdi, KampanyaAdi, AraToplam, DinamikFark, IndirimTutari, KdvTutari, GenelToplam, DetayMetni FROM Siparisler ORDER BY Id DESC;";
                using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
                {
                    using (SQLiteDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            int id = Convert.ToInt32(okuyucu["Id"]);
                            string tarih = Convert.ToString(okuyucu["Tarih"]);
                            string kural = Convert.ToString(okuyucu["FiyatKuraliAdi"]);
                            string kampanya = Convert.ToString(okuyucu["KampanyaAdi"]);
                            decimal araToplam = Convert.ToDecimal(okuyucu["AraToplam"]);
                            decimal dinamikFark = Convert.ToDecimal(okuyucu["DinamikFark"]);
                            decimal indirim = Convert.ToDecimal(okuyucu["IndirimTutari"]);
                            decimal kdv = Convert.ToDecimal(okuyucu["KdvTutari"]);
                            decimal genelToplam = Convert.ToDecimal(okuyucu["GenelToplam"]);
                            string detay = Convert.ToString(okuyucu["DetayMetni"]);
                            Siparis siparis = new Siparis(id, tarih, kural, kampanya, araToplam, dinamikFark, indirim, kdv, genelToplam, detay);
                            siparisler.Add(siparis);
                        }
                    }
                }
            }
            return siparisler;
        }

        public void SiparisSil(int siparisId)
        {
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sql = "DELETE FROM Siparisler WHERE Id = @id;";
                using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", siparisId);
                    komut.ExecuteNonQuery();
                }
            }
        }

        public void TumSiparisleriSil()
        {
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sql = "DELETE FROM Siparisler;";
                using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.ExecuteNonQuery();
                }
            }
        }

        public int ToplamKategoriSayisiGetir()
        {
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                return TekSayiGetir(baglanti, "SELECT COUNT(*) FROM Kategoriler;");
            }
        }

        public int ToplamUrunSayisiGetir()
        {
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                return TekSayiGetir(baglanti, "SELECT COUNT(*) FROM Urunler;");
            }
        }

        public int AktifKampanyaSayisiGetir()
        {
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                return TekSayiGetir(baglanti, "SELECT COUNT(*) FROM Kampanyalar WHERE AktifMi = 1;");
            }
        }

        public int ToplamSiparisSayisiGetir()
        {
            using (SQLiteConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                return TekSayiGetir(baglanti, "SELECT COUNT(*) FROM Siparisler;");
            }
        }
    }
}
