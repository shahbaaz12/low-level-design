using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMS.Models.Structure
{
    //It is the physical screen within a theater where movies are shown.
    internal class Screen
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int TheaterId { get; set; } // Foreign key to Theater


        public Screen(string name, int theaterId)
        {
            this.Name = name;
            this.TheaterId = theaterId;
        }

        // Navigation property to Seats

        public List<Seat> Seats { get; set; }

    }
}
