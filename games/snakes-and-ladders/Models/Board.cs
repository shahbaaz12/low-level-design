using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakeAndLadder.Models
{
    public class Board
    {
        public int Size { get; set; }
        public Dictionary<int, BoardEntity> BoardEntities{ get; set; }

        public Board(int size, Dictionary<int, BoardEntity> bE)
        {
            this.Size = size;
            this.BoardEntities = bE;
        }
    }
}
