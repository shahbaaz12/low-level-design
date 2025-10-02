using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMS.Models.Reservations
{
    // It is a booking for a specific show
    // with a list of seats (reservations)
    // by a specific user
    // and a total price.
    internal class Booking
    {
        public int Id { get; set; }
        public int ShowId { get; set; } // Fk to Show
        public int UserId { get; set; } // Fk to User
        public int Price { get; set; }

        public List<int> SeatReservationIds { get; set; }

        public Booking(int showId, int price, List<int> seatReservationIds)
        {
            this.ShowId = showId;
            this.Price = price;
            this.SeatReservationIds = seatReservationIds ?? new List<int>();

        }

    }
}
