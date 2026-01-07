namespace SnakeandLadder;

class UC2_DieRoll
{
    public static void Run()
    {
        Random random = new Random();
        int dieRoll = random.Next(1, 7);
        Console.WriteLine("Die Roll: " + dieRoll);

    }
}