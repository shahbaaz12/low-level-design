using BMS.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMS.Models.Structure
{
    // It is the physical theater at a 
    // specific location.
    internal class Theater
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public THEATER_STATUS STATUS { get; set; }
        public int RegionId { get; set; } // Foreign key to Region



        public Theater(string name, int regionId)
        {
            this.Name = name;
            this.RegionId = regionId;
            STATUS = THEATER_STATUS.OPEN;
        }

        // Navigation property to access related region
        public Region Region { get; set; }
        public List<Screen> Screens { get; set; }

    }
}
