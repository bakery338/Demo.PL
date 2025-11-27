using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Entity
{
    public class Distract : BaseEntity
    {
        public int Id { get; set; }
        public string? DistractName { get; set; }
        public int CityId { get; set; } 
        public City? City { get; set; }

    }
}
