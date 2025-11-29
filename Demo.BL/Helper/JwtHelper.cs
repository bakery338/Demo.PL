using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BL.Helper
{
    public class JwtHelper
    {
        public string? Key { get; set; }    
        public string? Issuer { get; set; }
        public string? Audience { get; set; }
        public double? DurationInMinutes { get; set; }
    }
}
