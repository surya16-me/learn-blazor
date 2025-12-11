using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BlazorHttpClientServices.Dto
{
    public class ResDistrictLookupDto
    {
        public string DistrictId { get; set; } = null!;
        public string DistrictName { get; set; } = null!;
        public string RegencyName { get; set; } = null!;
        public string ProvinceName { get; set; } = null!;

        public string DisplayName =>
            $"{DistrictName} – {RegencyName} – {ProvinceName}";
    }
}