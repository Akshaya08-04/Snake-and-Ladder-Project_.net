namespace SnakeandLadder;

class UC4_ReapeatTill100
{
    public static void Run()
    {
        Random random = new Random();
        int playerPosition = 0;
        Console.WriteLine("Player Position at beginning: " + playerPosition);
        while (playerPosition < 100)
        {
            int dieRoll = random.Next(1, 7);
            int option = random.Next(0, 3); 
            if (option == 0)
            {
                Console.WriteLine("No Play. Player stays at position: " + playerPosition);
            }
            else if (option == 1)
            {
                playerPosition += dieRoll;
                if (playerPosition > 100)
                {
                    playerPosition -= dieRoll; 
                }
                Console.WriteLine("Ladder! Player moves to position: " + playerPosition);
            }
            else
            {
                playerPosition -= dieRoll;
                if (playerPosition < 0)
                {
                    playerPosition = 0; 
                }
                Console.WriteLine("Snake! Player moves to position: " + playerPosition);
            }
        }
        Console.WriteLine("Player reached position 100 and wins the game!");
    }
}
