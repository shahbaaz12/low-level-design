using BMS.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMS.Models.Structure
{
    internal class Seat
    {
        public int Id { get; set; }
        public int Row { get; set; }
        public int Col { get; set; }

        public SEAT_CATEGORY CATEGORY { get; set; }

        public int ScreenId { get; set; } // Fk to Screens

        public Seat(int row, int col, SEAT_CATEGORY category, int screenId)
        {
            this.Row = row;
            this.Col = col;
            this.CATEGORY = category;
            this.ScreenId = screenId;
        }

    }
}
