using BMS.Models.DTOs;
using BMS.Models.Reservations;


namespace BMS.Services.Contracts
{
    internal interface IBookingService
    {
        Booking CreateBooking(BookingRequestDTO request);
    }
}
