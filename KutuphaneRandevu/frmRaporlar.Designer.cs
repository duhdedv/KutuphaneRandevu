namespace KutuphaneRandevu
{
    partial class frmRaporlar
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

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnPdfAktar = new System.Windows.Forms.Button();
            this.btnYenile = new System.Windows.Forms.Button();
            this.lblToplamKitap = new System.Windows.Forms.Label();
            this.lblAktifUye = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPopuler = new System.Windows.Forms.TabPage();
            this.dgvEnCokAlinanlar = new System.Windows.Forms.DataGridView();
            this.tabBugun = new System.Windows.Forms.TabPage();
            this.dgvBugunIade = new System.Windows.Forms.DataGridView();
            this.tabGeciken = new System.Windows.Forms.TabPage();
            this.dgvGecikenler = new System.Windows.Forms.DataGridView();
            this.tabTarih = new System.Windows.Forms.TabPage();
            this.dgvTarihArasi = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnTarihAra = new System.Windows.Forms.Button();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.lblBitis = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPopuler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnCokAlinanlar)).BeginInit();
            this.tabBugun.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBugunIade)).BeginInit();
            this.tabGeciken.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGecikenler)).BeginInit();
            this.tabTarih.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTarihArasi)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.btnPdfAktar);
            this.pnlTop.Controls.Add(this.btnYenile);
            this.pnlTop.Controls.Add(this.lblToplamKitap);
            this.pnlTop.Controls.Add(this.lblAktifUye);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(800, 60);
            this.pnlTop.TabIndex = 0;
            // 
            // btnYenile
            // 
            this.btnYenile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnYenile.FlatAppearance.BorderSize = 0;
            this.btnYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYenile.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYenile.ForeColor = System.Drawing.Color.White;
            this.btnYenile.Location = new System.Drawing.Point(670, 15);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(100, 30);
            this.btnYenile.TabIndex = 2;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = false;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // btnPdfAktar
            // 
            this.btnPdfAktar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnPdfAktar.FlatAppearance.BorderSize = 0;
            this.btnPdfAktar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPdfAktar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnPdfAktar.ForeColor = System.Drawing.Color.White;
            this.btnPdfAktar.Location = new System.Drawing.Point(540, 15);
            this.btnPdfAktar.Name = "btnPdfAktar";
            this.btnPdfAktar.Size = new System.Drawing.Size(120, 30);
            this.btnPdfAktar.TabIndex = 3;
            this.btnPdfAktar.Text = "PDF Kaydet";
            this.btnPdfAktar.UseVisualStyleBackColor = false;
            this.btnPdfAktar.Click += new System.EventHandler(this.btnPdfAktar_Click);
            // 
            // lblToplamKitap
            // 
            this.lblToplamKitap.AutoSize = true;
            this.lblToplamKitap.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamKitap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblToplamKitap.Location = new System.Drawing.Point(300, 20);
            this.lblToplamKitap.Name = "lblToplamKitap";
            this.lblToplamKitap.Size = new System.Drawing.Size(176, 21);
            this.lblToplamKitap.TabIndex = 1;
            this.lblToplamKitap.Text = "Toplam Kitap Adedi: 0";
            // 
            // lblAktifUye
            // 
            this.lblAktifUye.AutoSize = true;
            this.lblAktifUye.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAktifUye.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblAktifUye.Location = new System.Drawing.Point(20, 20);
            this.lblAktifUye.Name = "lblAktifUye";
            this.lblAktifUye.Size = new System.Drawing.Size(147, 21);
            this.lblAktifUye.TabIndex = 0;
            this.lblAktifUye.Text = "Aktif Üye Sayısı: 0";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPopuler);
            this.tabControl1.Controls.Add(this.tabBugun);
            this.tabControl1.Controls.Add(this.tabGeciken);
            this.tabControl1.Controls.Add(this.tabTarih);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabControl1.Location = new System.Drawing.Point(0, 60);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 450);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPopuler
            // 
            this.tabPopuler.Controls.Add(this.dgvEnCokAlinanlar);
            this.tabPopuler.Location = new System.Drawing.Point(4, 29);
            this.tabPopuler.Name = "tabPopuler";
            this.tabPopuler.Padding = new System.Windows.Forms.Padding(3);
            this.tabPopuler.Size = new System.Drawing.Size(792, 417);
            this.tabPopuler.TabIndex = 0;
            this.tabPopuler.Text = "Popüler 10 Kitap";
            this.tabPopuler.UseVisualStyleBackColor = true;
            // 
            // dgvEnCokAlinanlar
            // 
            this.dgvEnCokAlinanlar.AllowUserToAddRows = false;
            this.dgvEnCokAlinanlar.AllowUserToDeleteRows = false;
            this.dgvEnCokAlinanlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEnCokAlinanlar.BackgroundColor = System.Drawing.Color.White;
            this.dgvEnCokAlinanlar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvEnCokAlinanlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEnCokAlinanlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEnCokAlinanlar.Location = new System.Drawing.Point(3, 3);
            this.dgvEnCokAlinanlar.Name = "dgvEnCokAlinanlar";
            this.dgvEnCokAlinanlar.ReadOnly = true;
            this.dgvEnCokAlinanlar.Size = new System.Drawing.Size(786, 411);
            this.dgvEnCokAlinanlar.TabIndex = 0;
            // 
            // tabBugun
            // 
            this.tabBugun.Controls.Add(this.dgvBugunIade);
            this.tabBugun.Location = new System.Drawing.Point(4, 29);
            this.tabBugun.Name = "tabBugun";
            this.tabBugun.Padding = new System.Windows.Forms.Padding(3);
            this.tabBugun.Size = new System.Drawing.Size(792, 417);
            this.tabBugun.TabIndex = 1;
            this.tabBugun.Text = "Bugün İade Bekleyenler";
            this.tabBugun.UseVisualStyleBackColor = true;
            // 
            // dgvBugunIade
            // 
            this.dgvBugunIade.AllowUserToAddRows = false;
            this.dgvBugunIade.AllowUserToDeleteRows = false;
            this.dgvBugunIade.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBugunIade.BackgroundColor = System.Drawing.Color.White;
            this.dgvBugunIade.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBugunIade.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBugunIade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBugunIade.Location = new System.Drawing.Point(3, 3);
            this.dgvBugunIade.Name = "dgvBugunIade";
            this.dgvBugunIade.ReadOnly = true;
            this.dgvBugunIade.Size = new System.Drawing.Size(786, 411);
            this.dgvBugunIade.TabIndex = 1;
            // 
            // tabGeciken
            // 
            this.tabGeciken.Controls.Add(this.dgvGecikenler);
            this.tabGeciken.Location = new System.Drawing.Point(4, 29);
            this.tabGeciken.Name = "tabGeciken";
            this.tabGeciken.Size = new System.Drawing.Size(792, 417);
            this.tabGeciken.TabIndex = 2;
            this.tabGeciken.Text = "Geciken İadeler";
            this.tabGeciken.UseVisualStyleBackColor = true;
            // 
            // dgvGecikenler
            // 
            this.dgvGecikenler.AllowUserToAddRows = false;
            this.dgvGecikenler.AllowUserToDeleteRows = false;
            this.dgvGecikenler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGecikenler.BackgroundColor = System.Drawing.Color.White;
            this.dgvGecikenler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvGecikenler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGecikenler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGecikenler.Location = new System.Drawing.Point(0, 0);
            this.dgvGecikenler.Name = "dgvGecikenler";
            this.dgvGecikenler.ReadOnly = true;
            this.dgvGecikenler.Size = new System.Drawing.Size(792, 417);
            this.dgvGecikenler.TabIndex = 2;
            // 
            // tabTarih
            // 
            this.tabTarih.Controls.Add(this.dgvTarihArasi);
            this.tabTarih.Controls.Add(this.panel1);
            this.tabTarih.Location = new System.Drawing.Point(4, 29);
            this.tabTarih.Name = "tabTarih";
            this.tabTarih.Size = new System.Drawing.Size(792, 417);
            this.tabTarih.TabIndex = 3;
            this.tabTarih.Text = "Tarihe Göre İşlemler";
            this.tabTarih.UseVisualStyleBackColor = true;
            // 
            // dgvTarihArasi
            // 
            this.dgvTarihArasi.AllowUserToAddRows = false;
            this.dgvTarihArasi.AllowUserToDeleteRows = false;
            this.dgvTarihArasi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTarihArasi.BackgroundColor = System.Drawing.Color.White;
            this.dgvTarihArasi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTarihArasi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTarihArasi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTarihArasi.Location = new System.Drawing.Point(0, 60);
            this.dgvTarihArasi.Name = "dgvTarihArasi";
            this.dgvTarihArasi.ReadOnly = true;
            this.dgvTarihArasi.Size = new System.Drawing.Size(792, 357);
            this.dgvTarihArasi.TabIndex = 3;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnTarihAra);
            this.panel1.Controls.Add(this.dtpBitis);
            this.panel1.Controls.Add(this.lblBitis);
            this.panel1.Controls.Add(this.dtpBaslangic);
            this.panel1.Controls.Add(this.lblBaslangic);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(792, 60);
            this.panel1.TabIndex = 0;
            // 
            // btnTarihAra
            // 
            this.btnTarihAra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnTarihAra.FlatAppearance.BorderSize = 0;
            this.btnTarihAra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTarihAra.ForeColor = System.Drawing.Color.White;
            this.btnTarihAra.Location = new System.Drawing.Point(420, 16);
            this.btnTarihAra.Name = "btnTarihAra";
            this.btnTarihAra.Size = new System.Drawing.Size(80, 30);
            this.btnTarihAra.TabIndex = 4;
            this.btnTarihAra.Text = "Getir";
            this.btnTarihAra.UseVisualStyleBackColor = false;
            this.btnTarihAra.Click += new System.EventHandler(this.btnTarihAra_Click);
            // 
            // dtpBitis
            // 
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.Location = new System.Drawing.Point(280, 18);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(120, 27);
            this.dtpBitis.TabIndex = 3;
            // 
            // lblBitis
            // 
            this.lblBitis.AutoSize = true;
            this.lblBitis.Location = new System.Drawing.Point(230, 22);
            this.lblBitis.Name = "lblBitis";
            this.lblBitis.Size = new System.Drawing.Size(37, 20);
            this.lblBitis.TabIndex = 2;
            this.lblBitis.Text = "Bitiş";
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(90, 18);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(120, 27);
            this.dtpBaslangic.TabIndex = 1;
            // 
            // lblBaslangic
            // 
            this.lblBaslangic.AutoSize = true;
            this.lblBaslangic.Location = new System.Drawing.Point(10, 22);
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslangic.Size = new System.Drawing.Size(72, 20);
            this.lblBaslangic.TabIndex = 0;
            this.lblBaslangic.Text = "Başlangıç";
            // 
            // frmRaporlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 510);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmRaporlar";
            this.Text = "Raporlar";
            this.Load += new System.EventHandler(this.frmRaporlar_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPopuler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnCokAlinanlar)).EndInit();
            this.tabBugun.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBugunIade)).EndInit();
            this.tabGeciken.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGecikenler)).EndInit();
            this.tabTarih.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTarihArasi)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Button btnPdfAktar;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Label lblToplamKitap;
        private System.Windows.Forms.Label lblAktifUye;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPopuler;
        private System.Windows.Forms.TabPage tabBugun;
        private System.Windows.Forms.TabPage tabGeciken;
        private System.Windows.Forms.TabPage tabTarih;
        private System.Windows.Forms.DataGridView dgvEnCokAlinanlar;
        private System.Windows.Forms.DataGridView dgvBugunIade;
        private System.Windows.Forms.DataGridView dgvGecikenler;
        private System.Windows.Forms.DataGridView dgvTarihArasi;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnTarihAra;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Label lblBitis;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.Label lblBaslangic;
    }
}
