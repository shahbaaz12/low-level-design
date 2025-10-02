using BMS.Constants;
using BMS.Models.DTOs;
using BMS.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMS.Controllers
{
    internal class BookingController
    {
        private readonly IBookingService _bookingService;
        public BookingController()
        {
            _bookingService = new Services.BookingService();
        }

        public GlobalResponseDTO<BookingResponseDTO> CreateBooking(BookingRequestDTO bookingRequest)
        {
            var  response = new GlobalResponseDTO<BookingResponseDTO>();
            try
            {
                var booking = _bookingService.CreateBooking(bookingRequest);
                  response.data = new BookingResponseDTO
                {
                    BookedSeatIds = booking.SeatReservationIds,
                    TotalPrice = booking.Price,
                    Status = Constants.RESERVATION_STATUS.BOOKED
                };
                response.status = RESPONSE.SUCCESS;
             
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating booking: {ex.Message}");
                response.status = RESPONSE.BAD_REQUEST;
            }
            return response;
        }
    }
}
