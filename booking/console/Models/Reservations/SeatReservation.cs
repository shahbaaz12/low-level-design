using BMS.Constants;
using BMS.Models.Structure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMS.Models.Reservations
{
    // It is a seat 
    // for a specific show
    // with a specific seat type
    internal class SeatReservation
    {
        public int Id { get; set; }
        public int ShowId { get; set; } // fk to Show
        public int SeatId { get; set; } // fk to Seat
        public RESERVATION_STATUS RESERVATION_STATUS { get; set; }


        public SeatReservation(int showId, int seatId)
        {
            this.ShowId = showId;
            this.SeatId = seatId;
            this.RESERVATION_STATUS = RESERVATION_STATUS.AVAILABLE;
        }

        // Navigation properties
        public Seat Seat { get; set; }

    }
}
