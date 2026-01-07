namespace SnakeandLadder;

class UC5_ExactWinning
{
    public static void Run()
    {
        int position = 0;
        int winningPosition = 100;
        Random random = new Random();
        while (position < winningPosition)
        {
            int dieRoll = random.Next(1, 7); 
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
    }
}
