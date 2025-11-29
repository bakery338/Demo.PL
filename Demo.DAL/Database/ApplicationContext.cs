using Demo.DAL.Entity;
using Demo.DAL.Extend;
using Demo.DAL.Seed;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

//using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Database
{
    public partial class ApplicationContext :IdentityDbContext<ApplicationUser,ApplicationRole,string>
    {

        public ApplicationContext(DbContextOptions<ApplicationContext> ops) : base(ops) { }
       
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    base.OnConfiguring(optionsBuilder);
        //    optionsBuilder.UseSqlServer("Server=.; database=DemoDb; Integrated Security=True;TrustServerCertificate=True");

        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           // new DbInitiazer(modelBuilder).Seed();

            base.OnModelCreating(modelBuilder);

        }


    }

    public partial class ApplicationContext
    {
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Countery> Counteries { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Distract> Distracts { get; set; }
        public DbSet<Produect> Products { get; set; }


    }
}
