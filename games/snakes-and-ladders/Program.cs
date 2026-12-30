using SnakeAndLadder.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakeAndLadder
{
    public class Program
    {
        static void Main(string[] args)
        {
            var gc = new GameController();

            var game = gc.CreateGame();

            gc.PrintBoard(game);
            while (!game.IsGameOver)
            {
                gc.PlayTurn(game);
            }
            gc.printWinners(game);
        }
    }
}
