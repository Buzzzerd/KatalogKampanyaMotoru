namespace KatalogKampanyaMotoru.Formlar
{
    partial class FrmKampanya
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmKampanya));
            this.pnlUst = new System.Windows.Forms.Panel();
            this.btnAnaMenu = new System.Windows.Forms.Button();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnKampanyaGuncelle = new System.Windows.Forms.Button();
            this.btnKampanyaEkle = new System.Windows.Forms.Button();
            this.chkAktifMi = new System.Windows.Forms.CheckBox();
            this.txtDeger2 = new System.Windows.Forms.TextBox();
            this.lblDeger2 = new System.Windows.Forms.Label();
            this.txtDeger1 = new System.Windows.Forms.TextBox();
            this.lblDeger1 = new System.Windows.Forms.Label();
            this.txtKuponKodu = new System.Windows.Forms.TextBox();
            this.lblKuponKodu = new System.Windows.Forms.Label();
            this.txtKampanyaAd = new System.Windows.Forms.TextBox();
            this.lblKampanyaAd = new System.Windows.Forms.Label();
            this.cmbKampanyaTuru = new System.Windows.Forms.ComboBox();
            this.lblKampanyaTuru = new System.Windows.Forms.Label();
            this.lblFormBaslik = new System.Windows.Forms.Label();
            this.pnlListe = new System.Windows.Forms.Panel();
            this.btnKampanyaSil = new System.Windows.Forms.Button();
            this.btnDurumDegistir = new System.Windows.Forms.Button();
            this.dgvKampanyalar = new System.Windows.Forms.DataGridView();
            this.lblListeBaslik = new System.Windows.Forms.Label();
            this.pnlUst.SuspendLayout();
            this.pnlForm.SuspendLayout();
            this.pnlListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKampanyalar)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlUst.Controls.Add(this.btnAnaMenu);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1440, 84);
            this.pnlUst.TabIndex = 0;
            // 
            // btnAnaMenu
            // 
            this.btnAnaMenu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAnaMenu.Location = new System.Drawing.Point(1195, 18);
            this.btnAnaMenu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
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
            this.lblBaslik.Size = new System.Drawing.Size(367, 35);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Kampanya ve Kupon Yönetimi";
            // 
            // pnlForm
            // 
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlForm.Controls.Add(this.btnTemizle);
            this.pnlForm.Controls.Add(this.btnKampanyaGuncelle);
            this.pnlForm.Controls.Add(this.btnKampanyaEkle);
            this.pnlForm.Controls.Add(this.chkAktifMi);
            this.pnlForm.Controls.Add(this.txtDeger2);
            this.pnlForm.Controls.Add(this.lblDeger2);
            this.pnlForm.Controls.Add(this.txtDeger1);
            this.pnlForm.Controls.Add(this.lblDeger1);
            this.pnlForm.Controls.Add(this.txtKuponKodu);
            this.pnlForm.Controls.Add(this.lblKuponKodu);
            this.pnlForm.Controls.Add(this.txtKampanyaAd);
            this.pnlForm.Controls.Add(this.lblKampanyaAd);
            this.pnlForm.Controls.Add(this.cmbKampanyaTuru);
            this.pnlForm.Controls.Add(this.lblKampanyaTuru);
            this.pnlForm.Controls.Add(this.lblFormBaslik);
            this.pnlForm.Location = new System.Drawing.Point(32, 108);
            this.pnlForm.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(1375, 260);
            this.pnlForm.TabIndex = 1;
            // 
            // btnTemizle
            // 
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.Location = new System.Drawing.Point(1139, 170);
            this.btnTemizle.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(211, 54);
            this.btnTemizle.TabIndex = 14;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.BtnTemizle_Click);
            // 
            // btnKampanyaGuncelle
            // 
            this.btnKampanyaGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKampanyaGuncelle.Location = new System.Drawing.Point(843, 170);
            this.btnKampanyaGuncelle.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnKampanyaGuncelle.Name = "btnKampanyaGuncelle";
            this.btnKampanyaGuncelle.Size = new System.Drawing.Size(277, 54);
            this.btnKampanyaGuncelle.TabIndex = 13;
            this.btnKampanyaGuncelle.Text = "Kampanyayı Güncelle";
            this.btnKampanyaGuncelle.UseVisualStyleBackColor = true;
            this.btnKampanyaGuncelle.Click += new System.EventHandler(this.BtnKampanyaGuncelle_Click);
            // 
            // btnKampanyaEkle
            // 
            this.btnKampanyaEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKampanyaEkle.Location = new System.Drawing.Point(592, 170);
            this.btnKampanyaEkle.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnKampanyaEkle.Name = "btnKampanyaEkle";
            this.btnKampanyaEkle.Size = new System.Drawing.Size(232, 54);
            this.btnKampanyaEkle.TabIndex = 12;
            this.btnKampanyaEkle.Text = "Kampanya Ekle";
            this.btnKampanyaEkle.UseVisualStyleBackColor = true;
            this.btnKampanyaEkle.Click += new System.EventHandler(this.BtnKampanyaEkle_Click);
            // 
            // chkAktifMi
            // 
            this.chkAktifMi.AutoSize = true;
            this.chkAktifMi.Checked = true;
            this.chkAktifMi.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAktifMi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.chkAktifMi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.chkAktifMi.Location = new System.Drawing.Point(24, 158);
            this.chkAktifMi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkAktifMi.Name = "chkAktifMi";
            this.chkAktifMi.Size = new System.Drawing.Size(162, 27);
            this.chkAktifMi.TabIndex = 11;
            this.chkAktifMi.Text = "Aktif Kampanya";
            this.chkAktifMi.UseVisualStyleBackColor = true;
            // 
            // txtDeger2
            // 
            this.txtDeger2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDeger2.Location = new System.Drawing.Point(1187, 86);
            this.txtDeger2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDeger2.Name = "txtDeger2";
            this.txtDeger2.Size = new System.Drawing.Size(161, 30);
            this.txtDeger2.TabIndex = 10;
            // 
            // lblDeger2
            // 
            this.lblDeger2.AutoSize = true;
            this.lblDeger2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDeger2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDeger2.Location = new System.Drawing.Point(1187, 62);
            this.lblDeger2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDeger2.Name = "lblDeger2";
            this.lblDeger2.Size = new System.Drawing.Size(78, 21);
            this.lblDeger2.TabIndex = 9;
            this.lblDeger2.Text = "Ek Koşul:";
            // 
            // txtDeger1
            // 
            this.txtDeger1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDeger1.Location = new System.Drawing.Point(997, 86);
            this.txtDeger1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDeger1.Name = "txtDeger1";
            this.txtDeger1.Size = new System.Drawing.Size(164, 30);
            this.txtDeger1.TabIndex = 8;
            // 
            // lblDeger1
            // 
            this.lblDeger1.AutoSize = true;
            this.lblDeger1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDeger1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDeger1.Location = new System.Drawing.Point(997, 62);
            this.lblDeger1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDeger1.Name = "lblDeger1";
            this.lblDeger1.Size = new System.Drawing.Size(146, 21);
            this.lblDeger1.TabIndex = 7;
            this.lblDeger1.Text = "İndirim Oranı (%):";
            // 
            // txtKuponKodu
            // 
            this.txtKuponKodu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtKuponKodu.Location = new System.Drawing.Point(744, 86);
            this.txtKuponKodu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtKuponKodu.Name = "txtKuponKodu";
            this.txtKuponKodu.Size = new System.Drawing.Size(225, 30);
            this.txtKuponKodu.TabIndex = 6;
            // 
            // lblKuponKodu
            // 
            this.lblKuponKodu.AutoSize = true;
            this.lblKuponKodu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKuponKodu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblKuponKodu.Location = new System.Drawing.Point(744, 62);
            this.lblKuponKodu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKuponKodu.Name = "lblKuponKodu";
            this.lblKuponKodu.Size = new System.Drawing.Size(108, 21);
            this.lblKuponKodu.TabIndex = 5;
            this.lblKuponKodu.Text = "Kupon Kodu:";
            // 
            // txtKampanyaAd
            // 
            this.txtKampanyaAd.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtKampanyaAd.Location = new System.Drawing.Point(371, 86);
            this.txtKampanyaAd.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtKampanyaAd.Name = "txtKampanyaAd";
            this.txtKampanyaAd.Size = new System.Drawing.Size(345, 30);
            this.txtKampanyaAd.TabIndex = 4;
            // 
            // lblKampanyaAd
            // 
            this.lblKampanyaAd.AutoSize = true;
            this.lblKampanyaAd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKampanyaAd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblKampanyaAd.Location = new System.Drawing.Point(371, 62);
            this.lblKampanyaAd.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKampanyaAd.Name = "lblKampanyaAd";
            this.lblKampanyaAd.Size = new System.Drawing.Size(125, 21);
            this.lblKampanyaAd.TabIndex = 3;
            this.lblKampanyaAd.Text = "Kampanya Adı:";
            // 
            // cmbKampanyaTuru
            // 
            this.cmbKampanyaTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKampanyaTuru.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbKampanyaTuru.FormattingEnabled = true;
            this.cmbKampanyaTuru.Location = new System.Drawing.Point(24, 86);
            this.cmbKampanyaTuru.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbKampanyaTuru.Name = "cmbKampanyaTuru";
            this.cmbKampanyaTuru.Size = new System.Drawing.Size(319, 31);
            this.cmbKampanyaTuru.TabIndex = 2;
            this.cmbKampanyaTuru.SelectedIndexChanged += new System.EventHandler(this.CmbKampanyaTuru_SelectedIndexChanged);
            // 
            // lblKampanyaTuru
            // 
            this.lblKampanyaTuru.AutoSize = true;
            this.lblKampanyaTuru.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKampanyaTuru.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblKampanyaTuru.Location = new System.Drawing.Point(24, 62);
            this.lblKampanyaTuru.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKampanyaTuru.Name = "lblKampanyaTuru";
            this.lblKampanyaTuru.Size = new System.Drawing.Size(133, 21);
            this.lblKampanyaTuru.TabIndex = 1;
            this.lblKampanyaTuru.Text = "Kampanya Türü:";
            // 
            // lblFormBaslik
            // 
            this.lblFormBaslik.AutoSize = true;
            this.lblFormBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFormBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblFormBaslik.Location = new System.Drawing.Point(24, 17);
            this.lblFormBaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFormBaslik.Name = "lblFormBaslik";
            this.lblFormBaslik.Size = new System.Drawing.Size(267, 25);
            this.lblFormBaslik.TabIndex = 0;
            this.lblFormBaslik.Text = "Kampanya ve Kupon Bilgileri";
            // 
            // pnlListe
            // 
            this.pnlListe.BackColor = System.Drawing.Color.White;
            this.pnlListe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlListe.Controls.Add(this.btnKampanyaSil);
            this.pnlListe.Controls.Add(this.btnDurumDegistir);
            this.pnlListe.Controls.Add(this.dgvKampanyalar);
            this.pnlListe.Controls.Add(this.lblListeBaslik);
            this.pnlListe.Location = new System.Drawing.Point(32, 389);
            this.pnlListe.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlListe.Name = "pnlListe";
            this.pnlListe.Size = new System.Drawing.Size(1375, 423);
            this.pnlListe.TabIndex = 2;
            // 
            // btnKampanyaSil
            // 
            this.btnKampanyaSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKampanyaSil.Location = new System.Drawing.Point(1141, 12);
            this.btnKampanyaSil.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnKampanyaSil.Name = "btnKampanyaSil";
            this.btnKampanyaSil.Size = new System.Drawing.Size(208, 42);
            this.btnKampanyaSil.TabIndex = 2;
            this.btnKampanyaSil.Text = "Kampanyayı Sil";
            this.btnKampanyaSil.UseVisualStyleBackColor = true;
            this.btnKampanyaSil.Click += new System.EventHandler(this.BtnKampanyaSil_Click);
            // 
            // btnDurumDegistir
            // 
            this.btnDurumDegistir.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDurumDegistir.Location = new System.Drawing.Point(835, 12);
            this.btnDurumDegistir.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDurumDegistir.Name = "btnDurumDegistir";
            this.btnDurumDegistir.Size = new System.Drawing.Size(285, 42);
            this.btnDurumDegistir.TabIndex = 1;
            this.btnDurumDegistir.Text = "Durum Değiştir";
            this.btnDurumDegistir.UseVisualStyleBackColor = true;
            this.btnDurumDegistir.Click += new System.EventHandler(this.BtnDurumDegistir_Click);
            // 
            // dgvKampanyalar
            // 
            this.dgvKampanyalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKampanyalar.Location = new System.Drawing.Point(24, 66);
            this.dgvKampanyalar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvKampanyalar.Name = "dgvKampanyalar";
            this.dgvKampanyalar.RowHeadersWidth = 51;
            this.dgvKampanyalar.Size = new System.Drawing.Size(1325, 335);
            this.dgvKampanyalar.TabIndex = 3;
            this.dgvKampanyalar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvKampanyalar_CellClick);
            // 
            // lblListeBaslik
            // 
            this.lblListeBaslik.AutoSize = true;
            this.lblListeBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblListeBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblListeBaslik.Location = new System.Drawing.Point(24, 20);
            this.lblListeBaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblListeBaslik.Name = "lblListeBaslik";
            this.lblListeBaslik.Size = new System.Drawing.Size(355, 25);
            this.lblListeBaslik.TabIndex = 0;
            this.lblListeBaslik.Text = "Tanımlı Kampanyalar ve Kupon Kodları";
            // 
            // FrmKampanya
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1440, 839);
            this.Controls.Add(this.pnlListe);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "FrmKampanya";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kampanya ve Kupon Yönetimi";
            this.Load += new System.EventHandler(this.FrmKampanya_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.pnlListe.ResumeLayout(false);
            this.pnlListe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKampanyalar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Button btnAnaMenu;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnKampanyaGuncelle;
        private System.Windows.Forms.Button btnKampanyaEkle;
        private System.Windows.Forms.CheckBox chkAktifMi;
        private System.Windows.Forms.TextBox txtDeger2;
        private System.Windows.Forms.Label lblDeger2;
        private System.Windows.Forms.TextBox txtDeger1;
        private System.Windows.Forms.Label lblDeger1;
        private System.Windows.Forms.TextBox txtKuponKodu;
        private System.Windows.Forms.Label lblKuponKodu;
        private System.Windows.Forms.TextBox txtKampanyaAd;
        private System.Windows.Forms.Label lblKampanyaAd;
        private System.Windows.Forms.ComboBox cmbKampanyaTuru;
        private System.Windows.Forms.Label lblKampanyaTuru;
        private System.Windows.Forms.Label lblFormBaslik;
        private System.Windows.Forms.Panel pnlListe;
        private System.Windows.Forms.Button btnKampanyaSil;
        private System.Windows.Forms.Button btnDurumDegistir;
        private System.Windows.Forms.DataGridView dgvKampanyalar;
        private System.Windows.Forms.Label lblListeBaslik;
    }
}
