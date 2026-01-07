namespace SnakeandLadder;

class UC6_DiceCount
{
    public static void Run()
    {
        int position = 0;
        int winningPosition = 100;
        int dieRollCount = 0; 
        Random random = new Random();
        while (position < winningPosition)
        {
            int dieRoll = random.Next(1, 7); 
            dieRollCount++; 
            Console.WriteLine($"Rolled: {dieRoll}");
            if (position + dieRoll <= winningPosition)
            {
                position += dieRoll;
                Console.WriteLine($"Moved to position: {position}");
            }
            else
            {
                Console.WriteLine("Roll exceeds winning position. Stay at current position.");
            }
        }
        Console.WriteLine("Congratulations! You've reached the winning position!");
        Console.WriteLine($"Total number of die rolls: {dieRollCount}");
    }
}