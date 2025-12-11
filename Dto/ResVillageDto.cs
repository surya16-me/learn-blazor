using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BlazorHttpClientServices.Dto
{
    public class ResVillageDto
    {
        public string? VillageId { get; set; }
        public string? VillageName { get; set; }
        public string? DistrictId { get; set; }
        public string? DistrictName { get; set; }
        public string? RegencyId { get; set; }
        public string? RegencyName { get; set; }
        public string? ProvinceId { get; set; }
        public string? ProvinceName { get; set; }
    }
}