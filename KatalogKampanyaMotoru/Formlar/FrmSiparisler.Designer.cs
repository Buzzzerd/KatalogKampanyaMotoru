namespace KatalogKampanyaMotoru.Formlar
{
    partial class FrmSiparisler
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSiparisler));
            this.pnlUst = new System.Windows.Forms.Panel();
            this.btnAnaMenu = new System.Windows.Forms.Button();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlTablo = new System.Windows.Forms.Panel();
            this.btnSeciliSiparisSil = new System.Windows.Forms.Button();
            this.btnTumSiparisleriSil = new System.Windows.Forms.Button();
            this.btnYenile = new System.Windows.Forms.Button();
            this.lblToplamBilgi = new System.Windows.Forms.Label();
            this.dgvSiparisler = new System.Windows.Forms.DataGridView();
            this.lblListeBaslik = new System.Windows.Forms.Label();
            this.pnlDetay = new System.Windows.Forms.Panel();
            this.txtSiparisDetay = new System.Windows.Forms.TextBox();
            this.lblDetayBaslik = new System.Windows.Forms.Label();
            this.pnlUst.SuspendLayout();
            this.pnlTablo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparisler)).BeginInit();
            this.pnlDetay.SuspendLayout();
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
            this.pnlUst.Size = new System.Drawing.Size(1387, 84);
            this.pnlUst.TabIndex = 0;
            // 
            // btnAnaMenu
            // 
            this.btnAnaMenu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAnaMenu.Location = new System.Drawing.Point(1141, 18);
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
            this.lblBaslik.Size = new System.Drawing.Size(192, 35);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Sipariş Geçmişi";
            // 
            // pnlTablo
            // 
            this.pnlTablo.BackColor = System.Drawing.Color.White;
            this.pnlTablo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTablo.Controls.Add(this.btnSeciliSiparisSil);
            this.pnlTablo.Controls.Add(this.btnTumSiparisleriSil);
            this.pnlTablo.Controls.Add(this.btnYenile);
            this.pnlTablo.Controls.Add(this.lblToplamBilgi);
            this.pnlTablo.Controls.Add(this.dgvSiparisler);
            this.pnlTablo.Controls.Add(this.lblListeBaslik);
            this.pnlTablo.Location = new System.Drawing.Point(32, 108);
            this.pnlTablo.Margin = new System.Windows.Forms.Padding(4);
            this.pnlTablo.Name = "pnlTablo";
            this.pnlTablo.Size = new System.Drawing.Size(1322, 381);
            this.pnlTablo.TabIndex = 1;
            // 
            // btnSeciliSiparisSil
            // 
            this.btnSeciliSiparisSil.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSeciliSiparisSil.Location = new System.Drawing.Point(781, 12);
            this.btnSeciliSiparisSil.Margin = new System.Windows.Forms.Padding(4);
            this.btnSeciliSiparisSil.Name = "btnSeciliSiparisSil";
            this.btnSeciliSiparisSil.Size = new System.Drawing.Size(174, 37);
            this.btnSeciliSiparisSil.TabIndex = 2;
            this.btnSeciliSiparisSil.Text = "Seçili Siparişi Sil";
            this.btnSeciliSiparisSil.UseVisualStyleBackColor = true;
            this.btnSeciliSiparisSil.Click += new System.EventHandler(this.BtnSeciliSiparisSil_Click);
            // 
            // btnTumSiparisleriSil
            // 
            this.btnTumSiparisleriSil.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTumSiparisleriSil.Location = new System.Drawing.Point(965, 12);
            this.btnTumSiparisleriSil.Margin = new System.Windows.Forms.Padding(4);
            this.btnTumSiparisleriSil.Name = "btnTumSiparisleriSil";
            this.btnTumSiparisleriSil.Size = new System.Drawing.Size(174, 37);
            this.btnTumSiparisleriSil.TabIndex = 3;
            this.btnTumSiparisleriSil.Text = "Tüm Listeyi Sil";
            this.btnTumSiparisleriSil.UseVisualStyleBackColor = true;
            this.btnTumSiparisleriSil.Click += new System.EventHandler(this.BtnTumSiparisleriSil_Click);
            // 
            // btnYenile
            // 
            this.btnYenile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnYenile.Location = new System.Drawing.Point(1149, 12);
            this.btnYenile.Margin = new System.Windows.Forms.Padding(4);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(149, 37);
            this.btnYenile.TabIndex = 2;
            this.btnYenile.Text = "Listeyi Yenile";
            this.btnYenile.UseVisualStyleBackColor = true;
            this.btnYenile.Click += new System.EventHandler(this.BtnYenile_Click);
            // 
            // lblToplamBilgi
            // 
            this.lblToplamBilgi.AutoSize = true;
            this.lblToplamBilgi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblToplamBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblToplamBilgi.Location = new System.Drawing.Point(285, 20);
            this.lblToplamBilgi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblToplamBilgi.Name = "lblToplamBilgi";
            this.lblToplamBilgi.Size = new System.Drawing.Size(243, 21);
            this.lblToplamBilgi.TabIndex = 1;
            this.lblToplamBilgi.Text = "Toplam Sipariş: 0 | Ciro: 0,00 TL";
            // 
            // dgvSiparisler
            // 
            this.dgvSiparisler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSiparisler.Location = new System.Drawing.Point(21, 59);
            this.dgvSiparisler.Margin = new System.Windows.Forms.Padding(4);
            this.dgvSiparisler.Name = "dgvSiparisler";
            this.dgvSiparisler.RowHeadersWidth = 51;
            this.dgvSiparisler.Size = new System.Drawing.Size(1277, 303);
            this.dgvSiparisler.TabIndex = 3;
            this.dgvSiparisler.SelectionChanged += new System.EventHandler(this.DgvSiparisler_SelectionChanged);
            // 
            // lblListeBaslik
            // 
            this.lblListeBaslik.AutoSize = true;
            this.lblListeBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblListeBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblListeBaslik.Location = new System.Drawing.Point(21, 17);
            this.lblListeBaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblListeBaslik.Name = "lblListeBaslik";
            this.lblListeBaslik.Size = new System.Drawing.Size(153, 25);
            this.lblListeBaslik.TabIndex = 0;
            this.lblListeBaslik.Text = "Kayıtlı Siparişler";
            // 
            // pnlDetay
            // 
            this.pnlDetay.BackColor = System.Drawing.Color.White;
            this.pnlDetay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDetay.Controls.Add(this.txtSiparisDetay);
            this.pnlDetay.Controls.Add(this.lblDetayBaslik);
            this.pnlDetay.Location = new System.Drawing.Point(32, 510);
            this.pnlDetay.Margin = new System.Windows.Forms.Padding(4);
            this.pnlDetay.Name = "pnlDetay";
            this.pnlDetay.Size = new System.Drawing.Size(1322, 270);
            this.pnlDetay.TabIndex = 2;
            // 
            // txtSiparisDetay
            // 
            this.txtSiparisDetay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtSiparisDetay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSiparisDetay.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtSiparisDetay.Location = new System.Drawing.Point(21, 52);
            this.txtSiparisDetay.Margin = new System.Windows.Forms.Padding(4);
            this.txtSiparisDetay.Multiline = true;
            this.txtSiparisDetay.Name = "txtSiparisDetay";
            this.txtSiparisDetay.ReadOnly = true;
            this.txtSiparisDetay.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSiparisDetay.Size = new System.Drawing.Size(1277, 196);
            this.txtSiparisDetay.TabIndex = 1;
            // 
            // lblDetayBaslik
            // 
            this.lblDetayBaslik.AutoSize = true;
            this.lblDetayBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDetayBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblDetayBaslik.Location = new System.Drawing.Point(21, 15);
            this.lblDetayBaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDetayBaslik.Name = "lblDetayBaslik";
            this.lblDetayBaslik.Size = new System.Drawing.Size(132, 25);
            this.lblDetayBaslik.TabIndex = 0;
            this.lblDetayBaslik.Text = "Sipariş Detayı";
            // 
            // FrmSiparisler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1387, 807);
            this.Controls.Add(this.pnlDetay);
            this.Controls.Add(this.pnlTablo);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "FrmSiparisler";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sipariş Geçmişi";
            this.Load += new System.EventHandler(this.FrmSiparisler_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlTablo.ResumeLayout(false);
            this.pnlTablo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparisler)).EndInit();
            this.pnlDetay.ResumeLayout(false);
            this.pnlDetay.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Button btnAnaMenu;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlTablo;
        private System.Windows.Forms.DataGridView dgvSiparisler;
        private System.Windows.Forms.Label lblListeBaslik;
        private System.Windows.Forms.Panel pnlDetay;
        private System.Windows.Forms.TextBox txtSiparisDetay;
        private System.Windows.Forms.Label lblDetayBaslik;
        private System.Windows.Forms.Button btnSeciliSiparisSil;
        private System.Windows.Forms.Button btnTumSiparisleriSil;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Label lblToplamBilgi;
    }
}
