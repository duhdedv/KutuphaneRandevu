namespace KutuphaneRandevu
{
    partial class frmOduncIade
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageOdunc = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnOduncVer = new System.Windows.Forms.Button();
            this.dtpIadeTarihiPlan = new System.Windows.Forms.DateTimePicker();
            this.lblIadePlan = new System.Windows.Forms.Label();
            this.dtpOduncTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblOduncTarih = new System.Windows.Forms.Label();
            this.cmbOduncKitap = new System.Windows.Forms.ComboBox();
            this.lblKitap = new System.Windows.Forms.Label();
            this.cmbOduncUye = new System.Windows.Forms.ComboBox();
            this.lblUye = new System.Windows.Forms.Label();
            this.tabPageIade = new System.Windows.Forms.TabPage();
            this.dgvIadeListe = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnIadeAl = new System.Windows.Forms.Button();
            this.cmbIadeUye = new System.Windows.Forms.ComboBox();
            this.lblIadeUye = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPageOdunc.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tabPageIade.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIadeListe)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageOdunc);
            this.tabControl1.Controls.Add(this.tabPageIade);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 510);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageOdunc
            // 
            this.tabPageOdunc.Controls.Add(this.panel1);
            this.tabPageOdunc.Location = new System.Drawing.Point(4, 29);
            this.tabPageOdunc.Name = "tabPageOdunc";
            this.tabPageOdunc.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageOdunc.Size = new System.Drawing.Size(792, 477);
            this.tabPageOdunc.TabIndex = 0;
            this.tabPageOdunc.Text = "Ödünç Ver";
            this.tabPageOdunc.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.btnOduncVer);
            this.panel1.Controls.Add(this.dtpIadeTarihiPlan);
            this.panel1.Controls.Add(this.lblIadePlan);
            this.panel1.Controls.Add(this.dtpOduncTarihi);
            this.panel1.Controls.Add(this.lblOduncTarih);
            this.panel1.Controls.Add(this.cmbOduncKitap);
            this.panel1.Controls.Add(this.lblKitap);
            this.panel1.Controls.Add(this.cmbOduncUye);
            this.panel1.Controls.Add(this.lblUye);
            this.panel1.Location = new System.Drawing.Point(180, 50);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(400, 350);
            this.panel1.TabIndex = 0;
            // 
            // btnOduncVer
            // 
            this.btnOduncVer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnOduncVer.FlatAppearance.BorderSize = 0;
            this.btnOduncVer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOduncVer.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOduncVer.ForeColor = System.Drawing.Color.White;
            this.btnOduncVer.Location = new System.Drawing.Point(30, 270);
            this.btnOduncVer.Name = "btnOduncVer";
            this.btnOduncVer.Size = new System.Drawing.Size(340, 40);
            this.btnOduncVer.TabIndex = 8;
            this.btnOduncVer.Text = "Ödünç Ver";
            this.btnOduncVer.UseVisualStyleBackColor = false;
            this.btnOduncVer.Click += new System.EventHandler(this.btnOduncVer_Click);
            // 
            // dtpIadeTarihiPlan
            // 
            this.dtpIadeTarihiPlan.Enabled = false;
            this.dtpIadeTarihiPlan.Location = new System.Drawing.Point(30, 220);
            this.dtpIadeTarihiPlan.Name = "dtpIadeTarihiPlan";
            this.dtpIadeTarihiPlan.Size = new System.Drawing.Size(340, 27);
            this.dtpIadeTarihiPlan.TabIndex = 7;
            // 
            // lblIadePlan
            // 
            this.lblIadePlan.AutoSize = true;
            this.lblIadePlan.Location = new System.Drawing.Point(26, 197);
            this.lblIadePlan.Name = "lblIadePlan";
            this.lblIadePlan.Size = new System.Drawing.Size(127, 20);
            this.lblIadePlan.TabIndex = 6;
            this.lblIadePlan.Text = "Planlanan İade (*)";
            // 
            // dtpOduncTarihi
            // 
            this.dtpOduncTarihi.Enabled = false;
            this.dtpOduncTarihi.Location = new System.Drawing.Point(30, 160);
            this.dtpOduncTarihi.Name = "dtpOduncTarihi";
            this.dtpOduncTarihi.Size = new System.Drawing.Size(340, 27);
            this.dtpOduncTarihi.TabIndex = 5;
            // 
            // lblOduncTarih
            // 
            this.lblOduncTarih.AutoSize = true;
            this.lblOduncTarih.Location = new System.Drawing.Point(26, 137);
            this.lblOduncTarih.Name = "lblOduncTarih";
            this.lblOduncTarih.Size = new System.Drawing.Size(109, 20);
            this.lblOduncTarih.TabIndex = 4;
            this.lblOduncTarih.Text = "Ödünç Tarihi (*)";
            // 
            // cmbOduncKitap
            // 
            this.cmbOduncKitap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOduncKitap.FormattingEnabled = true;
            this.cmbOduncKitap.Location = new System.Drawing.Point(30, 100);
            this.cmbOduncKitap.Name = "cmbOduncKitap";
            this.cmbOduncKitap.Size = new System.Drawing.Size(340, 28);
            this.cmbOduncKitap.TabIndex = 3;
            // 
            // lblKitap
            // 
            this.lblKitap.AutoSize = true;
            this.lblKitap.Location = new System.Drawing.Point(26, 77);
            this.lblKitap.Name = "lblKitap";
            this.lblKitap.Size = new System.Drawing.Size(84, 20);
            this.lblKitap.TabIndex = 2;
            this.lblKitap.Text = "Kitap Seç (*)";
            // 
            // cmbOduncUye
            // 
            this.cmbOduncUye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOduncUye.FormattingEnabled = true;
            this.cmbOduncUye.Location = new System.Drawing.Point(30, 40);
            this.cmbOduncUye.Name = "cmbOduncUye";
            this.cmbOduncUye.Size = new System.Drawing.Size(340, 28);
            this.cmbOduncUye.TabIndex = 1;
            // 
            // lblUye
            // 
            this.lblUye.AutoSize = true;
            this.lblUye.Location = new System.Drawing.Point(26, 17);
            this.lblUye.Name = "lblUye";
            this.lblUye.Size = new System.Drawing.Size(77, 20);
            this.lblUye.TabIndex = 0;
            this.lblUye.Text = "Üye Seç (*)";
            // 
            // tabPageIade
            // 
            this.tabPageIade.Controls.Add(this.dgvIadeListe);
            this.tabPageIade.Controls.Add(this.panel2);
            this.tabPageIade.Location = new System.Drawing.Point(4, 29);
            this.tabPageIade.Name = "tabPageIade";
            this.tabPageIade.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageIade.Size = new System.Drawing.Size(792, 477);
            this.tabPageIade.TabIndex = 1;
            this.tabPageIade.Text = "İade Al";
            this.tabPageIade.UseVisualStyleBackColor = true;
            // 
            // dgvIadeListe
            // 
            this.dgvIadeListe.AllowUserToAddRows = false;
            this.dgvIadeListe.AllowUserToDeleteRows = false;
            this.dgvIadeListe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvIadeListe.BackgroundColor = System.Drawing.Color.White;
            this.dgvIadeListe.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvIadeListe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIadeListe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvIadeListe.Location = new System.Drawing.Point(3, 73);
            this.dgvIadeListe.Name = "dgvIadeListe";
            this.dgvIadeListe.ReadOnly = true;
            this.dgvIadeListe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIadeListe.Size = new System.Drawing.Size(786, 401);
            this.dgvIadeListe.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.btnIadeAl);
            this.panel2.Controls.Add(this.cmbIadeUye);
            this.panel2.Controls.Add(this.lblIadeUye);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(786, 70);
            this.panel2.TabIndex = 0;
            // 
            // btnIadeAl
            // 
            this.btnIadeAl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnIadeAl.FlatAppearance.BorderSize = 0;
            this.btnIadeAl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIadeAl.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIadeAl.ForeColor = System.Drawing.Color.White;
            this.btnIadeAl.Location = new System.Drawing.Point(380, 25);
            this.btnIadeAl.Name = "btnIadeAl";
            this.btnIadeAl.Size = new System.Drawing.Size(150, 30);
            this.btnIadeAl.TabIndex = 2;
            this.btnIadeAl.Text = "Seçili Kitabı İade Al";
            this.btnIadeAl.UseVisualStyleBackColor = false;
            this.btnIadeAl.Click += new System.EventHandler(this.btnIadeAl_Click);
            // 
            // cmbIadeUye
            // 
            this.cmbIadeUye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIadeUye.FormattingEnabled = true;
            this.cmbIadeUye.Location = new System.Drawing.Point(120, 26);
            this.cmbIadeUye.Name = "cmbIadeUye";
            this.cmbIadeUye.Size = new System.Drawing.Size(240, 28);
            this.cmbIadeUye.TabIndex = 1;
            this.cmbIadeUye.SelectedIndexChanged += new System.EventHandler(this.cmbIadeUye_SelectedIndexChanged);
            // 
            // lblIadeUye
            // 
            this.lblIadeUye.AutoSize = true;
            this.lblIadeUye.Location = new System.Drawing.Point(20, 29);
            this.lblIadeUye.Name = "lblIadeUye";
            this.lblIadeUye.Size = new System.Drawing.Size(63, 20);
            this.lblIadeUye.TabIndex = 0;
            this.lblIadeUye.Text = "Üye Seç:";
            // 
            // frmOduncIade
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 510);
            this.Controls.Add(this.tabControl1);
            this.Name = "frmOduncIade";
            this.Text = "Ödünç / İade İşlemleri";
            this.Load += new System.EventHandler(this.frmOduncIade_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPageOdunc.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabPageIade.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIadeListe)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageOdunc;
        private System.Windows.Forms.TabPage tabPageIade;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnOduncVer;
        private System.Windows.Forms.DateTimePicker dtpIadeTarihiPlan;
        private System.Windows.Forms.Label lblIadePlan;
        private System.Windows.Forms.DateTimePicker dtpOduncTarihi;
        private System.Windows.Forms.Label lblOduncTarih;
        private System.Windows.Forms.ComboBox cmbOduncKitap;
        private System.Windows.Forms.Label lblKitap;
        private System.Windows.Forms.ComboBox cmbOduncUye;
        private System.Windows.Forms.Label lblUye;
        private System.Windows.Forms.DataGridView dgvIadeListe;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnIadeAl;
        private System.Windows.Forms.ComboBox cmbIadeUye;
        private System.Windows.Forms.Label lblIadeUye;
    }
}
