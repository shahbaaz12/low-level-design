using BMS.Constants;
using BMS.Models.DbContext;
using BMS.Models.Reservations;
using BMS.Models.Structure;
using BMS.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMS.Services
{
    internal class ShowService : IShowService
    {

        public Show GetShowById(int showId)
        {
            return InMemoryDbContext.Shows.Where(s => s.Id == showId).FirstOrDefault();
        }

        public List<SeatReservation> GetSeatReservationsByShowId(int showId, List<int> selectedSeatIds)
        {
            List<SeatReservation> seatReservation = new List<SeatReservation>();
            foreach (var seatId in selectedSeatIds)
            {
                seatReservation.Add( InMemoryDbContext.Reservations.Where(sr => sr.ShowId == showId && sr.SeatId == seatId).FirstOrDefault());
            }
            return seatReservation;
        }

        public List<SeatPricing> GetShowPricings(int id)
        {
            return InMemoryDbContext.SeatPricings.Where(sp => sp.ShowId == id).ToList();    
        }

        public SEAT_CATEGORY GetSeatType(int seatId)
        {
            return InMemoryDbContext.Seats.Where(s => s.Id == seatId).FirstOrDefault().CATEGORY;
        }

        public void UpdateSeatReservations(List<SeatReservation> selectedSeats)
        {
            foreach (var item in selectedSeats)
            {
                InMemoryDbContext.Reservations.Where(sr => sr.Id == item.Id).FirstOrDefault().RESERVATION_STATUS = RESERVATION_STATUS.RESERVED;
            }
        }
    }
}
