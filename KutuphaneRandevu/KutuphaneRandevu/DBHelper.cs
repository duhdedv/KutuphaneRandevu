using System;
using System.Data.SqlClient;

namespace KutuphaneRandevu
{
    // Veritabanı bağlantılarını yöneteceğimiz sınıf.
    // Bu sayede her formda tek tek bağlantı cümlesi yazmak zorunda kalmıyoruz.
    public static class DBHelper
    {
        // connStr: Veritabanına bağlanmak için gereken adres ve ayarları tutan metin (string).
        // (localdb)\MSSQLLocalDB: Bilgisayarda kurulu olan yerel SQL sunucusunun adı.
        // Database=KutuphaneDB: Bağlanacağımız veritabanının adı.
        // Integrated Security=True: Windows oturum açma bilgileriyle (şifresiz) güvenli giriş yap anlamına gelir.
        private static string connStr = @"Server=(localdb)\MSSQLLocalDB;Database=KutuphaneDB;Integrated Security=True;";

        // GetConnection: Bu metod her çağrıldığında yeni bir veritabanı bağlantısı (SqlConnection) oluşturur ve geri döndürür.
        public static SqlConnection GetConnection()
        {
            // connStr ayarlarını kullanarak yeni bir SqlConnection nesnesi oluştur ve gönder.
            return new SqlConnection(connStr);
        }
    }
}
