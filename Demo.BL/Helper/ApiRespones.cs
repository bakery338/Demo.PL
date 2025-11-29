using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BL.Helper
{
    public class ApiRespones<T>
    {
        public int Code { get; set; } 
        public string Status { get; set; }
        public T Result { get; set; }

    }
}
