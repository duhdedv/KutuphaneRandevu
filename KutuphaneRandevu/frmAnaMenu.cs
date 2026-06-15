using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using KutuphaneRandevu.Models;

namespace KutuphaneRandevu
{
    public partial class frmAnaMenu : Form
    {
        public frmAnaMenu()
        {
            InitializeComponent();
        }

        private void frmAnaMenu_Load(object sender, EventArgs e)
        {
            OzetBilgileriGuncelle();
            GecikmeliIadeKontrolu();
        }

        // Veritabanından özet bilgileri (toplam kitap, üye vb.) Entity Framework ile çeker.
        public void OzetBilgileriGuncelle()
        {
            try
            {
                // Entity Framework Context nesnemizi using ile oluşturuyoruz. İşimiz bitince bellekten silinir.
                using (KutuphaneContext context = new KutuphaneContext())
                {
                    // 1. Toplam Kitap Sayısı: LINQ sorgusu ile Kitaplar tablosundaki AdetMevcut'ların toplamını alıyoruz.
                    // Eğer veritabanı boşsa Any() ile kontrol edip hata vermesini engelliyoruz.
                    int toplamKitap = context.Kitaplar.Any() ? context.Kitaplar.Sum(k => k.AdetMevcut) : 0;
                    lblToplamKitap.Text = toplamKitap.ToString();

                    // 2. Aktif Üye Sayısı: Uyeler tablosunda (Where komutuyla) Aktif == 1 olanları sayıyoruz (Count).
                    int aktifUye = context.Uyeler.Count(u => u.Aktif == 1);
                    lblAktifUye.Text = aktifUye.ToString();

                    // 3. Bugün İade Bekleyenler: Henüz iade edilmemiş (IadeTarihiGercek == null) 
                    // VE planlanan iade tarihi bugüne eşit veya küçük olanlar.
                    DateTime bugun = DateTime.Now.Date; // Saati sıfırlayıp sadece bugünün tarihini alıyoruz.
                    
                    // LINQ Where sorgusu ile klasik SQL yazmadan verileri süzüyoruz.
                    // Entity Framework (LINQ to Entities) Date propertysini anlamakta bazen zorlanabilir, 
                    // o yüzden DbFunctions.TruncateTime veya direkt < DateTime.Today.AddDays(1) kullanmak daha sağlıklıdır.
                    DateTime yarin = bugun.AddDays(1);
                    int iadeBekleyen = context.OduncIslemleri
                                              .Count(o => o.IadeTarihiGercek == null && o.IadeTarihiPlan < yarin);
                    
                    lblIadeBekleyen.Text = iadeBekleyen.ToString();
                }
            }
            catch (Exception ex)
            {
                // İlk çalışmada veritabanı henüz oluşmamışsa program hata verip çökmesin diye try-catch içine alıyoruz.
                Console.WriteLine(ex.Message);
            }
        }

        // Gecikmiş (teslim tarihi geçmiş) kitapları EF ile kontrol edip uyarı paneli gösteren metod.
        private void GecikmeliIadeKontrolu()
        {
            try
            {
                using (KutuphaneContext context = new KutuphaneContext())
                {
                    DateTime bugun = DateTime.Now.Date;
                    
                    // LINQ ile: IadeTarihiGercek boş olan (iade edilmemiş) VE IadeTarihiPlan bugünden küçük olanları say.
                    int gecikenSayisi = context.OduncIslemleri.Count(o => o.IadeTarihiGercek == null && o.IadeTarihiPlan < bugun);

                    // Eğer geciken kitap varsa kırmızı paneli (pnlUyari) görünür (Visible = true) yap.
                    if (gecikenSayisi > 0)
                    {
                        pnlUyari.Visible = true;
                        lblUyari.Text = "DİKKAT: Gecikmiş " + gecikenSayisi + " adet iade işlemi bulunmaktadır!"; 
                    }
                    else
                    {
                        // Geciken yoksa paneli gizle (Visible = false).
                        pnlUyari.Visible = false;
                    }
                }
            }
            catch { } // Hata olursa hiçbir şey yapma
        }

        // Diğer formları (Kitaplar, Üyeler vb.) ayrı bir pencerede değil de, Ana Menünün ortasındaki Panelde (pnlContent) açmak için yardımcı metod (Single Page Application tarzı modern görünüm).
        private void FormGoster(Form frm)
        {
            // Paneldeki eski sayfaları (sadece Form olanları) temizle.
            foreach (Control c in pnlContent.Controls.OfType<Form>().ToList())
            {
                c.Dispose();
            }

            // Ana sayfa özet panellerini (Panel tipindekileri) gizle
            foreach (Control c in pnlContent.Controls.OfType<Panel>())
            {
                c.Visible = false;
            }
            
            // Gelen formu pencere değil de kontrol gibi davranması için ayarla (TopLevel = false).
            frm.TopLevel = false;
            // Formun üst çerçevesini kaldır ki panelle bütünleşik dursun.
            frm.FormBorderStyle = FormBorderStyle.None;
            // Formu panelin içine tam sığdır (Dock = Fill).
            frm.Dock = DockStyle.Fill;
            
            // Ayarlanan formu panele ekle ve görünür yap.
            pnlContent.Controls.Add(frm);
            frm.Show();
        }

        private void btnKitaplar_Click(object sender, EventArgs e)
        {
            FormGoster(new frmKitaplar());
        }

        private void btnUyeler_Click(object sender, EventArgs e)
        {
            FormGoster(new frmUyeler());
        }

        private void btnOduncIade_Click(object sender, EventArgs e)
        {
            FormGoster(new frmOduncIade());
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            FormGoster(new frmRaporlar());
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            // Sadece diğer formları temizle
            foreach (Control c in pnlContent.Controls.OfType<Form>().ToList())
            {
                c.Dispose();
            }

            // Ana sayfa özet panellerini tekrar görünür yap
            foreach (Control c in pnlContent.Controls.OfType<Panel>())
            {
                c.Visible = true;
            }

            OzetBilgileriGuncelle();
            GecikmeliIadeKontrolu();
        }
    }
}
