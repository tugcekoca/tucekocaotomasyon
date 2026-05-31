using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tucekocaotomasyon
{
    [Table("Tablo_Rezervasyon")]
    internal class Rezervasyon
    {
        [Key]
        public int Rezervasyon_Id { get; set; }

        [Required]
        public int Musteri_Id { get; set; }

        [Required]
        public int Oda_Id { get; set; }

        [Required]
        public DateTime Giris_Tarihi { get; set; }

        [Required]
        public DateTime Cikis_Tarihi { get; set; }

        [Required]
        public decimal Toplam_Tutar { get; set; }

        [Required]
        [MaxLength(50)]
        public string RezervasyonDurumu { get; set; }

        [ForeignKey("Musteri_Id")]
        public virtual Musteri Musteri { get; set; }

        [ForeignKey("Oda_Id")]
        public virtual Oda Oda { get; set; }
    }
}