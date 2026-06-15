using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using KutuphaneRandevu.Models;

namespace KutuphaneRandevu
{
    public partial class frmOduncIade : Form
    {
        public frmOduncIade()
        {
            InitializeComponent();
        }

        private void frmOduncIade_Load(object sender, EventArgs e)
        {
            AktifUyeleriYukle();
            MusaitKitaplariYukle();
            dtpOduncTarihi.Value = DateTime.Now;
            dtpIadeTarihiPlan.Value = DateTime.Now.AddDays(15);
        }

        // Comboboxlara aktif üyeleri doldurur
        private void AktifUyeleriYukle()
        {
            try
            {
                using (KutuphaneContext context = new KutuphaneContext())
                {
                    // Sadece aktif üyeleri getir ve Ad Soyad'ı birleştirerek yeni bir nesne listesi (anonim tip) oluştur.
                    var uyeler = context.Uyeler
                                        .Where(u => u.Aktif == 1)
                                        .Select(u => new 
                                        { 
                                            u.UyeID, 
                                            AdSoyad = u.Ad + " " + u.Soyad 
                                        })
                                        .ToList();

                    cmbOduncUye.DataSource = uyeler;
                    cmbOduncUye.DisplayMember = "AdSoyad"; // Ekranda görünecek olan
                    cmbOduncUye.ValueMember = "UyeID";     // Arka planda tutulacak değer
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Üyeler yüklenirken hata: " + ex.Message);
            }
        }

        private void MusaitKitaplariYukle()
        {
            try
            {
                using (KutuphaneContext context = new KutuphaneContext())
                {
                    // Sadece stokta bulunan (AdetMusait > 0) kitapları getir
                    var kitaplar = context.Kitaplar
                                          .Where(k => k.AdetMusait > 0)
                                          .Select(k => new 
                                          { 
                                              k.KitapID, 
                                              k.KitapAdi 
                                          })
                                          .ToList();

                    cmbOduncKitap.DataSource = kitaplar;
                    cmbOduncKitap.DisplayMember = "KitapAdi";
                    cmbOduncKitap.ValueMember = "KitapID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitaplar yüklenirken hata: " + ex.Message);
            }
        }

        // Ödünç Ver butonuna tıklanınca çalışır
        private void btnOduncVer_Click(object sender, EventArgs e)
        {
            // Kullanıcı ComboBox'lardan üye ve kitap seçti mi diye kontrol ediyoruz.
            if (cmbOduncUye.SelectedValue == null || cmbOduncKitap.SelectedValue == null)
            {
                MessageBox.Show("Lütfen Üye ve Kitap seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Seçilen üyenin ve kitabın ID numaralarını (arkaplanda tutulan value) değişkenlere alıyoruz.
            int uyeId = (int)cmbOduncUye.SelectedValue;
            int kitapId = (int)cmbOduncKitap.SelectedValue;

            try
            {
                using (KutuphaneContext context = new KutuphaneContext())
                {
                    // 1. KONTROL: Üyede aynı kitap şu an ödünçte mi kontrolü (Aynı kitabı iki kez almasını engelle)
                    bool bendeVarMi = context.OduncIslemleri
                                             .Any(o => o.UyeID == uyeId && o.KitapID == kitapId && o.IadeTarihiGercek == null);

                    if (bendeVarMi)
                    {
                        MessageBox.Show("Bu kitap zaten bu üyede ödünçte bulunmaktadır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Entity Framework'te tüm değişiklikler (Ekleme, Güncelleme vs.) hafızada toplanır ve 
                    // tek bir SaveChanges() metoduyla SQL Server'a gönderilir.
                    // EF, bu işlemleri otomatik olarak bir "Transaction" içine alır, yani biri bile hata verirse hepsi geri alınır (Rollback).

                    // 1nci İŞLEM: OduncIslem nesnesi oluşturup ekle
                    OduncIslem yeniOdunc = new OduncIslem
                    {
                        KitapID = kitapId,
                        UyeID = uyeId,
                        OduncTarihi = dtpOduncTarihi.Value,
                        IadeTarihiPlan = dtpIadeTarihiPlan.Value,
                        Durum = "Oduncte"
                    };
                    context.OduncIslemleri.Add(yeniOdunc);

                    // 2nci İŞLEM: Kitabın kütüphanedeki müsait adedini 1 azalt
                    Kitap secilenKitap = context.Kitaplar.FirstOrDefault(k => k.KitapID == kitapId);
                    if (secilenKitap != null)
                    {
                        secilenKitap.AdetMusait -= 1;
                    }

                    // Her iki işlemi de tek seferde ve güvenli (Transaction) olarak veritabanına kaydet.
                    context.SaveChanges();
                    
                    MessageBox.Show("Ödünç verme işlemi başarıyla tamamlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MusaitKitaplariYukle(); // Combobox'taki kitap listesini güncelle
                    OduncListesiniGetir();  // Tabloyu güncelle
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem sırasında hata oluştu: " + ex.Message);
            }
        }

        // İade sekmesinde üye değiştiğinde, o üyenin üzerindeki ödünç kitapları listeler
        private void cmbIadeUye_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbIadeUye.SelectedValue != null && cmbIadeUye.SelectedValue is int)
            {
                OduncListesiniGetir();
            }
        }

        private void OduncListesiniGetir(string arama = "")
        {
            try
            {
                using (KutuphaneContext context = new KutuphaneContext())
                {
                    // Entity Framework'ün ilişkisel yapısı (Navigation Properties) sayesinde
                    // JOIN yazmadan Kitap ve Uye tablolarındaki verilere ulaşabiliyoruz.
                    var sorgu = context.OduncIslemleri
                                       .Where(o => o.IadeTarihiGercek == null); // Sadece henüz iade edilmemiş olanlar

                    if (!string.IsNullOrEmpty(arama))
                    {
                        // Sadece iade edilmemiş olanlarda Kitap Adı veya Üye Adında arama yapıyoruz.
                        sorgu = sorgu.Where(o => o.Kitap.KitapAdi.Contains(arama) || 
                                                 o.Uye.Ad.Contains(arama) || 
                                                 o.Uye.Soyad.Contains(arama));
                    }

                    // Sonuçları isimsiz (anonim) bir tipe aktararak DataGridView'de güzel görünmesini sağlıyoruz.
                    var liste = sorgu.Select(o => new
                    {
                        o.IslemID,
                        o.KitapID,
                        o.Kitap.KitapAdi,
                        UyeAdSoyad = o.Uye.Ad + " " + o.Uye.Soyad,
                        o.OduncTarihi,
                        o.IadeTarihiPlan,
                        o.Durum
                    }).ToList();

                    dgvIadeListe.DataSource = liste;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste hatası: " + ex.Message);
            }
        }

        private void btnIadeAl_Click(object sender, EventArgs e)
        {
            if (dgvIadeListe.CurrentRow == null)
            {
                MessageBox.Show("Lütfen tablodan iade edilecek işlemi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (KutuphaneContext context = new KutuphaneContext())
                {
                    int islemId = Convert.ToInt32(dgvIadeListe.CurrentRow.Cells["IslemID"].Value);
                    int kitapId = Convert.ToInt32(dgvIadeListe.CurrentRow.Cells["KitapID"].Value);

                    // İade edilecek işlemi buluyoruz.
                    OduncIslem islem = context.OduncIslemleri.FirstOrDefault(o => o.IslemID == islemId);
                    
                    if (islem != null)
                    {
                        // 1. İşlemi güncelliyoruz: İadeTarihiGercek'e bugünün tarihini atıyoruz ve durumu değiştiriyoruz.
                        islem.IadeTarihiGercek = DateTime.Now;
                        islem.Durum = "Iade Edildi";

                        // 2. Kitabın Müsait adedini 1 artırıyoruz (Çünkü kitap geri geldi).
                        Kitap iadeEdilenKitap = context.Kitaplar.FirstOrDefault(k => k.KitapID == kitapId);
                        if (iadeEdilenKitap != null)
                        {
                            iadeEdilenKitap.AdetMusait += 1;
                        }

                        // EF her ikisini de güvenle tek transaction'da (SaveChanges) veritabanına uygular.
                        context.SaveChanges();

                        MessageBox.Show("İade işlemi başarıyla tamamlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        // Tabloları temizle ve yenile
                        OduncListesiniGetir();
                        MusaitKitaplariYukle();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İade sırasında hata: " + ex.Message);
            }
        }
    }
}
