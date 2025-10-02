using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMS.Models.Reservations
{
    // It is a movie
    // playing at a specific screen
    // at given time.
    // with X seat types
    // with Y SeatReservations
    internal class Show
    {
        public int Id { get; set; }
        public int MovieId { get; set; } // Fk to Movie
        public int ScreenId { get; set; } // Fk to Screen

        public DateTime ShowTime { get; set; }

        public Show(int movieId, int screenId)
        {
            this.MovieId = movieId;
            this.ScreenId = screenId;
            this.ShowTime = DateTime.Now;
        }

        // Navigation properties
        public List<SeatReservation> SeatReservations { get; set; }
        public List<SeatPricing> SeatPricing { get; set; }

    }
}
