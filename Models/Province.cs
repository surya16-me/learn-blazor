using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace BlazorHttpClientServices.Models
{
    [Table("provinces")]
    public class Province
    {
        [Key]
        [Column("id", TypeName = "char(2)")]
        [StringLength(2)]
        public string Id { get; set; }

        [Column("name", TypeName = "varchar(255)")]
        [Required]
        [StringLength(255)]
        public string Name { get; set; }
    }
}