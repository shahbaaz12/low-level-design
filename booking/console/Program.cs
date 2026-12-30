using BMS.Models.DbContext;
using BMS.Models.Reservations;

namespace BMS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            InMemoryDbContext.Seed();
            Console.WriteLine("Ticket Booking");
            var controller = new Controllers.BookingController();

            // This method would typically accept parameters for booking creation
            // For demonstration, we'll use hardcoded values
            var bookingRequest = new Models.DTOs.BookingRequestDTO
            {
                userId = 1,
                showId = 1,
                seatIds = new List<int> { 1, 2, 3 }
            };
            var response = controller.CreateBooking(bookingRequest).data;

            Console.WriteLine($"Total Price: {response.TotalPrice}");
            Console.WriteLine($"Seats Booked: {string.Join(", ", response.BookedSeatIds)}");
            if (!Console.IsInputRedirected) Console.ReadKey();
        }
    }
}
