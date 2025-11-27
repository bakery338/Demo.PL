using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Entity
{
    [Table("Employees")]
    public class Employee:BaseEntity
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public decimal Salary { get; set; }
        public string Email { get; set; }
        public string? Addres { get; set; }
        public string? Mobail { get; set; }

        public DateTime? HireDate { get; set; }
        public string? ImageName { get; set; }
        public string? CVName { get; set; }
        public int? DepartmentId {  get; set; }  
        public Department? Department { get; set; }

        public int? DistractId { get; set; }

        public Distract? Distract { get; set; } 



    }
}
