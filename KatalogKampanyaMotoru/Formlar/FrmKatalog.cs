using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using KatalogKampanyaMotoru.Modeller;
using KatalogKampanyaMotoru.Veritabani;

namespace KatalogKampanyaMotoru.Formlar
{
    public partial class FrmKatalog : Form
    {
        private VeritabaniYoneticisi veritabani;

        private List<Kategori> kategoriler;

        private List<Urun> urunler;

        private int seciliUrunId;

        private int filtreKategoriId;

        public FrmKatalog()
        {
            InitializeComponent();
            veritabani = new VeritabaniYoneticisi();
            kategoriler = new List<Kategori>();
            urunler = new List<Urun>();
            seciliUrunId = 0;
            filtreKategoriId = 0;
            StilleriUygula();
            TabloSutunlariniHazirla();
        }

        private void StilleriUygula()
        {
            TasarimYardimcisi.ButonStilUygula(btnAnaMenu, Color.FromArgb(71, 85, 105));
            TasarimYardimcisi.ButonStilUygula(btnTumUrunler, Color.FromArgb(71, 85, 105));
            TasarimYardimcisi.ButonStilUygula(btnKategoriEkle, Color.FromArgb(37, 99, 235));
            TasarimYardimcisi.ButonStilUygula(btnKategoriSil, Color.FromArgb(220, 38, 38));
            TasarimYardimcisi.ButonStilUygula(btnUrunEkle, Color.FromArgb(22, 163, 74));
            TasarimYardimcisi.ButonStilUygula(btnUrunGuncelle, Color.FromArgb(37, 99, 235));
            TasarimYardimcisi.ButonStilUygula(btnUrunSil, Color.FromArgb(220, 38, 38));
            TasarimYardimcisi.ButonStilUygula(btnFormTemizle, Color.FromArgb(71, 85, 105));
            TasarimYardimcisi.TabloStilUygula(dgvUrunler);
        }

        private void TabloSutunlariniHazirla()
        {
            dgvUrunler.Columns.Clear();
            dgvUrunler.Columns.Add("Id", "No");
            dgvUrunler.Columns.Add("Ad", "Ürün Adı");
            dgvUrunler.Columns.Add("KategoriAdi", "Kategori");
            dgvUrunler.Columns.Add("Fiyat", "Birim Fiyat");
            dgvUrunler.Columns.Add("Stok", "Stok Adedi");
            dgvUrunler.Columns["Id"].FillWeight = 35;
            dgvUrunler.Columns["Ad"].FillWeight = 160;
            dgvUrunler.Columns["KategoriAdi"].FillWeight = 100;
            dgvUrunler.Columns["Fiyat"].FillWeight = 85;
            dgvUrunler.Columns["Stok"].FillWeight = 65;
        }

        private void FrmKatalog_Load(object sender, EventArgs e)
        {
            KategorileriYukle();
            UrunleriYukle();
        }

        private void KategorileriYukle()
        {
            try
            {
                kategoriler = veritabani.KategorileriGetir();
                tvKategoriler.Nodes.Clear();
                foreach (Kategori kategori in kategoriler)
                {
                    if (kategori.UstKategoriId == 0)
                    {
                        TreeNode kokDugum = new TreeNode(kategori.Ad);
                        kokDugum.Tag = kategori.Id;
                        AltKategorileriEkle(kokDugum, kategori.Id);
                        tvKategoriler.Nodes.Add(kokDugum);
                    }
                }
                tvKategoriler.ExpandAll();

                cmbUstKategori.Items.Clear();
                Kategori kokSecenek = new Kategori(0, "Ana Kategori", 0);
                cmbUstKategori.Items.Add(kokSecenek);

                cmbUrunKategori.Items.Clear();
                foreach (Kategori kategori in kategoriler)
                {
                    cmbUstKategori.Items.Add(kategori);
                    cmbUrunKategori.Items.Add(kategori);
                }
                if (cmbUstKategori.Items.Count > 0)
                {
                    cmbUstKategori.SelectedIndex = 0;
                }
                if (cmbUrunKategori.Items.Count > 0)
                {
                    cmbUrunKategori.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategoriler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AltKategorileriEkle(TreeNode ebeveynDugum, int ebeveynId)
        {
            foreach (Kategori kategori in kategoriler)
            {
                if (kategori.UstKategoriId == ebeveynId)
                {
                    TreeNode altDugum = new TreeNode(kategori.Ad);
                    altDugum.Tag = kategori.Id;
                    AltKategorileriEkle(altDugum, kategori.Id);
                    ebeveynDugum.Nodes.Add(altDugum);
                }
            }
        }

        private void UrunleriYukle()
        {
            try
            {
                urunler = veritabani.UrunleriGetir();
                dgvUrunler.Rows.Clear();
                List<int> izinliKategoriIdleri = new List<int>();
                if (filtreKategoriId > 0)
                {
                    AltKategoriKimlikleriniTopla(filtreKategoriId, izinliKategoriIdleri);
                    UstKategoriKimlikleriniTopla(filtreKategoriId, izinliKategoriIdleri);
                }
                foreach (Urun urun in urunler)
                {
                    bool gosterilsinMi = false;
                    if (filtreKategoriId == 0)
                    {
                        gosterilsinMi = true;
                    }
                    else if (izinliKategoriIdleri.Contains(urun.KategoriId))
                    {
                        gosterilsinMi = true;
                    }
                    if (gosterilsinMi)
                    {
                        string fiyatMetni = string.Format("{0:N2} TL", urun.Fiyat);
                        dgvUrunler.Rows.Add(urun.Id, urun.Ad, urun.KategoriAdi, fiyatMetni, urun.Stok);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürünler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AltKategoriKimlikleriniTopla(int kategoriId, List<int> hedefListe)
        {
            if (!hedefListe.Contains(kategoriId))
            {
                hedefListe.Add(kategoriId);
            }
            foreach (Kategori kategori in kategoriler)
            {
                if (kategori.UstKategoriId == kategoriId)
                {
                    AltKategoriKimlikleriniTopla(kategori.Id, hedefListe);
                }
            }
        }

        private void UstKategoriKimlikleriniTopla(int kategoriId, List<int> hedefListe)
        {
            int guncelId = kategoriId;
            while (guncelId > 0)
            {
                Kategori bulunan = null;
                foreach (Kategori kategori in kategoriler)
                {
                    if (kategori.Id == guncelId)
                    {
                        bulunan = kategori;
                        break;
                    }
                }
                if (bulunan == null || bulunan.UstKategoriId == 0)
                {
                    break;
                }
                int ustId = bulunan.UstKategoriId;
                if (hedefListe.Contains(ustId))
                {
                    break;
                }
                hedefListe.Add(ustId);
                guncelId = ustId;
            }
        }

        private void TvKategoriler_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node == null || e.Node.Tag == null)
            {
                return;
            }
            filtreKategoriId = Convert.ToInt32(e.Node.Tag);
            lblFiltreDurum.Text = "Seçili Kategori: " + e.Node.Text;
            UrunleriYukle();
        }

        private void BtnTumUrunler_Click(object sender, EventArgs e)
        {
            filtreKategoriId = 0;
            lblFiltreDurum.Text = "Gösterilen: Tüm Ürünler";
            tvKategoriler.SelectedNode = null;
            UrunleriYukle();
        }

        private void BtnKategoriEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string kategoriAdi = txtKategoriAd.Text;
                int ustKategoriId = 0;
                if (cmbUstKategori.SelectedItem is Kategori)
                {
                    Kategori seciliUst = (Kategori)cmbUstKategori.SelectedItem;
                    ustKategoriId = seciliUst.Id;
                }
                Kategori yeniKategori = new Kategori(0, kategoriAdi, ustKategoriId);
                veritabani.KategoriEkle(yeniKategori);
                txtKategoriAd.Clear();
                KategorileriYukle();
                MessageBox.Show("Kategori başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategori eklenemedi: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnKategoriSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (tvKategoriler.SelectedNode == null || tvKategoriler.SelectedNode.Tag == null)
                {
                    MessageBox.Show("Lütfen silmek istediğiniz kategoriyi ağaçtan seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int seciliId = Convert.ToInt32(tvKategoriler.SelectedNode.Tag);
                string seciliAd = tvKategoriler.SelectedNode.Text;
                DialogResult onay = MessageBox.Show("'" + seciliAd + "' kategorisini silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (onay != DialogResult.Yes)
                {
                    return;
                }
                veritabani.KategoriSil(seciliId);
                filtreKategoriId = 0;
                lblFiltreDurum.Text = "Gösterilen: Tüm Ürünler";
                KategorileriYukle();
                UrunleriYukle();
                MessageBox.Show("Kategori başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategori silinemedi: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private Urun FormdanUrunOlustur(int urunId)
        {
            if (cmbUrunKategori.SelectedItem == null)
            {
                throw new InvalidOperationException("Lütfen ürün için bir kategori seçiniz.");
            }
            Kategori seciliKategori = (Kategori)cmbUrunKategori.SelectedItem;
            decimal fiyat;
            if (!decimal.TryParse(txtUrunFiyat.Text.Trim(), out fiyat))
            {
                throw new ArgumentException("Lütfen geçerli bir sayısal fiyat değeri giriniz (Örn: 1250 veya 99,90).");
            }
            int stok;
            if (!int.TryParse(txtUrunStok.Text.Trim(), out stok))
            {
                throw new ArgumentException("Lütfen geçerli bir tamsayı stok adedi giriniz.");
            }
            Urun urun = new Urun(urunId, txtUrunAd.Text, seciliKategori.Id, seciliKategori.Ad, fiyat, stok);
            return urun;
        }

        private void BtnUrunEkle_Click(object sender, EventArgs e)
        {
            try
            {
                Urun yeniUrun = FormdanUrunOlustur(0);
                veritabani.UrunEkle(yeniUrun);
                UrunFormunuTemizle();
                UrunleriYukle();
                MessageBox.Show("Ürün başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün eklenemedi: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnUrunGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (seciliUrunId <= 0)
                {
                    MessageBox.Show("Lütfen güncellemek için tablodan bir ürün seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Urun guncelUrun = FormdanUrunOlustur(seciliUrunId);
                veritabani.UrunGuncelle(guncelUrun);
                UrunFormunuTemizle();
                UrunleriYukle();
                MessageBox.Show("Ürün bilgileri başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün güncellenemedi: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnUrunSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (seciliUrunId <= 0)
                {
                    MessageBox.Show("Lütfen silmek için tablodan bir ürün seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult onay = MessageBox.Show("Seçili ürünü kalıcı olarak silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (onay != DialogResult.Yes)
                {
                    return;
                }
                veritabani.UrunSil(seciliUrunId);
                UrunFormunuTemizle();
                UrunleriYukle();
                MessageBox.Show("Ürün başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün silinemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            int id = Convert.ToInt32(dgvUrunler.Rows[e.RowIndex].Cells["Id"].Value);
            Urun bulunanUrun = null;
            foreach (Urun urun in urunler)
            {
                if (urun.Id == id)
                {
                    bulunanUrun = urun;
                    break;
                }
            }
            if (bulunanUrun != null)
            {
                seciliUrunId = bulunanUrun.Id;
                txtUrunAd.Text = bulunanUrun.Ad;
                txtUrunFiyat.Text = bulunanUrun.Fiyat.ToString("0.##");
                txtUrunStok.Text = bulunanUrun.Stok.ToString();
                for (int i = 0; i < cmbUrunKategori.Items.Count; i++)
                {
                    Kategori k = (Kategori)cmbUrunKategori.Items[i];
                    if (k.Id == bulunanUrun.KategoriId)
                    {
                        cmbUrunKategori.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void UrunFormunuTemizle()
        {
            seciliUrunId = 0;
            txtUrunAd.Clear();
            txtUrunFiyat.Clear();
            txtUrunStok.Clear();
            dgvUrunler.ClearSelection();
        }

        private void BtnFormTemizle_Click(object sender, EventArgs e)
        {
            UrunFormunuTemizle();
        }

        private void BtnAnaMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
