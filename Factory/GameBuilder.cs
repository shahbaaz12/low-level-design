using SnakeAndLadder.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakeAndLadder.Factory
{
    internal class GameBuilder
    {
        private Board Board;

        private Queue<Player> Players;
 
        private int Dice;

        public GameBuilder Create()
        {
            return new GameBuilder();
        }

        public GameBuilder AddBoard(Board board)
        {
            this.Board = board;
            return this;
        }
        public GameBuilder AddPlayers(List<Player> players)
        {
            if (players == null || players.Count == 0)
            {
                throw new ArgumentException("Players list cannot be null or empty.");
            }
            this.Players = new Queue<Player>(players);
            return this;
        }

        public GameBuilder AddDice(int dice)
        {
            if (dice <= 0)
            {
                throw new ArgumentException("Dice value must be greater than zero.");
            }
            this.Dice = dice;
            return this;
        }

        public Game Build()
        {
            if (Board == null)
            {
                throw new InvalidOperationException("Board must be set before building the game.");
            }
            if (Players == null || Players.Count == 0)
            {
                throw new InvalidOperationException("Players must be set before building the game.");
            }
            if (Dice <= 0)
            {
                throw new InvalidOperationException("Dice value must be greater than zero.");
            }
            return new Game
            {
                Board = Board,
                Players = Players,
                Dice = Dice,
                Winner = new Queue<Player>()
            };
        }
    }
}
