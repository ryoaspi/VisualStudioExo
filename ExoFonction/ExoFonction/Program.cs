class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Start");
        Menu();


        string answer;
        string name;
        int old;
        string from;

        string Demande(string message)
        {
            Console.WriteLine($"{message}");
            return Console.ReadLine();

        }

        void Menu()
        {
            name = Demande("Comment vous appelez vous");
            old = Convert.ToInt32(Demande("Quel âge avez vous ?"));
            from = Demande("D'où venez vous ?");

            Console.WriteLine($"Bonjour {name}, tu as donc {old} et tu viens de {from}");
        }
    }
}

