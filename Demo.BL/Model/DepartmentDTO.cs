using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BL.Model
{
    public class DepartmentDTO:BaseEntityDTO
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="department name is requery"),MaxLength(300,ErrorMessage ="max length=300")]
        public string Name { get; set; }
        [Required(ErrorMessage = "department code is requery"), MaxLength(300, ErrorMessage = "max length=300")]

        public string Code { get; set; }
        public ICollection<EmployeeDTO>? Employees { get; set; }

    }
}
