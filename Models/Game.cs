using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakeAndLadder.Models
{
    public class Game
    {
        private bool isGameOver;

        public Board Board { get; set; }

        public Queue<Player> Players { get; set; }
        public Queue<Player> Winner { get; set; }

        public int  Dice { get; set; }

        public bool IsGameOver { get { return Players.Count == 1; } set => isGameOver = value; }

        public void PrintWinners()
        {
            foreach (var player in Players)
            {
                Console.WriteLine($"Winner: {player.Name} with position {player.Position}");
            }
        }

        public void PlayTurn()
        {
            //Get the current player
            var curr = Players.Dequeue();
            // Make move
            curr.MakeMove(Dice, Board);
            // check if player has won
            if (curr.Position == this.Board.Size * this.Board.Size)
            {
                Winner.Enqueue(curr);            
                // If player has won, remove from queue and add to winners

            }
            else
            {
                Players.Enqueue(curr); // If player has not won, add back to the queue
            }
         }

        public void PrintBoard()
        {
            foreach (var item in this.Board.BoardEntities )
            {
                var type = item.Value.GetType().Name;
                var start = item.Value.Start;
                var end = item.Value.End;
                Console.WriteLine($"{type} from {start} to {end}");

            }
        }
    }
}
