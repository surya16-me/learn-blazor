using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace BlazorHttpClientServices.Models
{
    [Table("districts")]
    public class District
    {
        [Key]
        [Column("id", TypeName = "char(7)")]
        [StringLength(7)]
        public string Id { get; set; }

        [Column("regency_id", TypeName = "char(4)")]
        [Required]
        [StringLength(4)]
        public string RegencyId { get; set; }

        [Column("name", TypeName = "varchar(255)")]
        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        [ForeignKey(nameof(RegencyId))]
        public Regency Regency { get; set; }
    }
}