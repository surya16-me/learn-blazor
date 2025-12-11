using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace BlazorHttpClientServices.Models
{
    [Table("regencies")]
    public class Regency
    {
        [Key]
        [Column("id", TypeName = "char(4)")]
        [StringLength(4)]
        public string Id { get; set; }

        [Column("province_id", TypeName = "char(2)")]
        [Required]
        [StringLength(2)]
        public string ProvinceId { get; set; }

        [Column("name", TypeName = "varchar(255)")]
        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        [ForeignKey(nameof(ProvinceId))]
        public Province Province { get; set; }
    }
}