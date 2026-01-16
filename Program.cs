using Mission2Assignment;

internal class Program
{
    private static void Main(string[] args)
    {
        DiceRoller dr = new DiceRoller();

        System.Console.WriteLine("Welcome to the dice throwing simulator!" +
            "\nHow many dice rolls would you like to simulate?");
        
        string numRollsInput = System.Console.ReadLine();
        int numRolls = int.Parse(numRollsInput);

        // Call method to simulate rolls and get results array
        int[] results = dr.SimulateRolls(numRolls);

        // Print histogram
        System.Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
        System.Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
        System.Console.WriteLine("Total number of rolls = " + numRolls + "\n");

        // Print histogram for each sum (2-12)
        for (int i = 0; i < results.Length; i++)
        {
            int sum = i + 2; // sum ranges from 2 to 12
            int count = results[i];
            
            // Calculate percentage
            double percentage = (double)count / numRolls * 100;
            int asterisks = (int)percentage; // Each * = 1%

            // Print the sum and histogram
            System.Console.Write(sum + ": ");
            
            // Print asterisks
            for (int j = 0; j < asterisks; j++)
            {
                System.Console.Write("*");
            }
            
            System.Console.WriteLine();
        }
    }
}
