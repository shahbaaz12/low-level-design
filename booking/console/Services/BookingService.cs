using BMS.Constants;
using BMS.Models.DbContext;
using BMS.Models.DTOs;
using BMS.Models.Reservations;
using BMS.Services.Contracts;
using System.Data.Common;
using System.Transactions;


namespace BMS.Services
{
    internal class BookingService : IBookingService
    {
        private readonly IUserService _userService;
        private readonly IShowService _showService;

        public BookingService()
        {
            _userService = new UserService();
            _showService = new ShowService();
        }
        public Booking CreateBooking(BookingRequestDTO request)
        {
            // Get the user
            var user = _userService.GetUserById(request.userId);

            // Get the show
            var show = _showService.GetShowById(request.showId);

       //     ------------START TRANSACTION-------- -
       //@Transactional(isolation = Isolation.SERIALIZABLE)
            //Get all the selected seats
            var selectedSeats = _showService.GetSeatReservationsByShowId(request.showId, request.seatIds);

            // Verify that the seats are available and calculate the total price

            var totalPrice = 0;
            foreach (var seat in selectedSeats)
            {
                if (seat.RESERVATION_STATUS != RESERVATION_STATUS.AVAILABLE)
                {
                    throw new Exception($"Seat {seat.Id} is already booked.");
                }
                // Mark the seat as booked
                seat.RESERVATION_STATUS = RESERVATION_STATUS.BOOKED;
                // Get the pricing for the seat category
                totalPrice += CalculateSeatPrice(show, seat);

            }

            // Reserve the seats (update their status in the database)
            _showService.UpdateSeatReservations(selectedSeats);
            //------------STOP TRANSACTION-------- -

           // Create the booking
           var booking = new Booking(show.Id, totalPrice, selectedSeats.Select(s => s.Id).ToList())
            {
                UserId = user.Id
            };
            booking.Id = 1;

            //Update the booking in the database
            InMemoryDbContext.Bookings.Add(booking);

            return booking;


        }

        private int CalculateSeatPrice(Show show, SeatReservation seat)
        {
            List<SeatPricing> seatPricing = _showService.GetShowPricings(show.Id);
            var category = _showService.GetSeatType(seat.SeatId);
            var pricing = seatPricing.FirstOrDefault(sp => sp.Category == category);

            return pricing != null ? pricing.Price : 0;
        }
    }
}
