using System.Data.Entity;

namespace KutuphaneRandevu.Models
{
    // Veritabanı işlemlerini yürüttüğümüz "Context" (Bağlam) sınıfımız.
    // Entity Framework bu sınıfı kullanarak SQL sorgularını arka planda kendisi oluşturur.
    // Eski sistemdeki DBHelper'ın çok daha yetenekli ve modern halidir.
    public class KutuphaneContext : DbContext
    {
        // "KutuphaneContext" adını base (temel) sınıfa gönderiyoruz. 
        // App.config dosyasındaki <connectionStrings> içindeki adla (name="KutuphaneContext") eşleşerek bağlantıyı kurar.
        public KutuphaneContext() : base("name=KutuphaneContext")
        {
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // SQLite için Code-First veritabanı oluşturucu ayarlaması
            var sqliteConnectionInitializer = new SQLite.CodeFirst.SqliteCreateDatabaseIfNotExists<KutuphaneContext>(modelBuilder);
            Database.SetInitializer(sqliteConnectionInitializer);
            base.OnModelCreating(modelBuilder);
        }

        // Veritabanındaki tabloları temsil eden DbSet'ler. 
        // Kod içinde veritabanına sorgu atarken (Örn: context.Kitaplar.ToList()) bunları kullanacağız.
        public virtual DbSet<Kitap> Kitaplar { get; set; }
        public virtual DbSet<Uye> Uyeler { get; set; }
        public virtual DbSet<OduncIslem> OduncIslemleri { get; set; }
    }
}
