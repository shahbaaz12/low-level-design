using SnakeAndLadder.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakeAndLadder.Factory
{
    public class BoardBuilder
    {
        private Dictionary<int, BoardEntity> boardEntities = new Dictionary<int, BoardEntity>();
        private int size;

        private int entityCount;

        public BoardBuilder Create()
        {
            return new BoardBuilder();
        }

        public BoardBuilder AddBoardSize(int size)
        {
            this.size = size;
            return this;
        }

        /*Edge cases to cover:
        1. The start and end positions for ladders and snakes should not overlap.
        2. The start position of a snake should always be greater than its end position.
        3. The start position of a ladder should always be less than its end position.
        4. The start and end positions should be within the bounds of the board size.
        5. The number of ladders and snakes should not exceed the board size.
        6. The start index of a snake and the end index of a ladder should not be the same.
        7. The End index of a snake should not be the same as the Start index of a ladder.
        8. The board size must be greater than zero.
        9. The board should not contain duplicate entities at the same position.
        10. There should not be a snake at the start or end of the board.
        11. There should not be a  ladder at the start or end of the board.

        */
        public BoardBuilder GenerateEntities()
        {
            if(size == 0) throw new ArgumentException("Board size must be greater than zero.");
            int count = this.size;
            while (size > 0)
            {
                var start = GetRandom();
                var end = GetRandom(start + 1);
                var ladder = new Ladder(start, end );
                boardEntities.Add(start, ladder);

                end = GetRandom();
                start = GetRandom(end + 1);
                var snake = new Snake(start, end );

                boardEntities.Add(end, snake);

                size--;
            }
            return this;
        }

        public Board Build()
        {
             return new Board(size, boardEntities);
        }

        private int GetRandom(int start = 2)
        {
            Random random = new Random();
            return random.Next(start, size * size );
        }
    }
}
