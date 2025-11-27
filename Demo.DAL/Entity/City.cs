using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Entity
{
    public class City : BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CounteryId { get; set; }
        public Countery? Countery { get; set; }
    }
}
