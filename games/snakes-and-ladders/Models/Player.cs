using SnakeAndLadder.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakeAndLadder.Models
{
    public class Player
    {
        public string Name { get; set; }
        public int Position { get; set; }

        public Player(string name, int pos)
        {  
            Name = name;
            Position = pos; // Players start at position 0

        }

        public void MakeMove(int dice, Board board)
        {
            int roll = DiceUtil.RollDice(dice);
            int newPosition = Position + roll;

            if (newPosition > board.Size * board.Size)
            {
                // If the new position exceeds the board size, stay in the same position
                Console.WriteLine($"{Name} rolled a {roll} but cannot move beyond the board size. Staying at position {Position}.");
                return;
            }
            // Check if the new position has a snake or ladder
            if(board.BoardEntities.ContainsKey(newPosition))
            {
                var entity = board.BoardEntities[newPosition];
                if (entity is Snake snake)
                {
                    Console.WriteLine($"{Name} encountered a snake at position {newPosition}. Moving down to {snake.End}.");
                    Position = snake.End; // Move down to the end of the snake
                }
                else if (entity is Ladder ladder)
                {
                    Console.WriteLine($"{Name} encountered a ladder at position {newPosition}. Moving up to {ladder.End}.");
                    Position = ladder.End; // Move up to the end of the ladder
                }
            }
            else
            {
                Position = newPosition; // Move to the new position
            }
        }
    }
}
