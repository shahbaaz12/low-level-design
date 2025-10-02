using BMS.Constants;
using BMS.Models.Media;
using BMS.Models.Reservations;
using BMS.Models.Structure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMS.Models.DbContext
{
    internal static class InMemoryDbContext
    {

        public static List<Region> Regions { get; set; } = new List<Region>();
        public static List<Theater> Theaters { get; set; } = new List<Theater>();

        public static List<Screen> Screens { get; set; } = new List<Screen>();
        public static List<Seat> Seats { get; set; } = new List<Seat>();
        public static List<User> Users { get; set; } = new List<User>();

        public static List<Movie> Movies { get; set; } = new List<Movie>();

        public static List<Show> Shows { get; set; } = new List<Show>();

        public static List<SeatReservation> Reservations { get; set; } = new List<SeatReservation>();

        public static List<SeatPricing> SeatPricings { get; set; } = new List<SeatPricing>();
        public static List<Booking> Bookings { get; set; } = new List<Booking>();


        public static void Seed()
        {
            #region Regions
            // Regions
            var region1 = new Region("Downtown");
            region1.Id = 1;

            var region2 = new Region("Uptown");
            region2.Id = 2;

            Regions.Add(region1);
            Regions.Add(region2);
            #endregion

            #region Theaters

            // Theaters

            var theater1 = new Theater("Theater A", region1.Id);
            theater1.Id = 1;
            var theater2 = new Theater("Theater B", region2.Id);
            theater2.Id = 2;

            Theaters.Add(theater1);
            Theaters.Add(theater2);
            #endregion

            #region Screens
            // Screens
            var screen1 = new Screen("Screen 1", theater1.Id);
            screen1.Id = 1;
            var screen2 = new Screen("Screen 2", theater1.Id);
            screen2.Id = 2;

            var screenA = new Screen("Screen A", theater2.Id);
            screenA.Id = 3;
            var screenB = new Screen("Screen B", theater2.Id);
            screenB.Id = 4;

            Screens.Add(screen1);
            Screens.Add(screen2);
            Screens.Add(screenA);
            Screens.Add(screenB);
            #endregion

            #region Seats

            // Seats
            var seat1 = new Seat(1, 1, SEAT_CATEGORY.REGULAR, screen1.Id);
            seat1.Id = 1;
            var seat2 = new Seat(1, 2, SEAT_CATEGORY.REGULAR, screen1.Id);
            seat2.Id = 2;
            var seat3 = new Seat(2, 1, SEAT_CATEGORY.PREMIUM, screen1.Id);
            seat3.Id = 3;
            var seat4 = new Seat(2, 2, SEAT_CATEGORY.VIP, screen1.Id);
            seat4.Id = 4;



            var seatA = new Seat(1, 1, SEAT_CATEGORY.REGULAR, screen2.Id);
            seatA.Id = 1;
            var seatB = new Seat(1, 2, SEAT_CATEGORY.REGULAR, screen2.Id);
            seatB.Id = 2;
            var seatC = new Seat(2, 1, SEAT_CATEGORY.PREMIUM, screen2.Id);
            seatC.Id = 3;
            var seatD = new Seat(2, 2, SEAT_CATEGORY.VIP, screen2.Id);
            seatD.Id = 4;


            Seats.Add(seat1);
            Seats.Add(seat2);
            Seats.Add(seat3);
            Seats.Add(seat4);

            Seats.Add(seatA);
            Seats.Add(seatB);
            Seats.Add(seatC);
            Seats.Add(seatD);
            #endregion

            #region Users

            // Users
            var user1 = new User("John", "john@mail.com");
            user1.Id = 1;
            var user2 = new User("Jane", "jane@mail.com");
            user2.Id = 2;

            Users.Add(user1);
            #endregion

            #region Movies
            // Movies
            var movie1 = new Movie("MovieA");
            movie1.Id = 1;

            Movies.Add(movie1);
            #endregion

            #region Shows
            // Shows
            var show1 = new Show(movie1.Id, screen1.Id);
            show1.Id = 1;
            Shows.Add(show1);
            #endregion

            #region Reservations
            // Reservations

            var reservation1 = new SeatReservation(show1.Id, seat1.Id);
            reservation1.Id = 1;
            var reservation2 = new SeatReservation(show1.Id, seat2.Id);
            reservation2.Id = 2;
            var reservation3 = new SeatReservation(show1.Id, seat3.Id);
            reservation3.Id = 3;
            var reservation4 = new SeatReservation(show1.Id, seat4.Id);
            reservation4.Id = 4;

            Reservations.Add(reservation1);
            Reservations.Add(reservation2);
            Reservations.Add(reservation3);
            Reservations.Add(reservation4);

            #endregion

            #region Seat Pricing
            // Seat Pricing

            var pricing1 = new SeatPricing(show1.Id, 100, SEAT_CATEGORY.REGULAR);
            var pricing2 = new SeatPricing(show1.Id, 300, SEAT_CATEGORY.PREMIUM);
            var pricing3 = new SeatPricing(show1.Id, 500, SEAT_CATEGORY.VIP); 

            SeatPricings.Add(pricing1);
            SeatPricings.Add(pricing2);
            SeatPricings.Add(pricing3);
            #endregion

        }

    }
}
