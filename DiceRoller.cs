using System;
using System.Collections.Generic;
using System.Text;

namespace Mission2Assignment
{
    internal class DiceRoller
    {
        //Constructor
        public DiceRoller()
        {
        }

        // Method that simulates dice rolls and returns array
        // Array indices: 0 = sum of 2, 1 = sum of 3, ..., 10 = sum of 12
        public int[] SimulateRolls(int numRolls)
        {
            // Array to track counts: index 0 = sum 2, index 1 = sum 3, ..., index 10 = sum 12
            int[] results = new int[11];
            Random random = new Random();

            // Simulate rolling two 6-sided dice
            for (int i = 0; i < numRolls; i++)
            {
                // Roll first die (1-6)
                int die1 = random.Next(1, 7);
                // Roll second die (1-6)
                int die2 = random.Next(1, 7);
                // Sum of the two dice (2-12)
                int sum = die1 + die2;
                
                // Increment count for this sum
                // sum 2 -> index 0, sum 3 -> index 1, ..., sum 12 -> index 10
                results[sum - 2]++;
            }

            return results;
        }
    }
}
