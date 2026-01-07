namespace SnakeandLadder;

class UC7_TwoPlayerGame
{
    public static void Run()
    {
        int player1Position = 0;
        int player2Position = 0;
        int winningPosition = 100;
        int dieRollCount = 0; 
        Random random = new Random();
        bool isPlayer1Turn = true; 
        while (player1Position < winningPosition && player2Position < winningPosition)
        {
            int dieRoll = random.Next(1, 7); 
            dieRollCount++; 
            Console.WriteLine($"Rolled: {dieRoll}");
            if (isPlayer1Turn)
            {
                if (player1Position + dieRoll <= winningPosition)
                {
                    player1Position += dieRoll;
                    Console.WriteLine($"Player 1 moved to position: {player1Position}");
                }
                else
                {
                    Console.WriteLine("Player 1's roll exceeds winning position. Stay at current position.");
                }
            }
            else
            {
                if (player2Position + dieRoll <= winningPosition)
                {
                    player2Position += dieRoll;
                    Console.WriteLine($"Player 2 moved to position: {player2Position}");
                }
                else
                {
                    Console.WriteLine("Player 2's roll exceeds winning position. Stay at current position.");
                }
            }
            isPlayer1Turn = !isPlayer1Turn; 
        }
        if (player1Position >= winningPosition)
        {
            Console.WriteLine("Congratulations! Player 1 has reached the winning position!");
        }
        else
        {
            Console.WriteLine("Congratulations! Player 2 has reached the winning position!");
        }
        Console.WriteLine($"Total number of die rolls: {dieRollCount}");
    }
}