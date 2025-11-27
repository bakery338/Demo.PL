using Demo.DAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BL.Model
{
    public class DistractDTO:BaseEntityDTO
    {
        public int Id { get; set; }
        public string DistractName { get; set; }
        public int CityId { get; set; }
        public City? City { get; set; }
    }
}
