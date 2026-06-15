using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using KutuphaneRandevu.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace KutuphaneRandevu
{
    public partial class frmRaporlar : Form
    {
        public frmRaporlar()
        {
            InitializeComponent();
        }

        private void frmRaporlar_Load(object sender, EventArgs e)
        {
            RaporlariGetir();
        }

        private void RaporlariGetir()
        {
            try
            {
                using (KutuphaneContext context = new KutuphaneContext())
                {
                    // Özet Sayılar
                    lblAktifUye.Text = "Aktif Üye Sayısı: " + context.Uyeler.Count(u => u.Aktif == 1).ToString();
                    int toplamKitap = context.Kitaplar.Any() ? context.Kitaplar.Sum(k => k.AdetMevcut) : 0;
                    lblToplamKitap.Text = "Toplam Kitap Adedi: " + toplamKitap.ToString();

                    // 1. En Çok Ödünç Alınan 10 Kitap
                    var populer = context.OduncIslemleri
                        .GroupBy(o => o.Kitap.KitapAdi)
                        .Select(g => new { KitapAdi = g.Key, OduncalinmaSayisi = g.Count() })
                        .OrderByDescending(x => x.OduncalinmaSayisi)
                        .Take(10)
                        .ToList();
                    dgvEnCokAlinanlar.DataSource = populer;

                    // 2. Bugün İade Bekleyen Kitaplar
                    DateTime bugun = DateTime.Today;
                    var bugunIade = context.OduncIslemleri
                        .Where(o => o.IadeTarihiGercek == null && o.IadeTarihiPlan == bugun)
                        .Select(o => new { o.Kitap.KitapAdi, UyeAdSoyad = o.Uye.Ad + " " + o.Uye.Soyad, o.OduncTarihi })
                        .ToList();
                    dgvBugunIade.DataSource = bugunIade;

                    // 3. Gecikmeli İadeler
                    var gecikenler = context.OduncIslemleri
                        .Where(o => o.IadeTarihiGercek == null && o.IadeTarihiPlan < bugun)
                        .Select(o => new 
                        { 
                            o.Kitap.KitapAdi, 
                            UyeAdSoyad = o.Uye.Ad + " " + o.Uye.Soyad, 
                            o.IadeTarihiPlan,
                            GecikmeGunSayisi = System.Data.Entity.DbFunctions.DiffDays(o.IadeTarihiPlan, DateTime.Now)
                        })
                        .OrderByDescending(x => x.GecikmeGunSayisi)
                        .ToList();
                    dgvGecikenler.DataSource = gecikenler;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Raporlar getirilirken hata oluştu: " + ex.Message);
            }
        }

        private void RaporGetir(string filtreTipi)
        {
            try
            {
                using (KutuphaneContext context = new KutuphaneContext())
                {
                    // OduncIslemleri tablosundan sorgu başlatıyoruz.
                    var sorgu = context.OduncIslemleri.AsQueryable();

                    DateTime baslangic = dtpBaslangic.Value.Date; // Saati 00:00:00 yapar
                    DateTime bitis = dtpBitis.Value.Date.AddDays(1).AddSeconds(-1); // O günün 23:59:59'unu alır (içinde o gün olanları da kapsasın diye)

                    if (filtreTipi == "Gecikenler")
                    {
                        // IadeTarihiGercek null olan (hala üyede) ve IadeTarihiPlan bugünden küçük olanlar.
                        DateTime bugun = DateTime.Now.Date;
                        sorgu = sorgu.Where(o => o.IadeTarihiGercek == null && o.IadeTarihiPlan < bugun);
                    }
                    else if (filtreTipi == "TarihAraligi")
                    {
                        // OduncTarihi seçilen tarihler arasında olanlar
                        sorgu = sorgu.Where(o => o.OduncTarihi >= baslangic && o.OduncTarihi <= bitis);
                    }

                    // Sonuçları gösterim için isimsiz (anonim) listeye çevir.
                    // EF kullanarak Kitap ve Uye tablolarına ".Kitap.KitapAdi" şeklinde otomatik JOIN yapmış oluyoruz.
                    var liste = sorgu.Select(o => new
                    {
                        o.IslemID,
                        KitapAdi = o.Kitap.KitapAdi,
                        UyeAdSoyad = o.Uye.Ad + " " + o.Uye.Soyad,
                        o.OduncTarihi,
                        o.IadeTarihiPlan,
                        o.IadeTarihiGercek,
                        o.Durum
                    }).ToList();

                    if (filtreTipi == "Gecikenler")
                    {
                        dgvGecikenler.DataSource = liste;
                    }
                    else if (filtreTipi == "TarihAraligi")
                    {
                        dgvTarihArasi.DataSource = liste;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            RaporlariGetir();
        }

        private void btnTarihAra_Click(object sender, EventArgs e)
        {
            RaporGetir("TarihAraligi");
        }

        // --- BONUS PUAN İÇİN: PDF OLARAK DIŞA AKTARMA ---
        // Bu metod, o an ekranda hangi tablo (DataGridView) açıksa, 
        // içindeki tüm satırları ve sütunları okuyup şık bir PDF dosyasına çevirir.
        private void btnPdfAktar_Click(object sender, EventArgs e)
        {
            // Kullanıcıya PDF'i nereye kaydedeceğini soran pencere (SaveFileDialog)
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PDF Dosyası|*.pdf"; // Sadece PDF formatı
            sfd.Title = "Raporu PDF Olarak Kaydet";
            sfd.FileName = "KutuphaneRaporu_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".pdf";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // 1. O an açık olan Tab'deki (Sekme) DataGridView'i bulmamız lazım.
                    DataGridView aktifTablo = null;
                    if (tabControl1.SelectedTab == tabPopuler) aktifTablo = dgvEnCokAlinanlar;
                    else if (tabControl1.SelectedTab == tabBugun) aktifTablo = dgvBugunIade;
                    else if (tabControl1.SelectedTab == tabGeciken) aktifTablo = dgvGecikenler;
                    else if (tabControl1.SelectedTab == tabTarih) aktifTablo = dgvTarihArasi;

                    // Eğer tabloda hiç veri yoksa boşuna PDF oluşturmasın
                    if (aktifTablo == null || aktifTablo.Rows.Count == 0)
                    {
                        MessageBox.Show("Dışa aktarılacak veri bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 2. PDF Dosyasını oluşturmaya başlıyoruz (iTextSharp kütüphanesi sayesinde)
                    // Standart A4 boyutu seçtik ve sayfa kenar boşlukları verdik
                    Document pdfDosya = new Document(PageSize.A4.Rotate(), 10f, 10f, 20f, 0f); // Rotate() ile sayfayı yatay (Landscape) yaptık ki sütunlar sığsın.
                    PdfWriter.GetInstance(pdfDosya, new FileStream(sfd.FileName, FileMode.Create));
                    
                    pdfDosya.Open(); // Belgenin içini açıp yazmaya başlıyoruz

                    // Başlık için Türkçe karakterleri destekleyen varsayılan font ayarı
                    BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA, "Cp1254", BaseFont.NOT_EMBEDDED);
                    iTextSharp.text.Font baslikFont = new iTextSharp.text.Font(bf, 16, iTextSharp.text.Font.BOLD);
                    iTextSharp.text.Font icerikFont = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.NORMAL);

                    // Başlığı PDF'e ekle
                    Paragraph baslik = new Paragraph("KUTUPHANE SISTEMI - " + tabControl1.SelectedTab.Text.ToUpper() + " RAPORU", baslikFont);
                    baslik.Alignment = Element.ALIGN_CENTER;
                    baslik.SpacingAfter = 20f; // Başlıktan sonra boşluk bırak
                    pdfDosya.Add(baslik);

                    // 3. Tablo (PdfPTable) oluşturma (Sütun sayısı DataGridView ile aynı olacak)
                    PdfPTable pdfTablo = new PdfPTable(aktifTablo.Columns.Count);
                    pdfTablo.WidthPercentage = 100; // Sayfanın %100'ünü kaplasın

                    // Sütun Başlıklarını (Header) aktarıyoruz
                    foreach (DataGridViewColumn sutun in aktifTablo.Columns)
                    {
                        PdfPCell hucre = new PdfPCell(new Phrase(sutun.HeaderText, new iTextSharp.text.Font(bf, 11, iTextSharp.text.Font.BOLD)));
                        hucre.BackgroundColor = new BaseColor(41, 128, 185); // Başlık arka planı mavi olsun
                        hucre.Padding = 5f; // Kenar boşluğu
                        pdfTablo.AddCell(hucre);
                    }

                    // Satırları (Verileri) aktarıyoruz
                    foreach (DataGridViewRow satir in aktifTablo.Rows)
                    {
                        foreach (DataGridViewCell hucre in satir.Cells)
                        {
                            string hucreVerisi = hucre.Value != null ? hucre.Value.ToString() : "";
                            PdfPCell pdfHucre = new PdfPCell(new Phrase(hucreVerisi, icerikFont));
                            pdfHucre.Padding = 4f;
                            pdfTablo.AddCell(pdfHucre);
                        }
                    }

                    // Oluşturduğumuz tabloyu PDF sayfasına ekliyoruz
                    pdfDosya.Add(pdfTablo);
                    
                    // PDF'i kapatıp işlemi bitiriyoruz
                    pdfDosya.Close();

                    MessageBox.Show("Rapor başarıyla PDF olarak kaydedildi!\n\nDosya Yolu: " + sfd.FileName, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("PDF dışa aktarılırken hata oluştu. Lütfen dosyanın başka bir programda açık olmadığından emin olun.\n\nHata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
