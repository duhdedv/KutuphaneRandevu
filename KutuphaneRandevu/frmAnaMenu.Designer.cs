namespace KutuphaneRandevu
{
    partial class frmAnaMenu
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnRaporlar = new System.Windows.Forms.Button();
            this.btnOduncIade = new System.Windows.Forms.Button();
            this.btnUyeler = new System.Windows.Forms.Button();
            this.btnKitaplar = new System.Windows.Forms.Button();
            this.btnAnaSayfa = new System.Windows.Forms.Button();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlUyari = new System.Windows.Forms.Panel();
            this.lblUyari = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblToplamKitapBaslik = new System.Windows.Forms.Label();
            this.lblToplamKitap = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblAktifUyeBaslik = new System.Windows.Forms.Label();
            this.lblAktifUye = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblIadeBekleyenBaslik = new System.Windows.Forms.Label();
            this.lblIadeBekleyen = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlUyari.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.pnlSidebar.Controls.Add(this.btnCikis);
            this.pnlSidebar.Controls.Add(this.btnRaporlar);
            this.pnlSidebar.Controls.Add(this.btnOduncIade);
            this.pnlSidebar.Controls.Add(this.btnUyeler);
            this.pnlSidebar.Controls.Add(this.btnKitaplar);
            this.pnlSidebar.Controls.Add(this.btnAnaSayfa);
            this.pnlSidebar.Controls.Add(this.lblLogo);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(200, 600);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnCikis
            // 
            this.btnCikis.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Location = new System.Drawing.Point(0, 550);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(200, 50);
            this.btnCikis.TabIndex = 6;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // btnRaporlar
            // 
            this.btnRaporlar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRaporlar.FlatAppearance.BorderSize = 0;
            this.btnRaporlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporlar.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRaporlar.ForeColor = System.Drawing.Color.White;
            this.btnRaporlar.Location = new System.Drawing.Point(0, 260);
            this.btnRaporlar.Name = "btnRaporlar";
            this.btnRaporlar.Size = new System.Drawing.Size(200, 50);
            this.btnRaporlar.TabIndex = 5;
            this.btnRaporlar.Text = "Raporlar";
            this.btnRaporlar.UseVisualStyleBackColor = true;
            this.btnRaporlar.Click += new System.EventHandler(this.btnRaporlar_Click);
            // 
            // btnOduncIade
            // 
            this.btnOduncIade.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnOduncIade.FlatAppearance.BorderSize = 0;
            this.btnOduncIade.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOduncIade.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOduncIade.ForeColor = System.Drawing.Color.White;
            this.btnOduncIade.Location = new System.Drawing.Point(0, 210);
            this.btnOduncIade.Name = "btnOduncIade";
            this.btnOduncIade.Size = new System.Drawing.Size(200, 50);
            this.btnOduncIade.TabIndex = 4;
            this.btnOduncIade.Text = "Ödünç / İade";
            this.btnOduncIade.UseVisualStyleBackColor = true;
            this.btnOduncIade.Click += new System.EventHandler(this.btnOduncIade_Click);
            // 
            // btnUyeler
            // 
            this.btnUyeler.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnUyeler.FlatAppearance.BorderSize = 0;
            this.btnUyeler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUyeler.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUyeler.ForeColor = System.Drawing.Color.White;
            this.btnUyeler.Location = new System.Drawing.Point(0, 160);
            this.btnUyeler.Name = "btnUyeler";
            this.btnUyeler.Size = new System.Drawing.Size(200, 50);
            this.btnUyeler.TabIndex = 3;
            this.btnUyeler.Text = "Üyeler";
            this.btnUyeler.UseVisualStyleBackColor = true;
            this.btnUyeler.Click += new System.EventHandler(this.btnUyeler_Click);
            // 
            // btnKitaplar
            // 
            this.btnKitaplar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnKitaplar.FlatAppearance.BorderSize = 0;
            this.btnKitaplar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKitaplar.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKitaplar.ForeColor = System.Drawing.Color.White;
            this.btnKitaplar.Location = new System.Drawing.Point(0, 110);
            this.btnKitaplar.Name = "btnKitaplar";
            this.btnKitaplar.Size = new System.Drawing.Size(200, 50);
            this.btnKitaplar.TabIndex = 2;
            this.btnKitaplar.Text = "Kitaplar";
            this.btnKitaplar.UseVisualStyleBackColor = true;
            this.btnKitaplar.Click += new System.EventHandler(this.btnKitaplar_Click);
            // 
            // btnAnaSayfa
            // 
            this.btnAnaSayfa.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAnaSayfa.FlatAppearance.BorderSize = 0;
            this.btnAnaSayfa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnaSayfa.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAnaSayfa.ForeColor = System.Drawing.Color.White;
            this.btnAnaSayfa.Location = new System.Drawing.Point(0, 60);
            this.btnAnaSayfa.Name = "btnAnaSayfa";
            this.btnAnaSayfa.Size = new System.Drawing.Size(200, 50);
            this.btnAnaSayfa.TabIndex = 1;
            this.btnAnaSayfa.Text = "Ana Sayfa";
            this.btnAnaSayfa.UseVisualStyleBackColor = true;
            this.btnAnaSayfa.Click += new System.EventHandler(this.btnAnaSayfa_Click);
            // 
            // lblLogo
            // 
            this.lblLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(0, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(200, 60);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "KÜTÜPHANECİM";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(200, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(800, 60);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblBaslik.Location = new System.Drawing.Point(20, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(262, 30);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Kütüphane Yönetim Sistemi";
            // 
            // pnlUyari
            // 
            this.pnlUyari.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.pnlUyari.Controls.Add(this.lblUyari);
            this.pnlUyari.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUyari.Location = new System.Drawing.Point(200, 60);
            this.pnlUyari.Name = "pnlUyari";
            this.pnlUyari.Size = new System.Drawing.Size(800, 30);
            this.pnlUyari.TabIndex = 2;
            this.pnlUyari.Visible = false;
            // 
            // lblUyari
            // 
            this.lblUyari.AutoSize = true;
            this.lblUyari.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUyari.ForeColor = System.Drawing.Color.White;
            this.lblUyari.Location = new System.Drawing.Point(22, 6);
            this.lblUyari.Name = "lblUyari";
            this.lblUyari.Size = new System.Drawing.Size(306, 17);
            this.lblUyari.TabIndex = 0;
            this.lblUyari.Text = "DİKKAT: Gecikmiş 0 adet iade işlemi bulunmaktadır!";
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.pnlContent.Controls.Add(this.panel3);
            this.pnlContent.Controls.Add(this.panel2);
            this.pnlContent.Controls.Add(this.panel1);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(200, 90);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(800, 510);
            this.pnlContent.TabIndex = 3;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.panel1.Controls.Add(this.lblToplamKitap);
            this.panel1.Controls.Add(this.lblToplamKitapBaslik);
            this.panel1.Location = new System.Drawing.Point(39, 43);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 100);
            this.panel1.TabIndex = 0;
            // 
            // lblToplamKitapBaslik
            // 
            this.lblToplamKitapBaslik.AutoSize = true;
            this.lblToplamKitapBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamKitapBaslik.ForeColor = System.Drawing.Color.White;
            this.lblToplamKitapBaslik.Location = new System.Drawing.Point(14, 15);
            this.lblToplamKitapBaslik.Name = "lblToplamKitapBaslik";
            this.lblToplamKitapBaslik.Size = new System.Drawing.Size(101, 21);
            this.lblToplamKitapBaslik.TabIndex = 0;
            this.lblToplamKitapBaslik.Text = "Toplam Kitap";
            // 
            // lblToplamKitap
            // 
            this.lblToplamKitap.AutoSize = true;
            this.lblToplamKitap.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamKitap.ForeColor = System.Drawing.Color.White;
            this.lblToplamKitap.Location = new System.Drawing.Point(10, 43);
            this.lblToplamKitap.Name = "lblToplamKitap";
            this.lblToplamKitap.Size = new System.Drawing.Size(38, 45);
            this.lblToplamKitap.TabIndex = 1;
            this.lblToplamKitap.Text = "0";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.panel2.Controls.Add(this.lblAktifUye);
            this.panel2.Controls.Add(this.lblAktifUyeBaslik);
            this.panel2.Location = new System.Drawing.Point(267, 43);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(200, 100);
            this.panel2.TabIndex = 1;
            // 
            // lblAktifUyeBaslik
            // 
            this.lblAktifUyeBaslik.AutoSize = true;
            this.lblAktifUyeBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAktifUyeBaslik.ForeColor = System.Drawing.Color.White;
            this.lblAktifUyeBaslik.Location = new System.Drawing.Point(14, 15);
            this.lblAktifUyeBaslik.Name = "lblAktifUyeBaslik";
            this.lblAktifUyeBaslik.Size = new System.Drawing.Size(72, 21);
            this.lblAktifUyeBaslik.TabIndex = 0;
            this.lblAktifUyeBaslik.Text = "Aktif Üye";
            // 
            // lblAktifUye
            // 
            this.lblAktifUye.AutoSize = true;
            this.lblAktifUye.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAktifUye.ForeColor = System.Drawing.Color.White;
            this.lblAktifUye.Location = new System.Drawing.Point(10, 43);
            this.lblAktifUye.Name = "lblAktifUye";
            this.lblAktifUye.Size = new System.Drawing.Size(38, 45);
            this.lblAktifUye.TabIndex = 1;
            this.lblAktifUye.Text = "0";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
            this.panel3.Controls.Add(this.lblIadeBekleyen);
            this.panel3.Controls.Add(this.lblIadeBekleyenBaslik);
            this.panel3.Location = new System.Drawing.Point(495, 43);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(200, 100);
            this.panel3.TabIndex = 2;
            // 
            // lblIadeBekleyenBaslik
            // 
            this.lblIadeBekleyenBaslik.AutoSize = true;
            this.lblIadeBekleyenBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblIadeBekleyenBaslik.ForeColor = System.Drawing.Color.White;
            this.lblIadeBekleyenBaslik.Location = new System.Drawing.Point(14, 15);
            this.lblIadeBekleyenBaslik.Name = "lblIadeBekleyenBaslik";
            this.lblIadeBekleyenBaslik.Size = new System.Drawing.Size(155, 21);
            this.lblIadeBekleyenBaslik.TabIndex = 0;
            this.lblIadeBekleyenBaslik.Text = "Bugün İade Bekleyen";
            // 
            // lblIadeBekleyen
            // 
            this.lblIadeBekleyen.AutoSize = true;
            this.lblIadeBekleyen.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblIadeBekleyen.ForeColor = System.Drawing.Color.White;
            this.lblIadeBekleyen.Location = new System.Drawing.Point(10, 43);
            this.lblIadeBekleyen.Name = "lblIadeBekleyen";
            this.lblIadeBekleyen.Size = new System.Drawing.Size(38, 45);
            this.lblIadeBekleyen.TabIndex = 1;
            this.lblIadeBekleyen.Text = "0";
            // 
            // frmAnaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlUyari);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "frmAnaMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kütüphanecim";
            this.Load += new System.EventHandler(this.frmAnaMenu_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlUyari.ResumeLayout(false);
            this.pnlUyari.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnAnaSayfa;
        private System.Windows.Forms.Button btnKitaplar;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnRaporlar;
        private System.Windows.Forms.Button btnOduncIade;
        private System.Windows.Forms.Button btnUyeler;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlUyari;
        private System.Windows.Forms.Label lblUyari;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblIadeBekleyen;
        private System.Windows.Forms.Label lblIadeBekleyenBaslik;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblAktifUye;
        private System.Windows.Forms.Label lblAktifUyeBaslik;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblToplamKitap;
        private System.Windows.Forms.Label lblToplamKitapBaslik;
    }
}
