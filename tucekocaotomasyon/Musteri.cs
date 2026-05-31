using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace tucekocaotomasyon
{
    [Table("Tablo_Musteri")]
    internal class Musteri
    {
        [Key]
        public int Musteri_Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Musteri_Ad { get; set; }

        [Required]
        [MaxLength(50)]
        public string Musteri_Soyad { get; set; }

        [Required]
        [MaxLength(50)]
        public string Musteri_Telefon { get; set; }

        [Required]
        [MaxLength(50)]
        public string Musteri_Eposta { get; set; }

        [Required]
        [MaxLength(50)]
        public string Musteri_Tc { get; set; }

        public virtual ICollection<Rezervasyon> Rezervasyonlar { get; set; }
    }
}