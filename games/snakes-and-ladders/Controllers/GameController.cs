using SnakeAndLadder.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakeAndLadder.Controllers
{
    public class GameController
    {
        public Game CreateGame()
        {
            Console.WriteLine("Creating a new game...");
            var boardBuilder = new Factory.BoardBuilder()
                .Create()
                .AddBoardSize(10)
                .GenerateEntities();
            var p1 = new Player("Player 1", 1);
            var p2 = new Player("Player 2", 1);
            var players = new List<Player> { p1, p2 };
            var gameBuilder = new Factory.GameBuilder()
                .Create()
                .AddBoard(boardBuilder.Build())
                .AddPlayers(players)
                .AddDice(1);
            var game = gameBuilder.Build();
            return game;

        }

        public void PlayTurn(Game game)
        {
            game.PlayTurn();
        }

        public void PrintBoard(Game game)
        {
            game.PrintBoard();
        }

        public void printWinners(Game game)
        {
            game.PrintWinners();
        }
    }
}
