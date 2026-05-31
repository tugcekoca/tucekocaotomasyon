using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace tucekocaotomasyon
{
    [Table("Tablo_Oda")]
    internal class Oda
    {
        [Key]
        public int Oda_Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Oda_Numarasi { get; set; }

        [Required]
        public int Tur_Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string OdaKat_No { get; set; }

        [Required]
        [MaxLength(50)]
        public string Oda_Durum { get; set; }

        [ForeignKey("Tur_Id")]
        public virtual Tur Tur { get; set; }

        public virtual ICollection<Rezervasyon> Rezervasyonlar { get; set; }
    }
}