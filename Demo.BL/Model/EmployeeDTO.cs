using Demo.DAL.Entity;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BL.Model
{
    public class EmployeeDTO:BaseEntityDTO
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public decimal Salary { get; set; }
        public string Email { get; set; }
        public string? Addres { get; set; } 
        public string? Mobail { get; set; }
        public string? ImageName { get; set; }
        public IFormFile? Image { get; set; }
        public IFormFile? CV { get; set; }
        public string? CVName { get; set; }
        public DateTime? HireDate { get; set; }

        public int? DepartmentId { get; set; }
        public int? DistractId { get; set; }
        //public Department? Department { get; set; }
        public string? DepartmentName { get; set; }

        public string? DepartmentCode { get; set; }
        public Distract? Distract { get; set; }

   

    }
}
