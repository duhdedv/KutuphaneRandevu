using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KutuphaneRandevu.Models
{
    // Veritabanındaki 'OduncIslemleri' tablosunu temsil eden sınıf.
    [Table("OduncIslemleri")]
    public class OduncIslem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IslemID { get; set; }

        public int KitapID { get; set; }
        
        public int UyeID { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime OduncTarihi { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime IadeTarihiPlan { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? IadeTarihiGercek { get; set; } // Nullable, henüz iade edilmemiş olabilir.

        [StringLength(20)]
        public string Durum { get; set; }

        // Navigation Properties (İlişkiler)
        // Entity Framework, bu ID'lere bakarak Kitap ve Uye nesnelerini otomatik olarak bulup getirir.
        [ForeignKey("KitapID")]
        public virtual Kitap Kitap { get; set; }

        [ForeignKey("UyeID")]
        public virtual Uye Uye { get; set; }
    }
}
