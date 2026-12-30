using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakeAndLadder.Service
{
    public class DiceUtil
    {
        private static readonly Random _random = new Random();
        /// <summary>
        /// Simulates rolling a dice and returns a random number between 1 and 6.
        /// </summary>
        /// <returns>A random integer between 1 and 6.</returns>
        public static int RollDice(int dice = 1)
        {
            dice = (6 * dice) + 1; // Adjust the dice value to the maximum number of sides
            return _random.Next(1, dice); // Generates a number between say   1 and 6
        }
    }
}
