namespace KutuphaneRandevu
{
    partial class frmUyeler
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
            this.chkTumUyeler = new System.Windows.Forms.CheckBox();
            this.btnAra = new System.Windows.Forms.Button();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.lblArama = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnPasifeAl = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTC = new System.Windows.Forms.TextBox();
            this.lblTC = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dgvUyeler = new System.Windows.Forms.DataGridView();
            this.dgvGecmis = new System.Windows.Forms.DataGridView();
            this.lblGecmisBaslik = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUyeler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGecmis)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.chkTumUyeler);
            this.pnlTop.Controls.Add(this.btnAra);
            this.pnlTop.Controls.Add(this.txtArama);
            this.pnlTop.Controls.Add(this.lblArama);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(550, 50);
            this.pnlTop.TabIndex = 0;
            // 
            // chkTumUyeler
            // 
            this.chkTumUyeler.AutoSize = true;
            this.chkTumUyeler.Location = new System.Drawing.Point(420, 16);
            this.chkTumUyeler.Name = "chkTumUyeler";
            this.chkTumUyeler.Size = new System.Drawing.Size(117, 17);
            this.chkTumUyeler.TabIndex = 3;
            this.chkTumUyeler.Text = "Tüm Üyeleri Göster";
            this.chkTumUyeler.UseVisualStyleBackColor = true;
            this.chkTumUyeler.CheckedChanged += new System.EventHandler(this.chkTumUyeler_CheckedChanged);
            // 
            // btnAra
            // 
            this.btnAra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnAra.FlatAppearance.BorderSize = 0;
            this.btnAra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAra.ForeColor = System.Drawing.Color.White;
            this.btnAra.Location = new System.Drawing.Point(340, 12);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(70, 25);
            this.btnAra.TabIndex = 2;
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = false;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // txtArama
            // 
            this.txtArama.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtArama.Location = new System.Drawing.Point(130, 12);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(200, 25);
            this.txtArama.TabIndex = 1;
            // 
            // lblArama
            // 
            this.lblArama.AutoSize = true;
            this.lblArama.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblArama.Location = new System.Drawing.Point(12, 15);
            this.lblArama.Name = "lblArama";
            this.lblArama.Size = new System.Drawing.Size(112, 17);
            this.lblArama.TabIndex = 0;
            this.lblArama.Text = "Ad, Soyad veya TC:";
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.lblBaslik);
            this.pnlRight.Controls.Add(this.btnPasifeAl);
            this.pnlRight.Controls.Add(this.btnGuncelle);
            this.pnlRight.Controls.Add(this.btnEkle);
            this.pnlRight.Controls.Add(this.txtEmail);
            this.pnlRight.Controls.Add(this.lblEmail);
            this.pnlRight.Controls.Add(this.txtTelefon);
            this.pnlRight.Controls.Add(this.lblTelefon);
            this.pnlRight.Controls.Add(this.txtTC);
            this.pnlRight.Controls.Add(this.lblTC);
            this.pnlRight.Controls.Add(this.txtSoyad);
            this.pnlRight.Controls.Add(this.lblSoyad);
            this.pnlRight.Controls.Add(this.txtAd);
            this.pnlRight.Controls.Add(this.lblAd);
            this.pnlRight.Controls.Add(this.txtID);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(550, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(250, 510);
            this.pnlRight.TabIndex = 1;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblBaslik.Location = new System.Drawing.Point(16, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(102, 21);
            this.lblBaslik.TabIndex = 15;
            this.lblBaslik.Text = "Üye Bilgileri";
            // 
            // btnPasifeAl
            // 
            this.btnPasifeAl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnPasifeAl.FlatAppearance.BorderSize = 0;
            this.btnPasifeAl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPasifeAl.ForeColor = System.Drawing.Color.White;
            this.btnPasifeAl.Location = new System.Drawing.Point(20, 390);
            this.btnPasifeAl.Name = "btnPasifeAl";
            this.btnPasifeAl.Size = new System.Drawing.Size(205, 30);
            this.btnPasifeAl.TabIndex = 14;
            this.btnPasifeAl.Text = "Pasife Al (Sil)";
            this.btnPasifeAl.UseVisualStyleBackColor = false;
            this.btnPasifeAl.Click += new System.EventHandler(this.btnPasifeAl_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(125, 350);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(100, 30);
            this.btnGuncelle.TabIndex = 13;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(20, 350);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(100, 30);
            this.btnEkle.TabIndex = 12;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(20, 290);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(205, 20);
            this.txtEmail.TabIndex = 10;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(17, 274);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(32, 13);
            this.lblEmail.TabIndex = 9;
            this.lblEmail.Text = "Email";
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(20, 240);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(205, 20);
            this.txtTelefon.TabIndex = 8;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(17, 224);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(43, 13);
            this.lblTelefon.TabIndex = 7;
            this.lblTelefon.Text = "Telefon";
            // 
            // txtTC
            // 
            this.txtTC.Location = new System.Drawing.Point(20, 190);
            this.txtTC.Name = "txtTC";
            this.txtTC.Size = new System.Drawing.Size(205, 20);
            this.txtTC.TabIndex = 6;
            // 
            // lblTC
            // 
            this.lblTC.AutoSize = true;
            this.lblTC.Location = new System.Drawing.Point(17, 174);
            this.lblTC.Name = "lblTC";
            this.lblTC.Size = new System.Drawing.Size(21, 13);
            this.lblTC.TabIndex = 5;
            this.lblTC.Text = "TC";
            // 
            // txtSoyad
            // 
            this.txtSoyad.Location = new System.Drawing.Point(20, 140);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(205, 20);
            this.txtSoyad.TabIndex = 4;
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Location = new System.Drawing.Point(17, 124);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(48, 13);
            this.lblSoyad.TabIndex = 3;
            this.lblSoyad.Text = "Soyad (*)";
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(20, 90);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(205, 20);
            this.txtAd.TabIndex = 2;
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(17, 74);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(31, 13);
            this.lblAd.TabIndex = 1;
            this.lblAd.Text = "Ad (*)";
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(63, 14);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(46, 20);
            this.txtID.TabIndex = 0;
            this.txtID.Visible = false;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 50);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.dgvUyeler);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.dgvGecmis);
            this.splitContainer1.Panel2.Controls.Add(this.lblGecmisBaslik);
            this.splitContainer1.Size = new System.Drawing.Size(550, 460);
            this.splitContainer1.SplitterDistance = 300;
            this.splitContainer1.TabIndex = 2;
            // 
            // dgvUyeler
            // 
            this.dgvUyeler.AllowUserToAddRows = false;
            this.dgvUyeler.AllowUserToDeleteRows = false;
            this.dgvUyeler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUyeler.BackgroundColor = System.Drawing.Color.White;
            this.dgvUyeler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUyeler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUyeler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUyeler.Location = new System.Drawing.Point(0, 0);
            this.dgvUyeler.Name = "dgvUyeler";
            this.dgvUyeler.ReadOnly = true;
            this.dgvUyeler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUyeler.Size = new System.Drawing.Size(550, 300);
            this.dgvUyeler.TabIndex = 0;
            this.dgvUyeler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUyeler_CellClick);
            // 
            // dgvGecmis
            // 
            this.dgvGecmis.AllowUserToAddRows = false;
            this.dgvGecmis.AllowUserToDeleteRows = false;
            this.dgvGecmis.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGecmis.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.dgvGecmis.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvGecmis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGecmis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGecmis.Location = new System.Drawing.Point(0, 30);
            this.dgvGecmis.Name = "dgvGecmis";
            this.dgvGecmis.ReadOnly = true;
            this.dgvGecmis.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGecmis.Size = new System.Drawing.Size(550, 126);
            this.dgvGecmis.TabIndex = 1;
            // 
            // lblGecmisBaslik
            // 
            this.lblGecmisBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGecmisBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGecmisBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblGecmisBaslik.Name = "lblGecmisBaslik";
            this.lblGecmisBaslik.Size = new System.Drawing.Size(550, 30);
            this.lblGecmisBaslik.TabIndex = 0;
            this.lblGecmisBaslik.Text = "Seçili Üyenin Ödünç Geçmişi";
            this.lblGecmisBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmUyeler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 510);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlRight);
            this.Name = "frmUyeler";
            this.Text = "Üyeler";
            this.Load += new System.EventHandler(this.frmUyeler_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUyeler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGecmis)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.Label lblArama;
        private System.Windows.Forms.CheckBox chkTumUyeler;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnPasifeAl;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTC;
        private System.Windows.Forms.Label lblTC;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.DataGridView dgvUyeler;
        private System.Windows.Forms.DataGridView dgvGecmis;
        private System.Windows.Forms.Label lblGecmisBaslik;
    }
}
