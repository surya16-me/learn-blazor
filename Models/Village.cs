using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace BlazorHttpClientServices.Models
{
    [Table("villages")]
    public class Village
    {
        [Key]
        [Column("id", TypeName = "char(10)")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "id cannot be empty")]
        [StringLength(10, ErrorMessage = "id maximum length is 10 characters")]
        public string Id { get; set; }

        [Column("district_id", TypeName = "char(7)")]
        [Required(ErrorMessage = "district_id cannot be empty")]
        [MaxLength(7, ErrorMessage = "district_id maximum length is 7 characters")]
        [StringLength(7)]
        public string DistrictId { get; set; }

        [Column("name", TypeName = "varchar(255)")]
        [Required(ErrorMessage = "name cannot be empty")]
        [MaxLength(15, ErrorMessage = "name maximum length is 15 characters")]
        [StringLength(255)]
        public string Name { get; set; }

        [ForeignKey(nameof(DistrictId))]
        public District District { get; set; }
    }
}