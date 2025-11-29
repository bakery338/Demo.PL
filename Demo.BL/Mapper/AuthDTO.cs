using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BL.Mapper
{
    public class AuthDTO
    {
        public String Message { get; set; }
        public bool IsAuthenticated { get; set; }
        public String Token { get; set; }
    }
}
