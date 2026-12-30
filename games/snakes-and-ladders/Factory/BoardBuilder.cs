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


        public BoardBuilder Create()
        {
            return new BoardBuilder();
        }

        public BoardBuilder AddBoardSize(int size)
        {
            this.size = size;
            return this;
        }

        public BoardBuilder GenerateEntities()
        {
            if (size < 3) throw new InvalidOperationException("Board needs at least three rows.");

            // Each jump has two distinct endpoints. Keep the start and finish clear.
            int[] squares = Enumerable.Range(2, size * size - 2).ToArray();
            Random.Shared.Shuffle(squares);
            boardEntities.Clear();
            int pairs = Math.Min(size, squares.Length / 4);
            for (int i = 0; i < pairs * 4; i += 4)
            {
                int bottom = Math.Min(squares[i], squares[i + 1]);
                int top = Math.Max(squares[i], squares[i + 1]);
                boardEntities.Add(bottom, new Ladder(bottom, top));

                int head = Math.Max(squares[i + 2], squares[i + 3]);
                int tail = Math.Min(squares[i + 2], squares[i + 3]);
                boardEntities.Add(head, new Snake(head, tail));
            }
            return this;
        }

        public Board Build() => new Board(size, boardEntities);
    }
}
