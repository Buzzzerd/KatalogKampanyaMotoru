using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using KatalogKampanyaMotoru.Modeller;
using KatalogKampanyaMotoru.Veritabani;

namespace KatalogKampanyaMotoru.Formlar
{
    public partial class FrmSiparisler : Form
    {
        private VeritabaniYoneticisi veritabani;

        private List<Siparis> siparisListesi;

        public FrmSiparisler()
        {
            InitializeComponent();
            veritabani = new VeritabaniYoneticisi();
            siparisListesi = new List<Siparis>();
            StilleriUygula();
            TabloSutunlariniHazirla();
        }

        private void StilleriUygula()
        {
            TasarimYardimcisi.ButonStilUygula(btnAnaMenu, Color.FromArgb(71, 85, 105));
            TasarimYardimcisi.ButonStilUygula(btnSeciliSiparisSil, Color.FromArgb(220, 38, 38));
            TasarimYardimcisi.ButonStilUygula(btnTumSiparisleriSil, Color.FromArgb(153, 27, 27));
            TasarimYardimcisi.ButonStilUygula(btnYenile, Color.FromArgb(37, 99, 235));
            TasarimYardimcisi.TabloStilUygula(dgvSiparisler);
        }

        private void TabloSutunlariniHazirla()
        {
            dgvSiparisler.Columns.Clear();
            dgvSiparisler.Columns.Add("Id", "Sipariş No");
            dgvSiparisler.Columns.Add("Tarih", "Tarih / Saat");
            dgvSiparisler.Columns.Add("FiyatKurali", "Fiyat Kuralı");
            dgvSiparisler.Columns.Add("Kampanya", "Uygulanan Kampanya");
            dgvSiparisler.Columns.Add("AraToplam", "Ara Toplam");
            dgvSiparisler.Columns.Add("DinamikFark", "Dinamik Fark");
            dgvSiparisler.Columns.Add("Indirim", "İndirim");
            dgvSiparisler.Columns.Add("Kdv", "KDV (%20)");
            dgvSiparisler.Columns.Add("GenelToplam", "Genel Toplam");
            dgvSiparisler.Columns["Id"].FillWeight = 45;
            dgvSiparisler.Columns["Tarih"].FillWeight = 90;
            dgvSiparisler.Columns["FiyatKurali"].FillWeight = 110;
            dgvSiparisler.Columns["Kampanya"].FillWeight = 130;
        }

        private void FrmSiparisler_Load(object sender, EventArgs e)
        {
            SiparisleriListele();
        }

        private void SiparisleriListele()
        {
            try
            {
                siparisListesi = veritabani.SiparisleriGetir();
                dgvSiparisler.Rows.Clear();
                decimal toplamCiro = 0m;
                foreach (Siparis siparis in siparisListesi)
                {
                    dgvSiparisler.Rows.Add(siparis.Id, siparis.Tarih, siparis.FiyatKuraliAdi, siparis.KampanyaAdi, string.Format("{0:N2} TL", siparis.AraToplam), string.Format("{0:N2} TL", siparis.DinamikFark), string.Format("{0:N2} TL", siparis.IndirimTutari), string.Format("{0:N2} TL", siparis.KdvTutari), string.Format("{0:N2} TL", siparis.GenelToplam));
                    toplamCiro = toplamCiro + siparis.GenelToplam;
                }
                lblToplamBilgi.Text = string.Format("Toplam Sipariş: {0} | Toplam Ciro: {1:N2} TL", siparisListesi.Count, toplamCiro);
                if (siparisListesi.Count == 0)
                {
                    txtSiparisDetay.Text = "Henüz kayıtlı sipariş bulunmuyor. Sepet ekranından yeni sipariş oluşturabilirsiniz.";
                }
                else
                {
                    SeciliSiparisDetayiniGoster();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş geçmişi yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SeciliSiparisDetayiniGoster()
        {
            if (dgvSiparisler.SelectedRows.Count == 0)
            {
                return;
            }
            int seciliId = Convert.ToInt32(dgvSiparisler.SelectedRows[0].Cells["Id"].Value);
            Siparis bulunanSiparis = null;
            foreach (Siparis siparis in siparisListesi)
            {
                if (siparis.Id == seciliId)
                {
                    bulunanSiparis = siparis;
                    break;
                }
            }
            if (bulunanSiparis != null)
            {
                string baslik = string.Format("SİPARİŞ #{0}  |  TARİH: {1}", bulunanSiparis.Id, bulunanSiparis.Tarih);
                string kurallar = string.Format("Fiyat Kuralı : {0}{2}Kampanya     : {1}", bulunanSiparis.FiyatKuraliAdi, bulunanSiparis.KampanyaAdi, Environment.NewLine);
                string tutarlar = string.Format("Ara Toplam: {0:N2} TL | Dinamik Fark: {1:N2} TL | İndirim: {2:N2} TL | KDV: {3:N2} TL | GENEL TOPLAM: {4:N2} TL", bulunanSiparis.AraToplam, bulunanSiparis.DinamikFark, bulunanSiparis.IndirimTutari, bulunanSiparis.KdvTutari, bulunanSiparis.GenelToplam);
                txtSiparisDetay.Text = baslik + Environment.NewLine + "--------------------------------------------------------------------------------" + Environment.NewLine + kurallar + Environment.NewLine + tutarlar + Environment.NewLine + "--------------------------------------------------------------------------------" + Environment.NewLine + bulunanSiparis.DetayMetni;
            }
        }

        private void DgvSiparisler_SelectionChanged(object sender, EventArgs e)
        {
            SeciliSiparisDetayiniGoster();
        }

        private void BtnSeciliSiparisSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvSiparisler.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen silmek için tablodan bir sipariş seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int seciliId = Convert.ToInt32(dgvSiparisler.SelectedRows[0].Cells["Id"].Value);
                DialogResult onay = MessageBox.Show("Sipariş #" + seciliId + " kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (onay != DialogResult.Yes)
                {
                    return;
                }
                veritabani.SiparisSil(seciliId);
                SiparisleriListele();
                MessageBox.Show("Seçili sipariş başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş silinirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTumSiparisleriSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (siparisListesi.Count == 0)
                {
                    MessageBox.Show("Silinecek herhangi bir sipariş kaydı bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                DialogResult onay = MessageBox.Show("Sipariş geçmişindeki tüm kayıtlar (" + siparisListesi.Count + " adet) kalıcı olarak silinecektir. Devam etmek istiyor musunuz?", "Tüm Listeyi Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (onay != DialogResult.Yes)
                {
                    return;
                }
                veritabani.TumSiparisleriSil();
                SiparisleriListele();
                MessageBox.Show("Tüm sipariş listesi başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş listesi silinirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnYenile_Click(object sender, EventArgs e)
        {
            SiparisleriListele();
        }

        private void BtnAnaMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
