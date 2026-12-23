using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using KatalogKampanyaMotoru.Modeller;
using KatalogKampanyaMotoru.Veritabani;

namespace KatalogKampanyaMotoru.Formlar
{
    public partial class FrmKampanya : Form
    {
        private VeritabaniYoneticisi veritabani;

        private List<Kampanya> kampanyalar;

        private int seciliKampanyaId;

        public FrmKampanya()
        {
            InitializeComponent();
            veritabani = new VeritabaniYoneticisi();
            kampanyalar = new List<Kampanya>();
            seciliKampanyaId = 0;
            StilleriUygula();
            KampanyaTurleriniDoldur();
            TabloSutunlariniHazirla();
        }

        private void StilleriUygula()
        {
            TasarimYardimcisi.ButonStilUygula(btnAnaMenu, Color.FromArgb(71, 85, 105));
            TasarimYardimcisi.ButonStilUygula(btnKampanyaEkle, Color.FromArgb(22, 163, 74));
            TasarimYardimcisi.ButonStilUygula(btnKampanyaGuncelle, Color.FromArgb(37, 99, 235));
            TasarimYardimcisi.ButonStilUygula(btnTemizle, Color.FromArgb(71, 85, 105));
            TasarimYardimcisi.ButonStilUygula(btnDurumDegistir, Color.FromArgb(37, 99, 235));
            TasarimYardimcisi.ButonStilUygula(btnKampanyaSil, Color.FromArgb(220, 38, 38));
            TasarimYardimcisi.TabloStilUygula(dgvKampanyalar);
        }

        private void KampanyaTurleriniDoldur()
        {
            cmbKampanyaTuru.Items.Clear();
            cmbKampanyaTuru.Items.Add("Yüzde İndirim Kuponu");
            cmbKampanyaTuru.Items.Add("Sabit Tutar Kuponu");
            cmbKampanyaTuru.Items.Add("Hacim Bazlı Promosyon");
            cmbKampanyaTuru.SelectedIndex = 0;
        }

        private void TabloSutunlariniHazirla()
        {
            dgvKampanyalar.Columns.Clear();
            dgvKampanyalar.Columns.Add("Id", "No");
            dgvKampanyalar.Columns.Add("Tur", "Kampanya Türü");
            dgvKampanyalar.Columns.Add("Ad", "Kampanya Adı");
            dgvKampanyalar.Columns.Add("KuponKodu", "Kupon Kodu");
            dgvKampanyalar.Columns.Add("Durum", "Durum");
            dgvKampanyalar.Columns.Add("Ozet", "Kampanya Özeti");
            dgvKampanyalar.Columns["Id"].FillWeight = 35;
            dgvKampanyalar.Columns["Tur"].FillWeight = 110;
            dgvKampanyalar.Columns["Ad"].FillWeight = 120;
            dgvKampanyalar.Columns["KuponKodu"].FillWeight = 80;
            dgvKampanyalar.Columns["Durum"].FillWeight = 60;
            dgvKampanyalar.Columns["Ozet"].FillWeight = 220;
        }

        private void FrmKampanya_Load(object sender, EventArgs e)
        {
            GirisAlanlariniTureGoreAyarla();
            KampanyalariListele();
        }

        private void CmbKampanyaTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            GirisAlanlariniTureGoreAyarla();
        }

        private void GirisAlanlariniTureGoreAyarla()
        {
            int secim = cmbKampanyaTuru.SelectedIndex;
            if (secim == 0)
            {
                lblDeger1.Text = "İndirim Oranı (%):";
                lblDeger2.Text = "Ek Koşul:";
                txtDeger2.Text = "0";
                txtDeger2.Enabled = false;
            }
            else if (secim == 1)
            {
                lblDeger1.Text = "İndirim Tutarı (TL):";
                lblDeger2.Text = "Min. Sepet (TL):";
                txtDeger2.Enabled = true;
                if (txtDeger2.Text == "0")
                {
                    txtDeger2.Clear();
                }
            }
            else
            {
                lblDeger1.Text = "İndirim Oranı (%):";
                lblDeger2.Text = "Min. Ürün Adedi:";
                txtDeger2.Enabled = true;
                if (txtDeger2.Text == "0")
                {
                    txtDeger2.Clear();
                }
            }
        }

        private void KampanyalariListele()
        {
            try
            {
                kampanyalar = veritabani.KampanyalariGetir();
                dgvKampanyalar.Rows.Clear();
                foreach (Kampanya kampanya in kampanyalar)
                {
                    string durumMetni;
                    if (kampanya.AktifMi)
                    {
                        durumMetni = "Aktif";
                    }
                    else
                    {
                        durumMetni = "Pasif";
                    }
                    string ozet = kampanya.KampanyaOzetiGetir();
                    dgvKampanyalar.Rows.Add(kampanya.Id, kampanya.KampanyaTuru, kampanya.Ad, kampanya.KuponKodu, durumMetni, ozet);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kampanyalar yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Kampanya FormdanKampanyaOlustur(int kampanyaId)
        {
            string ad = txtKampanyaAd.Text;
            string kuponKodu = txtKuponKodu.Text;
            bool aktifMi = chkAktifMi.Checked;
            decimal deger1;
            if (!decimal.TryParse(txtDeger1.Text.Trim(), out deger1))
            {
                throw new ArgumentException("Lütfen " + lblDeger1.Text + " alanına geçerli bir sayı giriniz.");
            }

            Kampanya olusturulanKampanya = null;
            int secim = cmbKampanyaTuru.SelectedIndex;
            if (secim == 0)
            {
                olusturulanKampanya = new YuzdeIndirimKuponu(kampanyaId, ad, kuponKodu, aktifMi, deger1);
            }
            else if (secim == 1)
            {
                decimal minSepet;
                if (!decimal.TryParse(txtDeger2.Text.Trim(), out minSepet))
                {
                    throw new ArgumentException("Lütfen minimum sepet tutarı için geçerli bir sayı giriniz.");
                }
                olusturulanKampanya = new SabitTutarKuponu(kampanyaId, ad, kuponKodu, aktifMi, deger1, minSepet);
            }
            else
            {
                int minAdet;
                if (!int.TryParse(txtDeger2.Text.Trim(), out minAdet))
                {
                    throw new ArgumentException("Lütfen minimum ürün adedi için geçerli bir tamsayı giriniz.");
                }
                olusturulanKampanya = new HacimBazliPromosyon(kampanyaId, ad, kuponKodu, aktifMi, minAdet, deger1);
            }
            return olusturulanKampanya;
        }

        private void BtnKampanyaEkle_Click(object sender, EventArgs e)
        {
            try
            {
                Kampanya yeniKampanya = FormdanKampanyaOlustur(0);
                veritabani.KampanyaEkle(yeniKampanya);
                FormuTemizle();
                KampanyalariListele();
                MessageBox.Show("Kampanya başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kampanya eklenemedi: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnKampanyaGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (seciliKampanyaId <= 0)
                {
                    MessageBox.Show("Lütfen güncellemek için tablodan bir kampanya satırına tıklayınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Kampanya guncelKampanya = FormdanKampanyaOlustur(seciliKampanyaId);
                veritabani.KampanyaGuncelle(guncelKampanya);
                FormuTemizle();
                KampanyalariListele();
                MessageBox.Show("Kampanya ve kupon kodu bilgileri başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kampanya güncellenemedi: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DgvKampanyalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            int id = Convert.ToInt32(dgvKampanyalar.Rows[e.RowIndex].Cells["Id"].Value);
            Kampanya bulunan = null;
            foreach (Kampanya kampanya in kampanyalar)
            {
                if (kampanya.Id == id)
                {
                    bulunan = kampanya;
                    break;
                }
            }
            if (bulunan != null)
            {
                seciliKampanyaId = bulunan.Id;
                if (bulunan is YuzdeIndirimKuponu)
                {
                    YuzdeIndirimKuponu yuzde = (YuzdeIndirimKuponu)bulunan;
                    cmbKampanyaTuru.SelectedIndex = 0;
                    GirisAlanlariniTureGoreAyarla();
                    txtDeger1.Text = yuzde.IndirimOrani.ToString("0.##");
                    txtDeger2.Text = "0";
                }
                else if (bulunan is SabitTutarKuponu)
                {
                    SabitTutarKuponu sabit = (SabitTutarKuponu)bulunan;
                    cmbKampanyaTuru.SelectedIndex = 1;
                    GirisAlanlariniTureGoreAyarla();
                    txtDeger1.Text = sabit.IndirimTutari.ToString("0.##");
                    txtDeger2.Text = sabit.MinimumSepetTutari.ToString("0.##");
                }
                else if (bulunan is HacimBazliPromosyon)
                {
                    HacimBazliPromosyon hacim = (HacimBazliPromosyon)bulunan;
                    cmbKampanyaTuru.SelectedIndex = 2;
                    GirisAlanlariniTureGoreAyarla();
                    txtDeger1.Text = hacim.IndirimOrani.ToString("0.##");
                    txtDeger2.Text = hacim.MinimumAdet.ToString();
                }
                txtKampanyaAd.Text = bulunan.Ad;
                txtKuponKodu.Text = bulunan.KuponKodu;
                chkAktifMi.Checked = bulunan.AktifMi;
            }
        }

        private void BtnDurumDegistir_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvKampanyalar.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen durumunu değiştirmek için tablodan bir kampanya seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int seciliId = Convert.ToInt32(dgvKampanyalar.SelectedRows[0].Cells["Id"].Value);
                Kampanya seciliKampanya = null;
                foreach (Kampanya kampanya in kampanyalar)
                {
                    if (kampanya.Id == seciliId)
                    {
                        seciliKampanya = kampanya;
                        break;
                    }
                }
                if (seciliKampanya != null)
                {
                    bool yeniDurum = !seciliKampanya.AktifMi;
                    veritabani.KampanyaDurumDegistir(seciliKampanya.Id, yeniDurum);
                    KampanyalariListele();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Durum değiştirilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnKampanyaSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvKampanyalar.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen silmek için tablodan bir kampanya seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int seciliId = Convert.ToInt32(dgvKampanyalar.SelectedRows[0].Cells["Id"].Value);
                string seciliAd = Convert.ToString(dgvKampanyalar.SelectedRows[0].Cells["Ad"].Value);
                DialogResult onay = MessageBox.Show("'" + seciliAd + "' kampanyasını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (onay != DialogResult.Yes)
                {
                    return;
                }
                veritabani.KampanyaSil(seciliId);
                if (seciliId == seciliKampanyaId)
                {
                    FormuTemizle();
                }
                KampanyalariListele();
                MessageBox.Show("Kampanya başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kampanya silinemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormuTemizle()
        {
            seciliKampanyaId = 0;
            txtKampanyaAd.Clear();
            txtKuponKodu.Clear();
            txtDeger1.Clear();
            txtDeger2.Clear();
            chkAktifMi.Checked = true;
            dgvKampanyalar.ClearSelection();
            GirisAlanlariniTureGoreAyarla();
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void BtnAnaMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
