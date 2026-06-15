using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using KutuphaneRandevu.Models;

namespace KutuphaneRandevu
{
    public partial class frmUyeler : Form
    {
        public frmUyeler()
        {
            InitializeComponent();
        }

        private void frmUyeler_Load(object sender, EventArgs e)
        {
            UyeleriListele();
        }

        // Üyeleri veritabanından çekip DataGridView'e doldurur.
        // aramaMetni: TextBox'a yazılan metin (ad, soyad, telefon arar)
        private void UyeleriListele(string aramaMetni = "")
        {
            try
            {
                using (KutuphaneContext context = new KutuphaneContext())
                {
                    // AsQueryable ile daha çalıştırılmamış bir sorgu başlatıyoruz.
                    var sorgu = context.Uyeler.AsQueryable();

                    // Eğer chkTumUyeler işaretli değilse, SADECE Aktif (1) olan üyeleri getir! (Soft Delete filtrelemesi)
                    if (!chkTumUyeler.Checked)
                    {
                        sorgu = sorgu.Where(u => u.Aktif == 1);
                    }

                    // Arama kutusu doluysa, Ad, Soyad veya Telefona göre içinde geçenleri (Contains) filtrele.
                    if (!string.IsNullOrEmpty(aramaMetni))
                    {
                        sorgu = sorgu.Where(u => u.Ad.Contains(aramaMetni) || 
                                                 u.Soyad.Contains(aramaMetni) || 
                                                 u.Telefon.Contains(aramaMetni));
                    }

                    // İstediğimiz alanları (kolonları) yeni bir anonim tipe çevirip listeye döküyoruz.
                    var liste = sorgu.Select(u => new 
                    {
                        u.UyeID,
                        u.Ad,
                        u.Soyad,
                        u.Telefon,
                        u.Email,
                        u.TcKimlik,
                        u.Aktif
                    }).ToList();

                    dgvUyeler.DataSource = liste;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Üyeler listelenirken hata oluştu: " + ex.Message);
            }
        }

        private void Temizle()
        {
            txtID.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtTC.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            // Ad ve Soyad girilmiş mi diye validation (doğrulama) yapıyoruz.
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Lütfen Ad ve Soyad alanlarını doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (KutuphaneContext context = new KutuphaneContext())
                {
                    // Entity Framework ile yeni üye eklemek için Uye sınıfından bir obje oluşturuyoruz.
                    Uye yeniUye = new Uye
                    {
                        Ad = txtAd.Text.Trim(),
                        Soyad = txtSoyad.Text.Trim(),
                        Telefon = txtTelefon.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        TcKimlik = txtTC.Text.Trim(),
                        Aktif = 1 // Yeni üye direkt aktiftir.
                    };

                    context.Uyeler.Add(yeniUye); // EF'e ekle
                    context.SaveChanges();       // Veritabanına kaydet (Arka planda INSERT sorgusu)

                    MessageBox.Show("Üye başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UyeleriListele();
                    Temizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // Kullanıcı bir satır seçti mi? (ID var mı?)
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Lütfen güncellenecek üyeyi tablodan seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (KutuphaneContext context = new KutuphaneContext())
                {
                    int id = Convert.ToInt32(txtID.Text);
                    
                    // LINQ ile güncellenecek üyeyi bul
                    Uye guncellenecek = context.Uyeler.FirstOrDefault(u => u.UyeID == id);
                    if (guncellenecek != null)
                    {
                        // Özelliklerini Textbox'lardan alarak değiştir.
                        guncellenecek.Ad = txtAd.Text.Trim();
                        guncellenecek.Soyad = txtSoyad.Text.Trim();
                        guncellenecek.Telefon = txtTelefon.Text.Trim();
                        guncellenecek.Email = txtEmail.Text.Trim();
                        guncellenecek.TcKimlik = txtTC.Text.Trim();

                        // Sadece SaveChanges dememiz yetiyor. (UPDATE komutunu kendi yazar).
                        context.SaveChanges();
                        MessageBox.Show("Üye güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        UyeleriListele();
                        Temizle();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        private void btnPasifeAl_Click(object sender, EventArgs e)
        {
            // Gerçek silme (DELETE) yerine soft delete (pasife alma) işlemi yapıyoruz. PDF'te böyle istenmiş.
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Lütfen pasife alınacak üyeyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kullanıcıya emin misin diye soruyoruz. (DialogResult)
            DialogResult dr = MessageBox.Show("Bu üyeyi pasife almak istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes) // Eğer Evet'e basarsa
            {
                try
                {
                    using (KutuphaneContext context = new KutuphaneContext())
                    {
                        int id = Convert.ToInt32(txtID.Text);
                        Uye pasifEdilecek = context.Uyeler.FirstOrDefault(u => u.UyeID == id);
                        
                        if (pasifEdilecek != null)
                        {
                            // Üyeyi silmek yerine Aktif değerini 0 (Pasif) yapıyoruz.
                            pasifEdilecek.Aktif = 0;
                            context.SaveChanges(); // Güncelle (UPDATE)

                            MessageBox.Show("Üye pasife alındı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            UyeleriListele(); // Listeyi yenile
                            Temizle();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("İşlem hatası: " + ex.Message);
                }
            }
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            // Arama butonuna basınca TextBox'taki değeri metoda gönderip arama yapıyoruz.
            UyeleriListele(txtArama.Text.Trim());
        }

        private void chkTumUyeler_CheckedChanged(object sender, EventArgs e)
        {
            // CheckBox işaretlendiğinde veya işareti kalktığında listeyi otomatik yenile.
            UyeleriListele(txtArama.Text.Trim());
        }

        private void dgvUyeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUyeler.Rows[e.RowIndex];
                txtID.Text = row.Cells["UyeID"].Value.ToString();
                txtAd.Text = row.Cells["Ad"].Value.ToString();
                txtSoyad.Text = row.Cells["Soyad"].Value.ToString();
                txtTC.Text = row.Cells["TcKimlik"].Value.ToString();
                txtTelefon.Text = row.Cells["Telefon"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();

                GecmisGoster(txtID.Text);
            }
        }

        // Seçili üyenin ödünç geçmişini aşağıdaki datagridview'da gösterir
        private void GecmisGoster(string uyeIdText)
        {
            try
            {
                using (KutuphaneContext context = new KutuphaneContext())
                {
                    int uyeId = Convert.ToInt32(uyeIdText);
                    var gecmis = context.OduncIslemleri
                        .Where(o => o.UyeID == uyeId)
                        .OrderByDescending(o => o.OduncTarihi)
                        .Select(o => new 
                        { 
                            o.Kitap.KitapAdi, 
                            o.OduncTarihi, 
                            o.IadeTarihiGercek, 
                            o.Durum 
                        })
                        .ToList();
                        
                    dgvGecmis.DataSource = gecmis;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Geçmiş getirilemedi: " + ex.Message);
            }
        }
    }
}
