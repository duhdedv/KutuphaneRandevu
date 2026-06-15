using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using KutuphaneRandevu.Models;

namespace KutuphaneRandevu
{
    public partial class frmKitaplar : Form
    {
        public frmKitaplar()
        {
            InitializeComponent();
        }

        private void frmKitaplar_Load(object sender, EventArgs e)
        {
            KitaplariListele();
        }

        // Veritabanından kitapları Entity Framework kullanarak çekip DataGridView'e (tabloya) dolduran metod.
        // aramaMetni parametresi varsayılan olarak boştur (""). Eğer bir şey yazılırsa ona göre filtreler.
        private void KitaplariListele(string aramaMetni = "")
        {
            try
            {
                // Entity Framework Context nesnemizi oluşturuyoruz.
                using (KutuphaneContext context = new KutuphaneContext())
                {
                    // Başlangıçta tüm kitapları alacak bir sorgu (Query) hazırlıyoruz. AsQueryable() ile bu sorgunun daha çalışmadığını belirtiyoruz.
                    var sorgu = context.Kitaplar.AsQueryable();

                    // Eğer kullanıcı arama kutusuna bir şey yazmışsa (boş değilse) sorguya WHERE şartı ekle (LINQ).
                    if (!string.IsNullOrEmpty(aramaMetni))
                    {
                        // x => x... mantığı LINQ Lambda Expression'dır. 
                        // "Öyle ki x'in KitapAdi'nda aramaMetni geçsin (Contains)" anlamına gelir.
                        sorgu = sorgu.Where(x => x.KitapAdi.Contains(aramaMetni) || 
                                                 x.YazarAdi.Contains(aramaMetni) || 
                                                 x.ISBN.Contains(aramaMetni));
                    }

                    // Sorgunun sonucundan sadece istediğimiz kolonları Select ile seçip, ToList() ile liste haline getirip tabloya veriyoruz.
                    var liste = sorgu.Select(k => new 
                    { 
                        k.KitapID, 
                        k.ISBN, 
                        k.KitapAdi, 
                        k.YazarAdi, 
                        k.YayineviAdi, 
                        k.YayinYili, 
                        k.Kategori, 
                        k.AdetMevcut, 
                        k.AdetMusait 
                    }).ToList();

                    dgvKitaplar.DataSource = liste;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitaplar listelenirken hata oluştu: " + ex.Message);
            }
        }

        // Forma girilen bilgileri kutucuklardan (TextBox) silip temizleyen metod.
        private void Temizle()
        {
            txtID.Clear();
            txtISBN.Clear();
            txtKitapAdi.Clear();
            txtYazarAdi.Clear();
            txtYayinevi.Clear();
            txtYayinYili.Clear();
            cmbKategori.SelectedIndex = -1; // ComboBox'taki seçimi kaldır.
            txtAdet.Clear();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            // İlgili kutucukların boş olup olmadığını kontrol ediyoruz. (Validation / Doğrulama)
            if (string.IsNullOrWhiteSpace(txtKitapAdi.Text) || string.IsNullOrWhiteSpace(txtYazarAdi.Text) || string.IsNullOrWhiteSpace(txtAdet.Text))
            {
                MessageBox.Show("Lütfen zorunlu alanları (Kitap Adı, Yazar Adı, Adet) doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Kodun devamının çalışmasını durdurur.
            }

            try
            {
                using (KutuphaneContext context = new KutuphaneContext())
                {
                    int adet = Convert.ToInt32(txtAdet.Text);

                    // Entity Framework'ün güzelliği: SQL (INSERT INTO) yazmak yerine yepyeni bir "Kitap" nesnesi (objesi) oluşturuyoruz.
                    Kitap yeniKitap = new Kitap
                    {
                        ISBN = txtISBN.Text.Trim(),
                        KitapAdi = txtKitapAdi.Text.Trim(),
                        YazarAdi = txtYazarAdi.Text.Trim(),
                        YayineviAdi = txtYayinevi.Text.Trim(),
                        // Yıl boşsa null yap, doluysa tam sayıya çevir.
                        YayinYili = string.IsNullOrEmpty(txtYayinYili.Text) ? (int?)null : Convert.ToInt32(txtYayinYili.Text),
                        Kategori = cmbKategori.Text,
                        AdetMevcut = adet,
                        AdetMusait = adet // Yeni eklendiği için tamamı müsaittir.
                    };

                    // Bu oluşturduğumuz Kitap nesnesini veritabanındaki Kitaplar tablosuna ekle diyoruz.
                    context.Kitaplar.Add(yeniKitap);
                    
                    // İşlemleri kaydet (Entity Framework tüm SQL komutlarını arka planda kendisi oluşturup çalıştırır).
                    context.SaveChanges();
                    
                    MessageBox.Show("Kitap başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Ekledikten sonra listeyi güncelleyelim ve kutuları temizleyelim.
                    KitaplariListele();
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
            // Gizli olarak tuttuğumuz txtID kutusu boşsa, kullanıcı tablodan bir kitap seçmemiştir.
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Lütfen güncellenecek kitabı tablodan seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (KutuphaneContext context = new KutuphaneContext())
                {
                    int id = Convert.ToInt32(txtID.Text);
                    
                    // LINQ ile güncellenecek kitabı veritabanından buluyoruz (First veya Default, bulamazsa null döndürür).
                    Kitap guncellenecekKitap = context.Kitaplar.FirstOrDefault(k => k.KitapID == id);

                    if (guncellenecekKitap != null)
                    {
                        // Entity Framework'te güncellemek için, bulduğumuz objenin özelliklerini (property) yeni değerlerle değiştirip SaveChanges demek yeterlidir. (SQL UPDATE yazmaya gerek yok)
                        guncellenecekKitap.ISBN = txtISBN.Text.Trim();
                        guncellenecekKitap.KitapAdi = txtKitapAdi.Text.Trim();
                        guncellenecekKitap.YazarAdi = txtYazarAdi.Text.Trim();
                        guncellenecekKitap.YayineviAdi = txtYayinevi.Text.Trim();
                        guncellenecekKitap.YayinYili = string.IsNullOrEmpty(txtYayinYili.Text) ? (int?)null : Convert.ToInt32(txtYayinYili.Text);
                        guncellenecekKitap.Kategori = cmbKategori.Text;
                        
                        int yeniAdet = Convert.ToInt32(txtAdet.Text);
                        
                        // Eski mevcutla yeni mevcut arasındaki farkı bularak AdetMusait'i bozmamaya çalışıyoruz.
                        int dışardakiKitapSayısı = guncellenecekKitap.AdetMevcut - guncellenecekKitap.AdetMusait;
                        guncellenecekKitap.AdetMevcut = yeniAdet;
                        guncellenecekKitap.AdetMusait = yeniAdet - dışardakiKitapSayısı;

                        context.SaveChanges();
                        
                        MessageBox.Show("Kitap güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        KitaplariListele();
                        Temizle();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Lütfen silinecek kitabı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = MessageBox.Show("Bu kitabı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    using (KutuphaneContext context = new KutuphaneContext())
                    {
                        int id = Convert.ToInt32(txtID.Text);
                        
                        // Önce sileceğimiz kitabı buluyoruz
                        Kitap silinecekKitap = context.Kitaplar.FirstOrDefault(k => k.KitapID == id);
                        
                        if (silinecekKitap != null)
                        {
                            // Remove metodu ile bu kitabı silinecekler listesine alıyoruz. 
                            context.Kitaplar.Remove(silinecekKitap);
                            // SaveChanges dediğimizde arka planda DELETE FROM Kitaplar WHERE... SQL sorgusu çalışır.
                            context.SaveChanges();
                            
                            MessageBox.Show("Kitap silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            KitaplariListele();
                            Temizle();
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Eğer bu kitap ödünç verildiyse OduncIslemleri tablosunda bağlı olduğu için Foreign Key hatası verir.
                    MessageBox.Show("Silme hatası (Muhtemelen bu kitap bir üyeye ödünç verildiği için silinemiyor): " + ex.Message);
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            KitaplariListele(txtArama.Text.Trim());
        }

        private void dgvKitaplar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Gridde (Tabloda) herhangi bir satıra tıklandığında seçili olan verileri Sağ taraftaki Textbox'lara aktarırız (Güncelleme ve Silme işlemleri için gereklidir).
            // e.RowIndex: Tıklanan satırın numarasıdır. Başlık satırına tıklarsa -1 olur, biz geçerli bir satır (>0) istiyoruz.
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKitaplar.Rows[e.RowIndex];
                
                // Seçili satırdaki hücrelerin içindeki değeri (Value) alıp ilgili kutucuklara string olarak (.ToString()) atıyoruz.
                txtID.Text = row.Cells["KitapID"].Value.ToString();
                txtISBN.Text = row.Cells["ISBN"].Value.ToString();
                txtKitapAdi.Text = row.Cells["KitapAdi"].Value.ToString();
                txtYazarAdi.Text = row.Cells["YazarAdi"].Value.ToString();
                txtYayinevi.Text = row.Cells["YayineviAdi"].Value.ToString();
                txtYayinYili.Text = row.Cells["YayinYili"].Value.ToString();
                cmbKategori.Text = row.Cells["Kategori"].Value.ToString();
                txtAdet.Text = row.Cells["AdetMevcut"].Value.ToString();
            }
        }

        // Hoca'nın PDF'te özellikle istediği bölüm: AdetMusait 0 olan (stoku biten) kitapların satırını kırmızı yapma
        // CellFormatting olayı, DataGridView içine her bir hücre çizilirken tetiklenir.
        private void dgvKitaplar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Eğer o an çizilen sütunun ismi "AdetMusait" ise...
            if (dgvKitaplar.Columns[e.ColumnIndex].Name == "AdetMusait")
            {
                // Değer null değilse ve sayısal değeri 0 ise...
                if (e.Value != null && e.Value != DBNull.Value && Convert.ToInt32(e.Value) == 0)
                {
                    // O hücrenin bulunduğu satırın (RowIndex) arka plan rengini LightCoral (Açık Kırmızı) yap.
                    dgvKitaplar.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightCoral;
                }
            }
        }
    }
}
