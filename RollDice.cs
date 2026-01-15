using System;

namespace Assignment2
{
    internal class RollDice
    {
        // Returns counts for totals 2..12.
        // Index 0 -> total 2, index 10 -> total 12
        public int[] SimulateRolls(int rollNumber) //if it was "public static int[]" then I wouldnt need to make an object see line 17 of the other class, but since there is no static I must make an object in order to call a method in another class.
        {
            int[] counts = new int[11]; // 2..12 inclusive = 11 outcomes
            Random rand = new Random();

            for (int i = 0; i < rollNumber; i++)
            {
                int die1 = rand.Next(1, 7); // 1-6
                int die2 = rand.Next(1, 7); // 1-6
                int total = die1 + die2;    // 2-12

                counts[total - 2]++;        // map 2..12 to 0..10
            }

            return counts;
        }
    }
}