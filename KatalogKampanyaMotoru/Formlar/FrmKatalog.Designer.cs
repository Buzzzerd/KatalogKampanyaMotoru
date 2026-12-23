namespace KatalogKampanyaMotoru.Formlar
{
    partial class FrmKatalog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmKatalog));
            this.pnlUst = new System.Windows.Forms.Panel();
            this.btnAnaMenu = new System.Windows.Forms.Button();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlKategori = new System.Windows.Forms.Panel();
            this.btnTumUrunler = new System.Windows.Forms.Button();
            this.btnKategoriSil = new System.Windows.Forms.Button();
            this.btnKategoriEkle = new System.Windows.Forms.Button();
            this.cmbUstKategori = new System.Windows.Forms.ComboBox();
            this.lblUstKategori = new System.Windows.Forms.Label();
            this.txtKategoriAd = new System.Windows.Forms.TextBox();
            this.lblKategoriAd = new System.Windows.Forms.Label();
            this.tvKategoriler = new System.Windows.Forms.TreeView();
            this.lblKategoriBaslik = new System.Windows.Forms.Label();
            this.pnlUrunForm = new System.Windows.Forms.Panel();
            this.btnFormTemizle = new System.Windows.Forms.Button();
            this.btnUrunSil = new System.Windows.Forms.Button();
            this.btnUrunGuncelle = new System.Windows.Forms.Button();
            this.btnUrunEkle = new System.Windows.Forms.Button();
            this.txtUrunStok = new System.Windows.Forms.TextBox();
            this.lblUrunStok = new System.Windows.Forms.Label();
            this.txtUrunFiyat = new System.Windows.Forms.TextBox();
            this.lblUrunFiyat = new System.Windows.Forms.Label();
            this.cmbUrunKategori = new System.Windows.Forms.ComboBox();
            this.lblUrunKategori = new System.Windows.Forms.Label();
            this.txtUrunAd = new System.Windows.Forms.TextBox();
            this.lblUrunAd = new System.Windows.Forms.Label();
            this.lblUrunIslemBaslik = new System.Windows.Forms.Label();
            this.pnlUrunTablo = new System.Windows.Forms.Panel();
            this.lblFiltreDurum = new System.Windows.Forms.Label();
            this.dgvUrunler = new System.Windows.Forms.DataGridView();
            this.lblUrunListeBaslik = new System.Windows.Forms.Label();
            this.pnlUst.SuspendLayout();
            this.pnlKategori.SuspendLayout();
            this.pnlUrunForm.SuspendLayout();
            this.pnlUrunTablo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).BeginInit();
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
            this.pnlUst.Size = new System.Drawing.Size(1493, 84);
            this.pnlUst.TabIndex = 0;
            // 
            // btnAnaMenu
            // 
            this.btnAnaMenu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAnaMenu.Location = new System.Drawing.Point(1248, 18);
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
            this.lblBaslik.Size = new System.Drawing.Size(326, 35);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Ürün ve Kategori Yönetimi";
            // 
            // pnlKategori
            // 
            this.pnlKategori.BackColor = System.Drawing.Color.White;
            this.pnlKategori.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKategori.Controls.Add(this.btnTumUrunler);
            this.pnlKategori.Controls.Add(this.btnKategoriSil);
            this.pnlKategori.Controls.Add(this.btnKategoriEkle);
            this.pnlKategori.Controls.Add(this.cmbUstKategori);
            this.pnlKategori.Controls.Add(this.lblUstKategori);
            this.pnlKategori.Controls.Add(this.txtKategoriAd);
            this.pnlKategori.Controls.Add(this.lblKategoriAd);
            this.pnlKategori.Controls.Add(this.tvKategoriler);
            this.pnlKategori.Controls.Add(this.lblKategoriBaslik);
            this.pnlKategori.Location = new System.Drawing.Point(32, 106);
            this.pnlKategori.Margin = new System.Windows.Forms.Padding(4);
            this.pnlKategori.Name = "pnlKategori";
            this.pnlKategori.Size = new System.Drawing.Size(439, 711);
            this.pnlKategori.TabIndex = 1;
            // 
            // btnTumUrunler
            // 
            this.btnTumUrunler.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTumUrunler.Location = new System.Drawing.Point(21, 423);
            this.btnTumUrunler.Margin = new System.Windows.Forms.Padding(4);
            this.btnTumUrunler.Name = "btnTumUrunler";
            this.btnTumUrunler.Size = new System.Drawing.Size(395, 39);
            this.btnTumUrunler.TabIndex = 2;
            this.btnTumUrunler.Text = "Tüm Ürünleri Göster";
            this.btnTumUrunler.UseVisualStyleBackColor = true;
            this.btnTumUrunler.Click += new System.EventHandler(this.BtnTumUrunler_Click);
            // 
            // btnKategoriSil
            // 
            this.btnKategoriSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKategoriSil.Location = new System.Drawing.Point(227, 630);
            this.btnKategoriSil.Margin = new System.Windows.Forms.Padding(4);
            this.btnKategoriSil.Name = "btnKategoriSil";
            this.btnKategoriSil.Size = new System.Drawing.Size(189, 49);
            this.btnKategoriSil.TabIndex = 8;
            this.btnKategoriSil.Text = "Kategoriyi Sil";
            this.btnKategoriSil.UseVisualStyleBackColor = true;
            this.btnKategoriSil.Click += new System.EventHandler(this.BtnKategoriSil_Click);
            // 
            // btnKategoriEkle
            // 
            this.btnKategoriEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKategoriEkle.Location = new System.Drawing.Point(21, 630);
            this.btnKategoriEkle.Margin = new System.Windows.Forms.Padding(4);
            this.btnKategoriEkle.Name = "btnKategoriEkle";
            this.btnKategoriEkle.Size = new System.Drawing.Size(189, 49);
            this.btnKategoriEkle.TabIndex = 7;
            this.btnKategoriEkle.Text = "Kategori Ekle";
            this.btnKategoriEkle.UseVisualStyleBackColor = true;
            this.btnKategoriEkle.Click += new System.EventHandler(this.BtnKategoriEkle_Click);
            // 
            // cmbUstKategori
            // 
            this.cmbUstKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUstKategori.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbUstKategori.FormattingEnabled = true;
            this.cmbUstKategori.Location = new System.Drawing.Point(21, 576);
            this.cmbUstKategori.Margin = new System.Windows.Forms.Padding(4);
            this.cmbUstKategori.Name = "cmbUstKategori";
            this.cmbUstKategori.Size = new System.Drawing.Size(393, 31);
            this.cmbUstKategori.TabIndex = 6;
            // 
            // lblUstKategori
            // 
            this.lblUstKategori.AutoSize = true;
            this.lblUstKategori.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUstKategori.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblUstKategori.Location = new System.Drawing.Point(21, 551);
            this.lblUstKategori.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUstKategori.Name = "lblUstKategori";
            this.lblUstKategori.Size = new System.Drawing.Size(108, 21);
            this.lblUstKategori.TabIndex = 5;
            this.lblUstKategori.Text = "Üst Kategori:";
            // 
            // txtKategoriAd
            // 
            this.txtKategoriAd.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtKategoriAd.Location = new System.Drawing.Point(21, 507);
            this.txtKategoriAd.Margin = new System.Windows.Forms.Padding(4);
            this.txtKategoriAd.Name = "txtKategoriAd";
            this.txtKategoriAd.Size = new System.Drawing.Size(393, 30);
            this.txtKategoriAd.TabIndex = 4;
            // 
            // lblKategoriAd
            // 
            this.lblKategoriAd.AutoSize = true;
            this.lblKategoriAd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKategoriAd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblKategoriAd.Location = new System.Drawing.Point(21, 482);
            this.lblKategoriAd.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKategoriAd.Name = "lblKategoriAd";
            this.lblKategoriAd.Size = new System.Drawing.Size(146, 21);
            this.lblKategoriAd.TabIndex = 3;
            this.lblKategoriAd.Text = "Yeni Kategori Adı:";
            // 
            // tvKategoriler
            // 
            this.tvKategoriler.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tvKategoriler.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tvKategoriler.HideSelection = false;
            this.tvKategoriler.Location = new System.Drawing.Point(21, 54);
            this.tvKategoriler.Margin = new System.Windows.Forms.Padding(4);
            this.tvKategoriler.Name = "tvKategoriler";
            this.tvKategoriler.Size = new System.Drawing.Size(394, 356);
            this.tvKategoriler.TabIndex = 1;
            this.tvKategoriler.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TvKategoriler_AfterSelect);
            // 
            // lblKategoriBaslik
            // 
            this.lblKategoriBaslik.AutoSize = true;
            this.lblKategoriBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblKategoriBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblKategoriBaslik.Location = new System.Drawing.Point(19, 17);
            this.lblKategoriBaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKategoriBaslik.Name = "lblKategoriBaslik";
            this.lblKategoriBaslik.Size = new System.Drawing.Size(111, 25);
            this.lblKategoriBaslik.TabIndex = 0;
            this.lblKategoriBaslik.Text = "Kategoriler";
            // 
            // pnlUrunForm
            // 
            this.pnlUrunForm.BackColor = System.Drawing.Color.White;
            this.pnlUrunForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUrunForm.Controls.Add(this.btnFormTemizle);
            this.pnlUrunForm.Controls.Add(this.btnUrunSil);
            this.pnlUrunForm.Controls.Add(this.btnUrunGuncelle);
            this.pnlUrunForm.Controls.Add(this.btnUrunEkle);
            this.pnlUrunForm.Controls.Add(this.txtUrunStok);
            this.pnlUrunForm.Controls.Add(this.lblUrunStok);
            this.pnlUrunForm.Controls.Add(this.txtUrunFiyat);
            this.pnlUrunForm.Controls.Add(this.lblUrunFiyat);
            this.pnlUrunForm.Controls.Add(this.cmbUrunKategori);
            this.pnlUrunForm.Controls.Add(this.lblUrunKategori);
            this.pnlUrunForm.Controls.Add(this.txtUrunAd);
            this.pnlUrunForm.Controls.Add(this.lblUrunAd);
            this.pnlUrunForm.Controls.Add(this.lblUrunIslemBaslik);
            this.pnlUrunForm.Location = new System.Drawing.Point(499, 106);
            this.pnlUrunForm.Margin = new System.Windows.Forms.Padding(4);
            this.pnlUrunForm.Name = "pnlUrunForm";
            this.pnlUrunForm.Size = new System.Drawing.Size(962, 243);
            this.pnlUrunForm.TabIndex = 2;
            // 
            // btnFormTemizle
            // 
            this.btnFormTemizle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnFormTemizle.Location = new System.Drawing.Point(717, 158);
            this.btnFormTemizle.Margin = new System.Windows.Forms.Padding(4);
            this.btnFormTemizle.Name = "btnFormTemizle";
            this.btnFormTemizle.Size = new System.Drawing.Size(221, 52);
            this.btnFormTemizle.TabIndex = 12;
            this.btnFormTemizle.Text = "Temizle";
            this.btnFormTemizle.UseVisualStyleBackColor = true;
            this.btnFormTemizle.Click += new System.EventHandler(this.BtnFormTemizle_Click);
            // 
            // btnUrunSil
            // 
            this.btnUrunSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUrunSil.Location = new System.Drawing.Point(485, 158);
            this.btnUrunSil.Margin = new System.Windows.Forms.Padding(4);
            this.btnUrunSil.Name = "btnUrunSil";
            this.btnUrunSil.Size = new System.Drawing.Size(213, 52);
            this.btnUrunSil.TabIndex = 11;
            this.btnUrunSil.Text = "Ürünü Sil";
            this.btnUrunSil.UseVisualStyleBackColor = true;
            this.btnUrunSil.Click += new System.EventHandler(this.BtnUrunSil_Click);
            // 
            // btnUrunGuncelle
            // 
            this.btnUrunGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUrunGuncelle.Location = new System.Drawing.Point(253, 158);
            this.btnUrunGuncelle.Margin = new System.Windows.Forms.Padding(4);
            this.btnUrunGuncelle.Name = "btnUrunGuncelle";
            this.btnUrunGuncelle.Size = new System.Drawing.Size(213, 52);
            this.btnUrunGuncelle.TabIndex = 10;
            this.btnUrunGuncelle.Text = "Ürünü Güncelle";
            this.btnUrunGuncelle.UseVisualStyleBackColor = true;
            this.btnUrunGuncelle.Click += new System.EventHandler(this.BtnUrunGuncelle_Click);
            // 
            // btnUrunEkle
            // 
            this.btnUrunEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUrunEkle.Location = new System.Drawing.Point(21, 158);
            this.btnUrunEkle.Margin = new System.Windows.Forms.Padding(4);
            this.btnUrunEkle.Name = "btnUrunEkle";
            this.btnUrunEkle.Size = new System.Drawing.Size(213, 52);
            this.btnUrunEkle.TabIndex = 9;
            this.btnUrunEkle.Text = "Ürün Ekle";
            this.btnUrunEkle.UseVisualStyleBackColor = true;
            this.btnUrunEkle.Click += new System.EventHandler(this.BtnUrunEkle_Click);
            // 
            // txtUrunStok
            // 
            this.txtUrunStok.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUrunStok.Location = new System.Drawing.Point(792, 84);
            this.txtUrunStok.Margin = new System.Windows.Forms.Padding(4);
            this.txtUrunStok.Name = "txtUrunStok";
            this.txtUrunStok.Size = new System.Drawing.Size(145, 30);
            this.txtUrunStok.TabIndex = 8;
            // 
            // lblUrunStok
            // 
            this.lblUrunStok.AutoSize = true;
            this.lblUrunStok.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUrunStok.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblUrunStok.Location = new System.Drawing.Point(792, 59);
            this.lblUrunStok.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUrunStok.Name = "lblUrunStok";
            this.lblUrunStok.Size = new System.Drawing.Size(97, 21);
            this.lblUrunStok.TabIndex = 7;
            this.lblUrunStok.Text = "Stok Adedi:";
            // 
            // txtUrunFiyat
            // 
            this.txtUrunFiyat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUrunFiyat.Location = new System.Drawing.Point(605, 84);
            this.txtUrunFiyat.Margin = new System.Windows.Forms.Padding(4);
            this.txtUrunFiyat.Name = "txtUrunFiyat";
            this.txtUrunFiyat.Size = new System.Drawing.Size(164, 30);
            this.txtUrunFiyat.TabIndex = 6;
            // 
            // lblUrunFiyat
            // 
            this.lblUrunFiyat.AutoSize = true;
            this.lblUrunFiyat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUrunFiyat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblUrunFiyat.Location = new System.Drawing.Point(605, 59);
            this.lblUrunFiyat.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUrunFiyat.Name = "lblUrunFiyat";
            this.lblUrunFiyat.Size = new System.Drawing.Size(129, 21);
            this.lblUrunFiyat.TabIndex = 5;
            this.lblUrunFiyat.Text = "Birim Fiyat (TL):";
            // 
            // cmbUrunKategori
            // 
            this.cmbUrunKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrunKategori.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbUrunKategori.FormattingEnabled = true;
            this.cmbUrunKategori.Location = new System.Drawing.Point(349, 84);
            this.cmbUrunKategori.Margin = new System.Windows.Forms.Padding(4);
            this.cmbUrunKategori.Name = "cmbUrunKategori";
            this.cmbUrunKategori.Size = new System.Drawing.Size(233, 31);
            this.cmbUrunKategori.TabIndex = 4;
            // 
            // lblUrunKategori
            // 
            this.lblUrunKategori.AutoSize = true;
            this.lblUrunKategori.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUrunKategori.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblUrunKategori.Location = new System.Drawing.Point(349, 59);
            this.lblUrunKategori.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUrunKategori.Name = "lblUrunKategori";
            this.lblUrunKategori.Size = new System.Drawing.Size(79, 21);
            this.lblUrunKategori.TabIndex = 3;
            this.lblUrunKategori.Text = "Kategori:";
            // 
            // txtUrunAd
            // 
            this.txtUrunAd.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUrunAd.Location = new System.Drawing.Point(21, 84);
            this.txtUrunAd.Margin = new System.Windows.Forms.Padding(4);
            this.txtUrunAd.Name = "txtUrunAd";
            this.txtUrunAd.Size = new System.Drawing.Size(305, 30);
            this.txtUrunAd.TabIndex = 2;
            // 
            // lblUrunAd
            // 
            this.lblUrunAd.AutoSize = true;
            this.lblUrunAd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUrunAd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblUrunAd.Location = new System.Drawing.Point(21, 59);
            this.lblUrunAd.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUrunAd.Name = "lblUrunAd";
            this.lblUrunAd.Size = new System.Drawing.Size(82, 21);
            this.lblUrunAd.TabIndex = 1;
            this.lblUrunAd.Text = "Ürün Adı:";
            // 
            // lblUrunIslemBaslik
            // 
            this.lblUrunIslemBaslik.AutoSize = true;
            this.lblUrunIslemBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblUrunIslemBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblUrunIslemBaslik.Location = new System.Drawing.Point(21, 17);
            this.lblUrunIslemBaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUrunIslemBaslik.Name = "lblUrunIslemBaslik";
            this.lblUrunIslemBaslik.Size = new System.Drawing.Size(130, 25);
            this.lblUrunIslemBaslik.TabIndex = 0;
            this.lblUrunIslemBaslik.Text = "Ürün Bilgileri";
            // 
            // pnlUrunTablo
            // 
            this.pnlUrunTablo.BackColor = System.Drawing.Color.White;
            this.pnlUrunTablo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUrunTablo.Controls.Add(this.lblFiltreDurum);
            this.pnlUrunTablo.Controls.Add(this.dgvUrunler);
            this.pnlUrunTablo.Controls.Add(this.lblUrunListeBaslik);
            this.pnlUrunTablo.Location = new System.Drawing.Point(499, 369);
            this.pnlUrunTablo.Margin = new System.Windows.Forms.Padding(4);
            this.pnlUrunTablo.Name = "pnlUrunTablo";
            this.pnlUrunTablo.Size = new System.Drawing.Size(962, 448);
            this.pnlUrunTablo.TabIndex = 3;
            // 
            // lblFiltreDurum
            // 
            this.lblFiltreDurum.AutoSize = true;
            this.lblFiltreDurum.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFiltreDurum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblFiltreDurum.Location = new System.Drawing.Point(427, 20);
            this.lblFiltreDurum.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFiltreDurum.Name = "lblFiltreDurum";
            this.lblFiltreDurum.Size = new System.Drawing.Size(191, 21);
            this.lblFiltreDurum.TabIndex = 1;
            this.lblFiltreDurum.Text = "Gösterilen: Tüm Ürünler";
            // 
            // dgvUrunler
            // 
            this.dgvUrunler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUrunler.Location = new System.Drawing.Point(21, 57);
            this.dgvUrunler.Margin = new System.Windows.Forms.Padding(4);
            this.dgvUrunler.Name = "dgvUrunler";
            this.dgvUrunler.RowHeadersWidth = 51;
            this.dgvUrunler.Size = new System.Drawing.Size(917, 369);
            this.dgvUrunler.TabIndex = 2;
            this.dgvUrunler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvUrunler_CellClick);
            // 
            // lblUrunListeBaslik
            // 
            this.lblUrunListeBaslik.AutoSize = true;
            this.lblUrunListeBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblUrunListeBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblUrunListeBaslik.Location = new System.Drawing.Point(21, 17);
            this.lblUrunListeBaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUrunListeBaslik.Name = "lblUrunListeBaslik";
            this.lblUrunListeBaslik.Size = new System.Drawing.Size(116, 25);
            this.lblUrunListeBaslik.TabIndex = 0;
            this.lblUrunListeBaslik.Text = "Ürün Listesi";
            // 
            // FrmKatalog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1493, 844);
            this.Controls.Add(this.pnlUrunTablo);
            this.Controls.Add(this.pnlUrunForm);
            this.Controls.Add(this.pnlKategori);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "FrmKatalog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ürün ve Kategori Yönetimi";
            this.Load += new System.EventHandler(this.FrmKatalog_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlKategori.ResumeLayout(false);
            this.pnlKategori.PerformLayout();
            this.pnlUrunForm.ResumeLayout(false);
            this.pnlUrunForm.PerformLayout();
            this.pnlUrunTablo.ResumeLayout(false);
            this.pnlUrunTablo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Button btnAnaMenu;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlKategori;
        private System.Windows.Forms.Button btnTumUrunler;
        private System.Windows.Forms.Button btnKategoriSil;
        private System.Windows.Forms.Button btnKategoriEkle;
        private System.Windows.Forms.ComboBox cmbUstKategori;
        private System.Windows.Forms.Label lblUstKategori;
        private System.Windows.Forms.TextBox txtKategoriAd;
        private System.Windows.Forms.Label lblKategoriAd;
        private System.Windows.Forms.TreeView tvKategoriler;
        private System.Windows.Forms.Label lblKategoriBaslik;
        private System.Windows.Forms.Panel pnlUrunForm;
        private System.Windows.Forms.Button btnFormTemizle;
        private System.Windows.Forms.Button btnUrunSil;
        private System.Windows.Forms.Button btnUrunGuncelle;
        private System.Windows.Forms.Button btnUrunEkle;
        private System.Windows.Forms.TextBox txtUrunStok;
        private System.Windows.Forms.Label lblUrunStok;
        private System.Windows.Forms.TextBox txtUrunFiyat;
        private System.Windows.Forms.Label lblUrunFiyat;
        private System.Windows.Forms.ComboBox cmbUrunKategori;
        private System.Windows.Forms.Label lblUrunKategori;
        private System.Windows.Forms.TextBox txtUrunAd;
        private System.Windows.Forms.Label lblUrunAd;
        private System.Windows.Forms.Label lblUrunIslemBaslik;
        private System.Windows.Forms.Panel pnlUrunTablo;
        private System.Windows.Forms.Label lblFiltreDurum;
        private System.Windows.Forms.DataGridView dgvUrunler;
        private System.Windows.Forms.Label lblUrunListeBaslik;
    }
}
