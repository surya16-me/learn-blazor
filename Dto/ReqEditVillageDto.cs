using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace BlazorHttpClientServices.Dto
{
    public class ReqEditVillageDto
    {
        [Required(ErrorMessage = "village_id cannot be empty")]
        [MaxLength(10, ErrorMessage = "village_id maximum length is 10 characters")]
        [StringLength(10)]
        public string VillageId { get; set; } = string.Empty;

        [Required(ErrorMessage = "village name cannot be empty")]
        [MaxLength(255, ErrorMessage = "village name maximum length is 255 characters")]
        [StringLength(255)]
        public string VillageName { get; set; } = string.Empty;

        [Required(ErrorMessage = "district_id cannot be empty")]
        [MaxLength(7, ErrorMessage = "district_id maximum length is 7 characters")]
        [StringLength(7)]
        public string DistrictId { get; set; } = string.Empty;
    }
}