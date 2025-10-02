using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMS.Models.Media
{
    internal class Movie
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Movie(string name)
        {
            this.Name = name;

        }
    }
}
