using System;
using TicTacToe.Constants;
using TicTacToe.Controllers;
using TicTacToe.Models;

namespace TicTacToe.Models
{
    public class HumanPlayer : Player
    {
        public HumanPlayer(int id, string name, PLAYER_TYPES pt, Symbol sym) : base(id, name, pt, sym)
        {
        }

        private static int ReadCoordinate()
        {
            var input = Console.ReadLine() ?? throw new System.IO.EndOfStreamException("Expected a coordinate.");
            return int.TryParse(input, out int value) ? value : -1;
        }

        public override Move MakeMove(Board board)
        {
            Console.WriteLine($"Player {Name}, make your move:");

            Console.Write("Enter row (0-2): ");
            int row = ReadCoordinate();

            Console.Write("Enter column (0-2): ");
            int col = ReadCoordinate();

            var cell = new Cell(row, col, this.symbol);
            var move = new Move(cell, this);

            return move;
        }
    }
}