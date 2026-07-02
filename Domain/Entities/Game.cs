using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Game :BaseEntity
    {
        public string Name { get; set; }
        public int Rating { get; set; }
        public double Price { get; set; }
        public DateTime ReleaseDate { get; set; }

    }
}

