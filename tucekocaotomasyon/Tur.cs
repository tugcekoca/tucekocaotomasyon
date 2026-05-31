using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tucekocaotomasyon
{
    [Table("Tablo_OdaTuru")]
    internal class Tur
    {
        [Key]
        public int Tur_Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Tur_Ad { get; set; }

        [Required]
        public int Tur_Kapasite { get; set; }

        [Required]
        public decimal Tur_Gunlukucret { get; set; }

        public virtual ICollection<Oda> Odalar { get; set; }
    }
}