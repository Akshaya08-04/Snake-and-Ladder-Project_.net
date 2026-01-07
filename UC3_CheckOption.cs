namespace SnakeandLadder;

class UC3_CheckOption
{
    public static void Run()
    {
        Random random = new Random();
        int option = random.Next(0, 3); 
        if (option == 0)
        {
            Console.WriteLine("No Play");
        }
        else if (option == 1)
        {
            Console.WriteLine("Ladder");
        }
        else
        {
            Console.WriteLine("Snake");
        }
    }
}