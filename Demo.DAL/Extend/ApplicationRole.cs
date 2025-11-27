

//using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Extend
{
    public class ApplicationRole:IdentityRole
    {
        public bool? IsActive { get; set; }
    }
}
