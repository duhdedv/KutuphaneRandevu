using System;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneRandevu
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            // Kullanıcı adı "admin" ve şifre "1234" mü diye kontrol ediyoruz.
            // Bu basit bir admin (yönetici) girişidir, veritabanına bağlanmadan hızlıca kontrol edilir.
            if (txtKullaniciAdi.Text == "admin" && txtSifre.Text == "1234")
            {
                // Şifre doğruysa frmAnaMenu isimli formu hafızada (RAM) oluştur (new).
                frmAnaMenu anaMenu = new frmAnaMenu();
                anaMenu.Show();
                this.Hide(); 
            }
            else
            {
                MessageBox.Show("Hatalı kullanıcı adı veya şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
