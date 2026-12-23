namespace KatalogKampanyaMotoru.Formlar
{
    partial class FrmSepet
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSepet));
            this.pnlUst = new System.Windows.Forms.Panel();
            this.btnAnaMenu = new System.Windows.Forms.Button();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlUrunSec = new System.Windows.Forms.Panel();
            this.btnSepeteEkle = new System.Windows.Forms.Button();
            this.txtAdet = new System.Windows.Forms.TextBox();
            this.lblAdet = new System.Windows.Forms.Label();
            this.cmbUrunler = new System.Windows.Forms.ComboBox();
            this.lblUrunSec = new System.Windows.Forms.Label();
            this.lblUrunEkleBaslik = new System.Windows.Forms.Label();
            this.pnlSepetTablo = new System.Windows.Forms.Panel();
            this.btnSepetiTemizle = new System.Windows.Forms.Button();
            this.btnSatirCikar = new System.Windows.Forms.Button();
            this.dgvSepet = new System.Windows.Forms.DataGridView();
            this.lblSepetBaslik = new System.Windows.Forms.Label();
            this.pnlKurallar = new System.Windows.Forms.Panel();
            this.btnKuponKaldir = new System.Windows.Forms.Button();
            this.btnKuponUygula = new System.Windows.Forms.Button();
            this.txtKuponKodu = new System.Windows.Forms.TextBox();
            this.lblKuponGir = new System.Windows.Forms.Label();
            this.cmbAktifKampanya = new System.Windows.Forms.ComboBox();
            this.lblKampanyaSec = new System.Windows.Forms.Label();
            this.lblKuralAciklama = new System.Windows.Forms.Label();
            this.cmbFiyatKurali = new System.Windows.Forms.ComboBox();
            this.lblFiyatKurali = new System.Windows.Forms.Label();
            this.lblKuralBaslik = new System.Windows.Forms.Label();
            this.pnlOzet = new System.Windows.Forms.Panel();
            this.btnSiparisKaydet = new System.Windows.Forms.Button();
            this.lblAktifKampanyaBilgi = new System.Windows.Forms.Label();
            this.lblGenelToplamDeger = new System.Windows.Forms.Label();
            this.lblGenelToplamEtiket = new System.Windows.Forms.Label();
            this.pnlCizgi = new System.Windows.Forms.Panel();
            this.lblKdvDeger = new System.Windows.Forms.Label();
            this.lblKdvEtiket = new System.Windows.Forms.Label();
            this.lblIndirimDeger = new System.Windows.Forms.Label();
            this.lblIndirimEtiket = new System.Windows.Forms.Label();
            this.lblDinamikFarkDeger = new System.Windows.Forms.Label();
            this.lblDinamikFarkEtiket = new System.Windows.Forms.Label();
            this.lblAraToplamDeger = new System.Windows.Forms.Label();
            this.lblAraToplamEtiket = new System.Windows.Forms.Label();
            this.lblOzetBaslik = new System.Windows.Forms.Label();
            this.pnlUst.SuspendLayout();
            this.pnlUrunSec.SuspendLayout();
            this.pnlSepetTablo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSepet)).BeginInit();
            this.pnlKurallar.SuspendLayout();
            this.pnlOzet.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlUst.Controls.Add(this.btnAnaMenu);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Margin = new System.Windows.Forms.Padding(4);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1547, 84);
            this.pnlUst.TabIndex = 0;
            // 
            // btnAnaMenu
            // 
            this.btnAnaMenu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAnaMenu.Location = new System.Drawing.Point(1301, 18);
            this.btnAnaMenu.Margin = new System.Windows.Forms.Padding(4);
            this.btnAnaMenu.Name = "btnAnaMenu";
            this.btnAnaMenu.Size = new System.Drawing.Size(213, 47);
            this.btnAnaMenu.TabIndex = 1;
            this.btnAnaMenu.Text = "Ana Menüye Dön";
            this.btnAnaMenu.UseVisualStyleBackColor = true;
            this.btnAnaMenu.Click += new System.EventHandler(this.BtnAnaMenu_Click);
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(32, 23);
            this.lblBaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(284, 35);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Fiyatlandırma ve Sepet";
            // 
            // pnlUrunSec
            // 
            this.pnlUrunSec.BackColor = System.Drawing.Color.White;
            this.pnlUrunSec.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUrunSec.Controls.Add(this.btnSepeteEkle);
            this.pnlUrunSec.Controls.Add(this.txtAdet);
            this.pnlUrunSec.Controls.Add(this.lblAdet);
            this.pnlUrunSec.Controls.Add(this.cmbUrunler);
            this.pnlUrunSec.Controls.Add(this.lblUrunSec);
            this.pnlUrunSec.Controls.Add(this.lblUrunEkleBaslik);
            this.pnlUrunSec.Location = new System.Drawing.Point(32, 106);
            this.pnlUrunSec.Margin = new System.Windows.Forms.Padding(4);
            this.pnlUrunSec.Name = "pnlUrunSec";
            this.pnlUrunSec.Size = new System.Drawing.Size(943, 150);
            this.pnlUrunSec.TabIndex = 1;
            // 
            // btnSepeteEkle
            // 
            this.btnSepeteEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSepeteEkle.Location = new System.Drawing.Point(720, 71);
            this.btnSepeteEkle.Margin = new System.Windows.Forms.Padding(4);
            this.btnSepeteEkle.Name = "btnSepeteEkle";
            this.btnSepeteEkle.Size = new System.Drawing.Size(200, 47);
            this.btnSepeteEkle.TabIndex = 5;
            this.btnSepeteEkle.Text = "Sepete Ekle";
            this.btnSepeteEkle.UseVisualStyleBackColor = true;
            this.btnSepeteEkle.Click += new System.EventHandler(this.BtnSepeteEkle_Click);
            // 
            // txtAdet
            // 
            this.txtAdet.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAdet.Location = new System.Drawing.Point(576, 81);
            this.txtAdet.Margin = new System.Windows.Forms.Padding(4);
            this.txtAdet.Name = "txtAdet";
            this.txtAdet.Size = new System.Drawing.Size(121, 30);
            this.txtAdet.TabIndex = 4;
            this.txtAdet.Text = "1";
            // 
            // lblAdet
            // 
            this.lblAdet.AutoSize = true;
            this.lblAdet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAdet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblAdet.Location = new System.Drawing.Point(576, 54);
            this.lblAdet.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAdet.Name = "lblAdet";
            this.lblAdet.Size = new System.Drawing.Size(50, 21);
            this.lblAdet.TabIndex = 3;
            this.lblAdet.Text = "Adet:";
            // 
            // cmbUrunler
            // 
            this.cmbUrunler.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrunler.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbUrunler.FormattingEnabled = true;
            this.cmbUrunler.Location = new System.Drawing.Point(21, 81);
            this.cmbUrunler.Margin = new System.Windows.Forms.Padding(4);
            this.cmbUrunler.Name = "cmbUrunler";
            this.cmbUrunler.Size = new System.Drawing.Size(532, 31);
            this.cmbUrunler.TabIndex = 2;
            // 
            // lblUrunSec
            // 
            this.lblUrunSec.AutoSize = true;
            this.lblUrunSec.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUrunSec.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblUrunSec.Location = new System.Drawing.Point(21, 54);
            this.lblUrunSec.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUrunSec.Name = "lblUrunSec";
            this.lblUrunSec.Size = new System.Drawing.Size(144, 21);
            this.lblUrunSec.TabIndex = 1;
            this.lblUrunSec.Text = "Katalogdan Ürün:";
            // 
            // lblUrunEkleBaslik
            // 
            this.lblUrunEkleBaslik.AutoSize = true;
            this.lblUrunEkleBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblUrunEkleBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblUrunEkleBaslik.Location = new System.Drawing.Point(21, 15);
            this.lblUrunEkleBaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUrunEkleBaslik.Name = "lblUrunEkleBaslik";
            this.lblUrunEkleBaslik.Size = new System.Drawing.Size(164, 25);
            this.lblUrunEkleBaslik.TabIndex = 0;
            this.lblUrunEkleBaslik.Text = "Sepete Ürün Ekle";
            // 
            // pnlSepetTablo
            // 
            this.pnlSepetTablo.BackColor = System.Drawing.Color.White;
            this.pnlSepetTablo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSepetTablo.Controls.Add(this.btnSepetiTemizle);
            this.pnlSepetTablo.Controls.Add(this.btnSatirCikar);
            this.pnlSepetTablo.Controls.Add(this.dgvSepet);
            this.pnlSepetTablo.Controls.Add(this.lblSepetBaslik);
            this.pnlSepetTablo.Location = new System.Drawing.Point(32, 276);
            this.pnlSepetTablo.Margin = new System.Windows.Forms.Padding(4);
            this.pnlSepetTablo.Name = "pnlSepetTablo";
            this.pnlSepetTablo.Size = new System.Drawing.Size(943, 553);
            this.pnlSepetTablo.TabIndex = 2;
            // 
            // btnSepetiTemizle
            // 
            this.btnSepetiTemizle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSepetiTemizle.Location = new System.Drawing.Point(736, 12);
            this.btnSepetiTemizle.Margin = new System.Windows.Forms.Padding(4);
            this.btnSepetiTemizle.Name = "btnSepetiTemizle";
            this.btnSepetiTemizle.Size = new System.Drawing.Size(184, 39);
            this.btnSepetiTemizle.TabIndex = 2;
            this.btnSepetiTemizle.Text = "Sepeti Temizle";
            this.btnSepetiTemizle.UseVisualStyleBackColor = true;
            this.btnSepetiTemizle.Click += new System.EventHandler(this.BtnSepetiTemizle_Click);
            // 
            // btnSatirCikar
            // 
            this.btnSatirCikar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSatirCikar.Location = new System.Drawing.Point(531, 12);
            this.btnSatirCikar.Margin = new System.Windows.Forms.Padding(4);
            this.btnSatirCikar.Name = "btnSatirCikar";
            this.btnSatirCikar.Size = new System.Drawing.Size(192, 39);
            this.btnSatirCikar.TabIndex = 1;
            this.btnSatirCikar.Text = "Ürünü Çıkar";
            this.btnSatirCikar.UseVisualStyleBackColor = true;
            this.btnSatirCikar.Click += new System.EventHandler(this.BtnSatirCikar_Click);
            // 
            // dgvSepet
            // 
            this.dgvSepet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSepet.Location = new System.Drawing.Point(21, 64);
            this.dgvSepet.Margin = new System.Windows.Forms.Padding(4);
            this.dgvSepet.Name = "dgvSepet";
            this.dgvSepet.RowHeadersWidth = 51;
            this.dgvSepet.Size = new System.Drawing.Size(899, 468);
            this.dgvSepet.TabIndex = 3;
            // 
            // lblSepetBaslik
            // 
            this.lblSepetBaslik.AutoSize = true;
            this.lblSepetBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSepetBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSepetBaslik.Location = new System.Drawing.Point(21, 17);
            this.lblSepetBaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSepetBaslik.Name = "lblSepetBaslik";
            this.lblSepetBaslik.Size = new System.Drawing.Size(169, 25);
            this.lblSepetBaslik.TabIndex = 0;
            this.lblSepetBaslik.Text = "Sepetteki Ürünler";
            // 
            // pnlKurallar
            // 
            this.pnlKurallar.BackColor = System.Drawing.Color.White;
            this.pnlKurallar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKurallar.Controls.Add(this.btnKuponKaldir);
            this.pnlKurallar.Controls.Add(this.btnKuponUygula);
            this.pnlKurallar.Controls.Add(this.txtKuponKodu);
            this.pnlKurallar.Controls.Add(this.lblKuponGir);
            this.pnlKurallar.Controls.Add(this.cmbAktifKampanya);
            this.pnlKurallar.Controls.Add(this.lblKampanyaSec);
            this.pnlKurallar.Controls.Add(this.lblKuralAciklama);
            this.pnlKurallar.Controls.Add(this.cmbFiyatKurali);
            this.pnlKurallar.Controls.Add(this.lblFiyatKurali);
            this.pnlKurallar.Controls.Add(this.lblKuralBaslik);
            this.pnlKurallar.Location = new System.Drawing.Point(1000, 106);
            this.pnlKurallar.Margin = new System.Windows.Forms.Padding(4);
            this.pnlKurallar.Name = "pnlKurallar";
            this.pnlKurallar.Size = new System.Drawing.Size(514, 352);
            this.pnlKurallar.TabIndex = 3;
            // 
            // btnKuponKaldir
            // 
            this.btnKuponKaldir.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnKuponKaldir.Location = new System.Drawing.Point(376, 258);
            this.btnKuponKaldir.Margin = new System.Windows.Forms.Padding(4);
            this.btnKuponKaldir.Name = "btnKuponKaldir";
            this.btnKuponKaldir.Size = new System.Drawing.Size(112, 37);
            this.btnKuponKaldir.TabIndex = 9;
            this.btnKuponKaldir.Text = "Kaldır";
            this.btnKuponKaldir.UseVisualStyleBackColor = true;
            this.btnKuponKaldir.Click += new System.EventHandler(this.BtnKuponKaldir_Click);
            // 
            // btnKuponUygula
            // 
            this.btnKuponUygula.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnKuponUygula.Location = new System.Drawing.Point(253, 258);
            this.btnKuponUygula.Margin = new System.Windows.Forms.Padding(4);
            this.btnKuponUygula.Name = "btnKuponUygula";
            this.btnKuponUygula.Size = new System.Drawing.Size(115, 37);
            this.btnKuponUygula.TabIndex = 8;
            this.btnKuponUygula.Text = "Uygula";
            this.btnKuponUygula.UseVisualStyleBackColor = true;
            this.btnKuponUygula.Click += new System.EventHandler(this.BtnKuponUygula_Click);
            // 
            // txtKuponKodu
            // 
            this.txtKuponKodu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtKuponKodu.Location = new System.Drawing.Point(21, 261);
            this.txtKuponKodu.Margin = new System.Windows.Forms.Padding(4);
            this.txtKuponKodu.Name = "txtKuponKodu";
            this.txtKuponKodu.Size = new System.Drawing.Size(217, 30);
            this.txtKuponKodu.TabIndex = 7;
            // 
            // lblKuponGir
            // 
            this.lblKuponGir.AutoSize = true;
            this.lblKuponGir.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKuponGir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblKuponGir.Location = new System.Drawing.Point(21, 236);
            this.lblKuponGir.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKuponGir.Name = "lblKuponGir";
            this.lblKuponGir.Size = new System.Drawing.Size(108, 21);
            this.lblKuponGir.TabIndex = 6;
            this.lblKuponGir.Text = "Kupon Kodu:";
            // 
            // cmbAktifKampanya
            // 
            this.cmbAktifKampanya.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAktifKampanya.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbAktifKampanya.FormattingEnabled = true;
            this.cmbAktifKampanya.Location = new System.Drawing.Point(21, 190);
            this.cmbAktifKampanya.Margin = new System.Windows.Forms.Padding(4);
            this.cmbAktifKampanya.Name = "cmbAktifKampanya";
            this.cmbAktifKampanya.Size = new System.Drawing.Size(465, 29);
            this.cmbAktifKampanya.TabIndex = 5;
            this.cmbAktifKampanya.SelectedIndexChanged += new System.EventHandler(this.CmbAktifKampanya_SelectedIndexChanged);
            // 
            // lblKampanyaSec
            // 
            this.lblKampanyaSec.AutoSize = true;
            this.lblKampanyaSec.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKampanyaSec.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblKampanyaSec.Location = new System.Drawing.Point(21, 165);
            this.lblKampanyaSec.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKampanyaSec.Name = "lblKampanyaSec";
            this.lblKampanyaSec.Size = new System.Drawing.Size(95, 21);
            this.lblKampanyaSec.TabIndex = 4;
            this.lblKampanyaSec.Text = "Kampanya:";
            // 
            // lblKuralAciklama
            // 
            this.lblKuralAciklama.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblKuralAciklama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKuralAciklama.Location = new System.Drawing.Point(21, 116);
            this.lblKuralAciklama.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKuralAciklama.Name = "lblKuralAciklama";
            this.lblKuralAciklama.Size = new System.Drawing.Size(467, 42);
            this.lblKuralAciklama.TabIndex = 3;
            this.lblKuralAciklama.Text = "Kural açıklaması";
            // 
            // cmbFiyatKurali
            // 
            this.cmbFiyatKurali.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiyatKurali.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbFiyatKurali.FormattingEnabled = true;
            this.cmbFiyatKurali.Location = new System.Drawing.Point(21, 79);
            this.cmbFiyatKurali.Margin = new System.Windows.Forms.Padding(4);
            this.cmbFiyatKurali.Name = "cmbFiyatKurali";
            this.cmbFiyatKurali.Size = new System.Drawing.Size(465, 31);
            this.cmbFiyatKurali.TabIndex = 2;
            this.cmbFiyatKurali.SelectedIndexChanged += new System.EventHandler(this.CmbFiyatKurali_SelectedIndexChanged);
            // 
            // lblFiyatKurali
            // 
            this.lblFiyatKurali.AutoSize = true;
            this.lblFiyatKurali.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFiyatKurali.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblFiyatKurali.Location = new System.Drawing.Point(21, 54);
            this.lblFiyatKurali.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFiyatKurali.Name = "lblFiyatKurali";
            this.lblFiyatKurali.Size = new System.Drawing.Size(169, 21);
            this.lblFiyatKurali.TabIndex = 1;
            this.lblFiyatKurali.Text = "Fiyatlandırma Kuralı:";
            // 
            // lblKuralBaslik
            // 
            this.lblKuralBaslik.AutoSize = true;
            this.lblKuralBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblKuralBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblKuralBaslik.Location = new System.Drawing.Point(21, 15);
            this.lblKuralBaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKuralBaslik.Name = "lblKuralBaslik";
            this.lblKuralBaslik.Size = new System.Drawing.Size(318, 25);
            this.lblKuralBaslik.TabIndex = 0;
            this.lblKuralBaslik.Text = "Fiyatlandırma ve Kampanya Seçimi";
            // 
            // pnlOzet
            // 
            this.pnlOzet.BackColor = System.Drawing.Color.White;
            this.pnlOzet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOzet.Controls.Add(this.btnSiparisKaydet);
            this.pnlOzet.Controls.Add(this.lblAktifKampanyaBilgi);
            this.pnlOzet.Controls.Add(this.lblGenelToplamDeger);
            this.pnlOzet.Controls.Add(this.lblGenelToplamEtiket);
            this.pnlOzet.Controls.Add(this.pnlCizgi);
            this.pnlOzet.Controls.Add(this.lblKdvDeger);
            this.pnlOzet.Controls.Add(this.lblKdvEtiket);
            this.pnlOzet.Controls.Add(this.lblIndirimDeger);
            this.pnlOzet.Controls.Add(this.lblIndirimEtiket);
            this.pnlOzet.Controls.Add(this.lblDinamikFarkDeger);
            this.pnlOzet.Controls.Add(this.lblDinamikFarkEtiket);
            this.pnlOzet.Controls.Add(this.lblAraToplamDeger);
            this.pnlOzet.Controls.Add(this.lblAraToplamEtiket);
            this.pnlOzet.Controls.Add(this.lblOzetBaslik);
            this.pnlOzet.Location = new System.Drawing.Point(1000, 475);
            this.pnlOzet.Margin = new System.Windows.Forms.Padding(4);
            this.pnlOzet.Name = "pnlOzet";
            this.pnlOzet.Size = new System.Drawing.Size(514, 354);
            this.pnlOzet.TabIndex = 4;
            // 
            // btnSiparisKaydet
            // 
            this.btnSiparisKaydet.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSiparisKaydet.Location = new System.Drawing.Point(21, 286);
            this.btnSiparisKaydet.Margin = new System.Windows.Forms.Padding(4);
            this.btnSiparisKaydet.Name = "btnSiparisKaydet";
            this.btnSiparisKaydet.Size = new System.Drawing.Size(467, 52);
            this.btnSiparisKaydet.TabIndex = 13;
            this.btnSiparisKaydet.Text = "Siparişi Kaydet";
            this.btnSiparisKaydet.UseVisualStyleBackColor = true;
            this.btnSiparisKaydet.Click += new System.EventHandler(this.BtnSiparisKaydet_Click);
            // 
            // lblAktifKampanyaBilgi
            // 
            this.lblAktifKampanyaBilgi.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAktifKampanyaBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblAktifKampanyaBilgi.Location = new System.Drawing.Point(21, 244);
            this.lblAktifKampanyaBilgi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAktifKampanyaBilgi.Name = "lblAktifKampanyaBilgi";
            this.lblAktifKampanyaBilgi.Size = new System.Drawing.Size(467, 34);
            this.lblAktifKampanyaBilgi.TabIndex = 12;
            this.lblAktifKampanyaBilgi.Text = "Uygulanan Kampanya: Yok";
            // 
            // lblGenelToplamDeger
            // 
            this.lblGenelToplamDeger.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblGenelToplamDeger.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblGenelToplamDeger.Location = new System.Drawing.Point(213, 204);
            this.lblGenelToplamDeger.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGenelToplamDeger.Name = "lblGenelToplamDeger";
            this.lblGenelToplamDeger.Size = new System.Drawing.Size(275, 32);
            this.lblGenelToplamDeger.TabIndex = 11;
            this.lblGenelToplamDeger.Text = "0,00 TL";
            this.lblGenelToplamDeger.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblGenelToplamEtiket
            // 
            this.lblGenelToplamEtiket.AutoSize = true;
            this.lblGenelToplamEtiket.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblGenelToplamEtiket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblGenelToplamEtiket.Location = new System.Drawing.Point(21, 207);
            this.lblGenelToplamEtiket.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGenelToplamEtiket.Name = "lblGenelToplamEtiket";
            this.lblGenelToplamEtiket.Size = new System.Drawing.Size(166, 28);
            this.lblGenelToplamEtiket.TabIndex = 10;
            this.lblGenelToplamEtiket.Text = "GENEL TOPLAM:";
            // 
            // pnlCizgi
            // 
            this.pnlCizgi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pnlCizgi.Location = new System.Drawing.Point(21, 194);
            this.pnlCizgi.Margin = new System.Windows.Forms.Padding(4);
            this.pnlCizgi.Name = "pnlCizgi";
            this.pnlCizgi.Size = new System.Drawing.Size(467, 2);
            this.pnlCizgi.TabIndex = 9;
            // 
            // lblKdvDeger
            // 
            this.lblKdvDeger.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKdvDeger.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblKdvDeger.Location = new System.Drawing.Point(267, 160);
            this.lblKdvDeger.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKdvDeger.Name = "lblKdvDeger";
            this.lblKdvDeger.Size = new System.Drawing.Size(221, 25);
            this.lblKdvDeger.TabIndex = 8;
            this.lblKdvDeger.Text = "0,00 TL";
            this.lblKdvDeger.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblKdvEtiket
            // 
            this.lblKdvEtiket.AutoSize = true;
            this.lblKdvEtiket.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKdvEtiket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblKdvEtiket.Location = new System.Drawing.Point(21, 160);
            this.lblKdvEtiket.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKdvEtiket.Name = "lblKdvEtiket";
            this.lblKdvEtiket.Size = new System.Drawing.Size(94, 23);
            this.lblKdvEtiket.TabIndex = 7;
            this.lblKdvEtiket.Text = "KDV (%20):";
            // 
            // lblIndirimDeger
            // 
            this.lblIndirimDeger.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblIndirimDeger.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblIndirimDeger.Location = new System.Drawing.Point(267, 126);
            this.lblIndirimDeger.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIndirimDeger.Name = "lblIndirimDeger";
            this.lblIndirimDeger.Size = new System.Drawing.Size(221, 25);
            this.lblIndirimDeger.TabIndex = 6;
            this.lblIndirimDeger.Text = "-0,00 TL";
            this.lblIndirimDeger.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblIndirimEtiket
            // 
            this.lblIndirimEtiket.AutoSize = true;
            this.lblIndirimEtiket.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblIndirimEtiket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblIndirimEtiket.Location = new System.Drawing.Point(21, 126);
            this.lblIndirimEtiket.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIndirimEtiket.Name = "lblIndirimEtiket";
            this.lblIndirimEtiket.Size = new System.Drawing.Size(157, 23);
            this.lblIndirimEtiket.TabIndex = 5;
            this.lblIndirimEtiket.Text = "Kampanya İndirimi:";
            // 
            // lblDinamikFarkDeger
            // 
            this.lblDinamikFarkDeger.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDinamikFarkDeger.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblDinamikFarkDeger.Location = new System.Drawing.Point(267, 91);
            this.lblDinamikFarkDeger.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDinamikFarkDeger.Name = "lblDinamikFarkDeger";
            this.lblDinamikFarkDeger.Size = new System.Drawing.Size(221, 25);
            this.lblDinamikFarkDeger.TabIndex = 4;
            this.lblDinamikFarkDeger.Text = "0,00 TL";
            this.lblDinamikFarkDeger.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDinamikFarkEtiket
            // 
            this.lblDinamikFarkEtiket.AutoSize = true;
            this.lblDinamikFarkEtiket.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDinamikFarkEtiket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDinamikFarkEtiket.Location = new System.Drawing.Point(21, 91);
            this.lblDinamikFarkEtiket.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDinamikFarkEtiket.Name = "lblDinamikFarkEtiket";
            this.lblDinamikFarkEtiket.Size = new System.Drawing.Size(155, 23);
            this.lblDinamikFarkEtiket.TabIndex = 3;
            this.lblDinamikFarkEtiket.Text = "Dinamik Fiyat Farkı:";
            // 
            // lblAraToplamDeger
            // 
            this.lblAraToplamDeger.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAraToplamDeger.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblAraToplamDeger.Location = new System.Drawing.Point(267, 57);
            this.lblAraToplamDeger.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAraToplamDeger.Name = "lblAraToplamDeger";
            this.lblAraToplamDeger.Size = new System.Drawing.Size(221, 25);
            this.lblAraToplamDeger.TabIndex = 2;
            this.lblAraToplamDeger.Text = "0,00 TL";
            this.lblAraToplamDeger.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblAraToplamEtiket
            // 
            this.lblAraToplamEtiket.AutoSize = true;
            this.lblAraToplamEtiket.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAraToplamEtiket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblAraToplamEtiket.Location = new System.Drawing.Point(21, 57);
            this.lblAraToplamEtiket.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAraToplamEtiket.Name = "lblAraToplamEtiket";
            this.lblAraToplamEtiket.Size = new System.Drawing.Size(100, 23);
            this.lblAraToplamEtiket.TabIndex = 1;
            this.lblAraToplamEtiket.Text = "Ara Toplam:";
            // 
            // lblOzetBaslik
            // 
            this.lblOzetBaslik.AutoSize = true;
            this.lblOzetBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblOzetBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblOzetBaslik.Location = new System.Drawing.Point(21, 15);
            this.lblOzetBaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOzetBaslik.Name = "lblOzetBaslik";
            this.lblOzetBaslik.Size = new System.Drawing.Size(121, 25);
            this.lblOzetBaslik.TabIndex = 0;
            this.lblOzetBaslik.Text = "Sipariş Özeti";
            // 
            // FrmSepet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1547, 857);
            this.Controls.Add(this.pnlOzet);
            this.Controls.Add(this.pnlKurallar);
            this.Controls.Add(this.pnlSepetTablo);
            this.Controls.Add(this.pnlUrunSec);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "FrmSepet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fiyatlandırma ve Sepet";
            this.Load += new System.EventHandler(this.FrmSepet_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlUrunSec.ResumeLayout(false);
            this.pnlUrunSec.PerformLayout();
            this.pnlSepetTablo.ResumeLayout(false);
            this.pnlSepetTablo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSepet)).EndInit();
            this.pnlKurallar.ResumeLayout(false);
            this.pnlKurallar.PerformLayout();
            this.pnlOzet.ResumeLayout(false);
            this.pnlOzet.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Button btnAnaMenu;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlUrunSec;
        private System.Windows.Forms.Button btnSepeteEkle;
        private System.Windows.Forms.TextBox txtAdet;
        private System.Windows.Forms.Label lblAdet;
        private System.Windows.Forms.ComboBox cmbUrunler;
        private System.Windows.Forms.Label lblUrunSec;
        private System.Windows.Forms.Label lblUrunEkleBaslik;
        private System.Windows.Forms.Panel pnlSepetTablo;
        private System.Windows.Forms.Button btnSepetiTemizle;
        private System.Windows.Forms.Button btnSatirCikar;
        private System.Windows.Forms.DataGridView dgvSepet;
        private System.Windows.Forms.Label lblSepetBaslik;
        private System.Windows.Forms.Panel pnlKurallar;
        private System.Windows.Forms.Button btnKuponKaldir;
        private System.Windows.Forms.Button btnKuponUygula;
        private System.Windows.Forms.TextBox txtKuponKodu;
        private System.Windows.Forms.Label lblKuponGir;
        private System.Windows.Forms.ComboBox cmbAktifKampanya;
        private System.Windows.Forms.Label lblKampanyaSec;
        private System.Windows.Forms.Label lblKuralAciklama;
        private System.Windows.Forms.ComboBox cmbFiyatKurali;
        private System.Windows.Forms.Label lblFiyatKurali;
        private System.Windows.Forms.Label lblKuralBaslik;
        private System.Windows.Forms.Panel pnlOzet;
        private System.Windows.Forms.Button btnSiparisKaydet;
        private System.Windows.Forms.Label lblAktifKampanyaBilgi;
        private System.Windows.Forms.Label lblGenelToplamDeger;
        private System.Windows.Forms.Label lblGenelToplamEtiket;
        private System.Windows.Forms.Panel pnlCizgi;
        private System.Windows.Forms.Label lblKdvDeger;
        private System.Windows.Forms.Label lblKdvEtiket;
        private System.Windows.Forms.Label lblIndirimDeger;
        private System.Windows.Forms.Label lblIndirimEtiket;
        private System.Windows.Forms.Label lblDinamikFarkDeger;
        private System.Windows.Forms.Label lblDinamikFarkEtiket;
        private System.Windows.Forms.Label lblAraToplamDeger;
        private System.Windows.Forms.Label lblAraToplamEtiket;
        private System.Windows.Forms.Label lblOzetBaslik;
    }
}
