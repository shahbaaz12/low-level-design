using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMS.Models.Structure
{
    //It is the physical location where the theater is situated.
    internal class Region
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Region(  string name)
        { 
            this.Name = name;   
        }

        //Navigation property to access related theaters
        public virtual List<Theater> Theaters { get; set; }
    }
}
