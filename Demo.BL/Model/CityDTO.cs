using Demo.DAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BL.Model
{
    public class CityDTO:BaseEntityDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CounteryId { get; set; }
        public Countery? Countery { get; set; }
    }
}
