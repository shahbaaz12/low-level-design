using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMS.Models.DTOs
{
    internal class BookingRequestDTO
    {
        public int userId;
        public int showId;
        public List<int> seatIds;
    }
}
