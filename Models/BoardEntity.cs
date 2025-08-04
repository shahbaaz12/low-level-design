using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakeAndLadder.Models
{
    public abstract class BoardEntity
    {
        public int Start { get; set; }
        public int End { get; set; }

        protected BoardEntity(int start, int end)
        {
            this.Start = start;
            this.End = end;
        }
    }
}
