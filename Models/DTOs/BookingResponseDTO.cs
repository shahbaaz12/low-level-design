using BMS.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMS.Models.DTOs
{
    internal class BookingResponseDTO
    {
        public int BookingId;
        public RESERVATION_STATUS Status;
        public List<int> BookedSeatIds;
        public int TotalPrice;
        public string paymentLink;
    }
}
