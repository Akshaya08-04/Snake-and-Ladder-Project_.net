using System;

namespace SnakeandLadder
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("UC1: Snake and Ladder Game Started");
            UC1_SnakeandLadder.Run();

            Console.WriteLine("\nUC2: Die Roll");
            UC2_DieRoll.Run();

            Console.WriteLine("\nUC3: Check Option");
            UC3_CheckOption.Run();

            Console.WriteLine("\nUC4: Repeat till 100");
            UC4_ReapeatTill100.Run();

            Console.WriteLine("\nUC5: Exact Winning Position");
            UC5_ExactWinning.Run();

            Console.WriteLine("\nUC6: Dice Count");
            UC6_DiceCount.Run();

            Console.WriteLine("\nUC7: Two Player Game");
            UC7_TwoPlayerGame.Run();

            Console.WriteLine("\nAll Use Cases Executed Successfully!");
        }
    }
}
