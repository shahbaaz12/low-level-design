using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakeAndLadder.Models
{
    public class Ladder : BoardEntity
    {
        public Ladder(int start, int end) : base(start, end)
        {
        }
    }
}
