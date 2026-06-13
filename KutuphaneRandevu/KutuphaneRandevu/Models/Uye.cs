using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KutuphaneRandevu.Models
{
    // Veritabanındaki 'Uyeler' tablosunu temsil eden sınıf.
    [Table("Uyeler")]
    public class Uye
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UyeID { get; set; }

        [Required]
        [StringLength(50)]
        public string Ad { get; set; }

        [Required]
        [StringLength(50)]
        public string Soyad { get; set; }

        [StringLength(20)]
        public string Telefon { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(11)]
        public string TcKimlik { get; set; }

        public int Aktif { get; set; } // 1: Aktif, 0: Pasif (Soft Delete mantığı)

        // Bir üyenin birden fazla ödünç işlemi olabilir.
        public virtual ICollection<OduncIslem> OduncIslemleri { get; set; }

        public Uye()
        {
            OduncIslemleri = new HashSet<OduncIslem>();
            Aktif = 1; // Yeni eklenen üye varsayılan olarak Aktif (1) olsun.
        }
    }
}
