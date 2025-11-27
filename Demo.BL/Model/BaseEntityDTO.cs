using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BL.Model
{
    public class BaseEntityDTO
    {
        public BaseEntityDTO()
        {
            IsActive = true;
            CreatedOn = DateTime.Now;
            UpdateFlag = 0;
        }
        public bool? IsActive { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string? CreatedBy { get; set; }

        public byte? UpdateFlag { get; set; }
    }
}
