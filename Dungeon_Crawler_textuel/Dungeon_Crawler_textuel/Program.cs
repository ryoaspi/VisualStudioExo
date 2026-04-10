
bool gameRunning = true;

while (gameRunning)
{
    ShowMenu();
    string input = Console.ReadLine();
    HandleInput(input);
}

void ShowMenu()
{
    Console.WriteLine("=== DUNGEON CRAWLER ===");
    Console.WriteLine("1 - Nouvelle partie");
    Console.WriteLine("2 - Quitter");
    int input = int.Parse(Console.ReadLine());

    if (input == 1)
    {
        Console.WriteLine("Comment vous appellez vous?");
    }
    if (input == 2)
    {
        Environment.Exit(0);
    }

}

void HandelInput(string input)
{

}

class Player
{
    public string Name;
    public int Health;
    public int Attack;

    public Player(string name)
    {
        Name = name;
        Health = 100;
        Attack = 10;
    }
}
