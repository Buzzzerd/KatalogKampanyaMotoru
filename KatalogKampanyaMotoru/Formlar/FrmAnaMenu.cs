using System;
using System.Drawing;
using System.Windows.Forms;
using KatalogKampanyaMotoru.Veritabani;

namespace KatalogKampanyaMotoru.Formlar
{
    public partial class FrmAnaMenu : Form
    {
        private VeritabaniYoneticisi veritabani;

        public FrmAnaMenu()
        {
            InitializeComponent();
            veritabani = new VeritabaniYoneticisi();
            StilleriUygula();
        }

        private void StilleriUygula()
        {
            TasarimYardimcisi.ButonStilUygula(btnKatalogAc, Color.FromArgb(30, 41, 59));
            TasarimYardimcisi.ButonStilUygula(btnKampanyaAc, Color.FromArgb(37, 99, 235));
            TasarimYardimcisi.ButonStilUygula(btnSepetAc, Color.FromArgb(22, 163, 74));
            TasarimYardimcisi.ButonStilUygula(btnSiparislerAc, Color.FromArgb(71, 85, 105));
            TasarimYardimcisi.ButonStilUygula(btnYenile, Color.FromArgb(37, 99, 235));
            TasarimYardimcisi.ButonStilUygula(btnCikis, Color.FromArgb(220, 38, 38));
        }

        private void FrmAnaMenu_Load(object sender, EventArgs e)
        {
            IstatistikleriYenile();
        }

        private void IstatistikleriYenile()
        {
            try
            {
                int kategoriSayisi = veritabani.ToplamKategoriSayisiGetir();
                int urunSayisi = veritabani.ToplamUrunSayisiGetir();
                int aktifKampanyaSayisi = veritabani.AktifKampanyaSayisiGetir();
                int siparisSayisi = veritabani.ToplamSiparisSayisiGetir();

                lblKategoriSayi.Text = kategoriSayisi.ToString();
                lblUrunSayi.Text = urunSayisi.ToString();
                lblKampanyaSayi.Text = aktifKampanyaSayisi.ToString();
                lblSiparisSayi.Text = siparisSayisi.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Özet istatistikler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AltFormAc(Form altForm)
        {
            try
            {
                this.Hide();
                altForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekran açılırken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                altForm.Dispose();
                this.Show();
                IstatistikleriYenile();
            }
        }

        private void BtnKatalogAc_Click(object sender, EventArgs e)
        {
            FrmKatalog katalogFormu = new FrmKatalog();
            AltFormAc(katalogFormu);
        }

        private void BtnKampanyaAc_Click(object sender, EventArgs e)
        {
            FrmKampanya kampanyaFormu = new FrmKampanya();
            AltFormAc(kampanyaFormu);
        }

        private void BtnSepetAc_Click(object sender, EventArgs e)
        {
            FrmSepet sepetFormu = new FrmSepet();
            AltFormAc(sepetFormu);
        }

        private void BtnSiparislerAc_Click(object sender, EventArgs e)
        {
            FrmSiparisler siparislerFormu = new FrmSiparisler();
            AltFormAc(siparislerFormu);
        }

        private void BtnYenile_Click(object sender, EventArgs e)
        {
            IstatistikleriYenile();
        }

        private void BtnCikis_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show("Uygulamadan çıkmak istediğinize emin misiniz?", "Çıkış Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
