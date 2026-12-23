using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using KatalogKampanyaMotoru.Arayuzler;
using KatalogKampanyaMotoru.Modeller;
using KatalogKampanyaMotoru.Motor;
using KatalogKampanyaMotoru.Veritabani;

namespace KatalogKampanyaMotoru.Formlar
{
    public partial class FrmSepet : Form
    {
        private VeritabaniYoneticisi veritabani;

        private Sepet sepet;

        private SepetHesaplamaMotoru hesaplamaMotoru;

        private List<IFiyatlandirmaKurali> fiyatKurallari;

        private Kampanya seciliKampanya;

        private bool secimGuncelleniyor;

        public FrmSepet()
        {
            InitializeComponent();
            veritabani = new VeritabaniYoneticisi();
            sepet = new Sepet();
            hesaplamaMotoru = new SepetHesaplamaMotoru();
            fiyatKurallari = new List<IFiyatlandirmaKurali>();
            seciliKampanya = null;
            secimGuncelleniyor = false;
            StilleriUygula();
            TabloSutunlariniHazirla();
            FiyatKurallariniYukle();
        }

        private void StilleriUygula()
        {
            TasarimYardimcisi.ButonStilUygula(btnAnaMenu, Color.FromArgb(71, 85, 105));
            TasarimYardimcisi.ButonStilUygula(btnSepeteEkle, Color.FromArgb(37, 99, 235));
            TasarimYardimcisi.ButonStilUygula(btnSatirCikar, Color.FromArgb(220, 38, 38));
            TasarimYardimcisi.ButonStilUygula(btnSepetiTemizle, Color.FromArgb(71, 85, 105));
            TasarimYardimcisi.ButonStilUygula(btnKuponUygula, Color.FromArgb(37, 99, 235));
            TasarimYardimcisi.ButonStilUygula(btnKuponKaldir, Color.FromArgb(71, 85, 105));
            TasarimYardimcisi.ButonStilUygula(btnSiparisKaydet, Color.FromArgb(22, 163, 74));
            TasarimYardimcisi.TabloStilUygula(dgvSepet);
        }

        private void TabloSutunlariniHazirla()
        {
            dgvSepet.Columns.Clear();
            dgvSepet.Columns.Add("UrunId", "No");
            dgvSepet.Columns.Add("UrunAd", "Ürün Adı");
            dgvSepet.Columns.Add("Stok", "Stok");
            dgvSepet.Columns.Add("Adet", "Adet");
            dgvSepet.Columns.Add("StandartFiyat", "Liste Fiyatı");
            dgvSepet.Columns.Add("DinamikFiyat", "Dinamik Birim");
            dgvSepet.Columns.Add("SatirToplam", "Satır Tutarı");
            dgvSepet.Columns["UrunId"].FillWeight = 35;
            dgvSepet.Columns["UrunAd"].FillWeight = 160;
            dgvSepet.Columns["Stok"].FillWeight = 45;
            dgvSepet.Columns["Adet"].FillWeight = 45;
        }

        private void FiyatKurallariniYukle()
        {
            fiyatKurallari.Clear();
            fiyatKurallari.Add(new StandartFiyatKurali());
            fiyatKurallari.Add(new TopluAlimFiyatKurali());
            fiyatKurallari.Add(new DinamikStokFiyatKurali());
            cmbFiyatKurali.Items.Clear();
            foreach (IFiyatlandirmaKurali kural in fiyatKurallari)
            {
                cmbFiyatKurali.Items.Add(kural);
            }
            if (cmbFiyatKurali.Items.Count > 0)
            {
                cmbFiyatKurali.SelectedIndex = 0;
            }
        }

        private void FrmSepet_Load(object sender, EventArgs e)
        {
            UrunleriYukle();
            AktifKampanyalariYukle();
            SepetiYenidenHesapla();
        }

        private void UrunleriYukle()
        {
            try
            {
                List<Urun> urunler = veritabani.UrunleriGetir();
                cmbUrunler.Items.Clear();
                foreach (Urun urun in urunler)
                {
                    cmbUrunler.Items.Add(urun);
                }
                if (cmbUrunler.Items.Count > 0)
                {
                    cmbUrunler.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürünler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AktifKampanyalariYukle()
        {
            try
            {
                secimGuncelleniyor = true;
                List<Kampanya> tumKampanyalar = veritabani.KampanyalariGetir();
                cmbAktifKampanya.Items.Clear();
                cmbAktifKampanya.Items.Add("Kampanya Yok");
                foreach (Kampanya kampanya in tumKampanyalar)
                {
                    if (kampanya.AktifMi)
                    {
                        cmbAktifKampanya.Items.Add(kampanya);
                    }
                }
                cmbAktifKampanya.SelectedIndex = 0;
                seciliKampanya = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Aktif kampanyalar yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                secimGuncelleniyor = false;
            }
        }

        private IFiyatlandirmaKurali SeciliFiyatKuraliniGetir()
        {
            if (cmbFiyatKurali.SelectedItem is IFiyatlandirmaKurali)
            {
                return (IFiyatlandirmaKurali)cmbFiyatKurali.SelectedItem;
            }
            return new StandartFiyatKurali();
        }

        private void SepetiYenidenHesapla()
        {
            try
            {
                IFiyatlandirmaKurali seciliKural = SeciliFiyatKuraliniGetir();
                lblKuralAciklama.Text = seciliKural.KuralAciklamasi;
                HesaplamaSonucu sonuc = hesaplamaMotoru.Hesapla(sepet, seciliKural, seciliKampanya);

                dgvSepet.Rows.Clear();
                foreach (SepetKalemi kalem in sepet.Kalemler)
                {
                    string standartFiyatMetni = string.Format("{0:N2} TL", kalem.Urun.Fiyat);
                    string dinamikFiyatMetni = string.Format("{0:N2} TL", kalem.UygulananBirimFiyat);
                    string satirToplamMetni = string.Format("{0:N2} TL", kalem.DinamikSatirTutariHesapla());
                    dgvSepet.Rows.Add(kalem.Urun.Id, kalem.Urun.Ad, kalem.Urun.Stok, kalem.Adet, standartFiyatMetni, dinamikFiyatMetni, satirToplamMetni);
                }

                lblAraToplamDeger.Text = string.Format("{0:N2} TL", sonuc.StandartAraToplam);
                if (sonuc.DinamikFiyatFarki > 0m)
                {
                    lblDinamikFarkDeger.Text = string.Format("+{0:N2} TL", sonuc.DinamikFiyatFarki);
                    lblDinamikFarkDeger.ForeColor = Color.FromArgb(220, 38, 38);
                }
                else if (sonuc.DinamikFiyatFarki < 0m)
                {
                    lblDinamikFarkDeger.Text = string.Format("{0:N2} TL", sonuc.DinamikFiyatFarki);
                    lblDinamikFarkDeger.ForeColor = Color.FromArgb(22, 163, 74);
                }
                else
                {
                    lblDinamikFarkDeger.Text = "0,00 TL";
                    lblDinamikFarkDeger.ForeColor = Color.FromArgb(15, 23, 42);
                }
                lblIndirimDeger.Text = string.Format("-{0:N2} TL", sonuc.KampanyaIndirimi);
                lblKdvDeger.Text = string.Format("{0:N2} TL", sonuc.KdvTutari);
                lblGenelToplamDeger.Text = string.Format("{0:N2} TL", sonuc.GenelToplam);
                lblAktifKampanyaBilgi.Text = "Uygulanan: " + sonuc.UygulananKampanyaAdi;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sepet hesaplanırken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSepeteEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(cmbUrunler.SelectedItem is Urun))
                {
                    MessageBox.Show("Lütfen sepete eklemek için bir ürün seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int adet;
                if (!int.TryParse(txtAdet.Text.Trim(), out adet))
                {
                    throw new ArgumentException("Lütfen adet alanına geçerli bir pozitif tamsayı giriniz.");
                }
                Urun seciliUrun = (Urun)cmbUrunler.SelectedItem;
                sepet.UrunEkle(seciliUrun, adet);
                txtAdet.Text = "1";
                SepetiYenidenHesapla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün sepete eklenemedi: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSatirCikar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvSepet.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen sepetten çıkarmak için tablodan bir satır seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int urunId = Convert.ToInt32(dgvSepet.SelectedRows[0].Cells["UrunId"].Value);
                sepet.UrunCikar(urunId);
                SepetiYenidenHesapla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün çıkarılırken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSepetiTemizle_Click(object sender, EventArgs e)
        {
            sepet.Temizle();
            SepetiYenidenHesapla();
        }

        private void CmbFiyatKurali_SelectedIndexChanged(object sender, EventArgs e)
        {
            SepetiYenidenHesapla();
        }

        private void CmbAktifKampanya_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (secimGuncelleniyor)
            {
                return;
            }
            if (cmbAktifKampanya.SelectedItem is Kampanya)
            {
                seciliKampanya = (Kampanya)cmbAktifKampanya.SelectedItem;
                txtKuponKodu.Text = seciliKampanya.KuponKodu;
            }
            else
            {
                seciliKampanya = null;
                txtKuponKodu.Clear();
            }
            SepetiYenidenHesapla();
        }

        private void BtnKuponUygula_Click(object sender, EventArgs e)
        {
            try
            {
                string kod = txtKuponKodu.Text.Trim();
                if (string.IsNullOrWhiteSpace(kod))
                {
                    MessageBox.Show("Lütfen uygulamak için bir kupon kodu giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Kampanya bulunanKampanya = veritabani.KuponKoduIleKampanyaBul(kod);
                if (bulunanKampanya == null)
                {
                    MessageBox.Show("Girilen kupon kodu bulunamadı: " + kod, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!bulunanKampanya.AktifMi)
                {
                    MessageBox.Show("Bu kupon kodu şu anda pasif durumdadır ve kullanılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                seciliKampanya = bulunanKampanya;
                secimGuncelleniyor = true;
                for (int i = 0; i < cmbAktifKampanya.Items.Count; i++)
                {
                    if (cmbAktifKampanya.Items[i] is Kampanya)
                    {
                        Kampanya listedeki = (Kampanya)cmbAktifKampanya.Items[i];
                        if (listedeki.Id == bulunanKampanya.Id)
                        {
                            cmbAktifKampanya.SelectedIndex = i;
                            break;
                        }
                    }
                }
                secimGuncelleniyor = false;
                SepetiYenidenHesapla();
                MessageBox.Show("Kupon uygulandı: " + bulunanKampanya.KampanyaOzetiGetir(), "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                secimGuncelleniyor = false;
                MessageBox.Show("Kupon uygulanırken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnKuponKaldir_Click(object sender, EventArgs e)
        {
            seciliKampanya = null;
            txtKuponKodu.Clear();
            secimGuncelleniyor = true;
            if (cmbAktifKampanya.Items.Count > 0)
            {
                cmbAktifKampanya.SelectedIndex = 0;
            }
            secimGuncelleniyor = false;
            SepetiYenidenHesapla();
        }

        private void BtnSiparisKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (sepet.Kalemler.Count == 0)
                {
                    MessageBox.Show("Sipariş kaydetmek için sepete en az bir ürün ekleyiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                IFiyatlandirmaKurali seciliKural = SeciliFiyatKuraliniGetir();
                HesaplamaSonucu sonuc = hesaplamaMotoru.Hesapla(sepet, seciliKural, seciliKampanya);

                StringBuilder detayOlusturucu = new StringBuilder();
                detayOlusturucu.AppendLine("ÜRÜN DÖKÜMÜ:");
                foreach (SepetKalemi kalem in sepet.Kalemler)
                {
                    string satir = string.Format("- {0} | {1} adet x {2:N2} TL (Liste: {3:N2} TL) = {4:N2} TL", kalem.Urun.Ad, kalem.Adet, kalem.UygulananBirimFiyat, kalem.Urun.Fiyat, kalem.DinamikSatirTutariHesapla());
                    detayOlusturucu.AppendLine(satir);
                }
                detayOlusturucu.AppendLine("HESAP ÖZETİ: " + sonuc.OzetMetinOlustur());

                string tarihMetni = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
                Siparis yeniSiparis = new Siparis(0, tarihMetni, sonuc.UygulananKuralAdi, sonuc.UygulananKampanyaAdi, sonuc.StandartAraToplam, sonuc.DinamikFiyatFarki, sonuc.KampanyaIndirimi, sonuc.KdvTutari, sonuc.GenelToplam, detayOlusturucu.ToString());
                veritabani.SiparisKaydet(yeniSiparis, sepet);

                MessageBox.Show("Sipariş başarıyla kaydedildi ve stoklar güncellendi.\n\n" + sonuc.OzetMetinOlustur(), "Sipariş Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                sepet.Temizle();
                UrunleriYukle();
                SepetiYenidenHesapla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAnaMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
