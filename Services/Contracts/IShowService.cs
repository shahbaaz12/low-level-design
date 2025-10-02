using BMS.Constants;
using BMS.Models.Reservations;

namespace BMS.Services.Contracts
{
    internal interface IShowService
    {
        public Show GetShowById(int showId);

        public List<SeatReservation> GetSeatReservationsByShowId(int showId, List<int> selectedSeatIds);
        List<SeatPricing> GetShowPricings(int id);
        SEAT_CATEGORY GetSeatType(int seatId);
        void UpdateSeatReservations(List<SeatReservation> selectedSeats);
    }
}
