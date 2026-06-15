using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KutuphaneRandevu.Models
{
    // Veritabanındaki 'Kitaplar' tablosunu temsil eden sınıf.
    [Table("Kitaplar")]
    public class Kitap
    {
        // Primary Key (Birincil Anahtar) ve Otomatik artan (Identity) olduğunu belirtiriz.
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int KitapID { get; set; }

        [StringLength(20)]
        public string ISBN { get; set; }

        [Required]
        [StringLength(100)]
        public string KitapAdi { get; set; }

        [StringLength(100)]
        public string YazarAdi { get; set; }

        [StringLength(100)]
        public string YayineviAdi { get; set; }

        public int? YayinYili { get; set; } // Soru işareti (?), bu alanın boş (NULL) olabileceğini gösterir.

        [StringLength(50)]
        public string Kategori { get; set; }

        public int AdetMevcut { get; set; }
        public int AdetMusait { get; set; }

        // Bir kitabın birden fazla ödünç işlemi olabilir (Bire-Çok ilişki).
        public virtual ICollection<OduncIslem> OduncIslemleri { get; set; }

        // Sınıf oluşturulduğunda listeyi hazırla.
        public Kitap()
        {
            OduncIslemleri = new HashSet<OduncIslem>();
        }
    }
}
