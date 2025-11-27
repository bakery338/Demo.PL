using Demo.DAL.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Seed
{
    public class DbInitiazer
    {
        private readonly ModelBuilder modelBuilder;

        public DbInitiazer(ModelBuilder modelBuilder)
        {
            this.modelBuilder = modelBuilder;
        }

        public void Seed()
       {
            //modelBuilder.Entity<Department>().ToTable("Departments")
            //.HasData(
            //  new Department { Id = 1, Name = "It", Code = "IT-100", IsActive = true }

            //    );

            modelBuilder.Entity<Employee>()
                .HasKey(e=>new { e.Id});
        }











        
    }
}
