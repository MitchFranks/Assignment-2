using System;
using Assignment2;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the dice throwing simulator!");
        Console.Write("How many dice rolls would you like to simulate? ");

        int rollNumber;
        while (!int.TryParse(Console.ReadLine(), out rollNumber) || rollNumber <= 0)
        {
            Console.Write("Please enter a positive whole number: ");
        }

        RollDice roller = new RollDice(); //if it was "public static int[]" then I wouldnt need to make an object see line 9 of the other class, but since there is no static I must make an object in order to call a method in another class.
        int[] counts = roller.SimulateRolls(rollNumber);

        Console.WriteLine();
        Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
        Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
        Console.WriteLine($"Total number of rolls = {rollNumber}.");
        Console.WriteLine();

        for (int total = 2; total <= 12; total++)
        {
            int countForTotal = counts[total - 2];

            // percentage for this total
            double percent = (countForTotal / (double)rollNumber) * 100.0;

            // stars: 1 star per 1% (rounded to nearest whole)
            int stars = (int)Math.Round(percent);

            Console.WriteLine($"{total}: {new string('*', stars)}");
        }

        Console.WriteLine();
        Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
    }
}
