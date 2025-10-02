using BMS.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMS.Models.Reservations
{
    //It is pricing for a specific seat type for a specific show
    internal class SeatPricing
    {
        public int Id { get; set; }

        public int ShowId { get; set; } //fk to Show    

        public int Price { get; set; }
        public SEAT_CATEGORY Category { get; set; }

        public SeatPricing(int showId, int price, SEAT_CATEGORY category)
        {
            this.ShowId = showId;
            this.Price= price;
            this.Category = category; 
        }
    }
}
