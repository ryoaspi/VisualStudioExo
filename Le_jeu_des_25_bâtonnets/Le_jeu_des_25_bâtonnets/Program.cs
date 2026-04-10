
Console.WriteLine("Jeu des 25 bâtonnets");
Console.WriteLine("Chaque joueur peut prendre 1, 2 ou 3 bâtonnets.");
Console.WriteLine("Celui qui prend le dernier perd.");
Console.WriteLine("Contre qui joues tu ? (Joueur/IA) ");
string adversaire = Console.ReadLine().ToLower(); 

int batonnets = 25;
int joueur = 1;

while (batonnets > 0)
{
    if (adversaire == "IA" || adversaire == "ia")
    {
        Console.WriteLine("Il y a " + batonnets + " bâtonnets");
        Console.WriteLine("Combien prends-tu ? ( 1 - 3) ");
        string saisie = Console.ReadLine();
        int choix;
        bool validation = true;
        if (!int.TryParse(saisie, out choix) || choix > 3 || choix < 0 || choix > batonnets)
        {
            validation = false;
        }
        while (!validation)
        {
            Console.WriteLine("Choix invalide");
            Console.WriteLine("Combien prends-tu ? ( 1 - 3) ");
            saisie = Console.ReadLine();
            validation = true;
            if (!int.TryParse(saisie, out choix) || choix > 3 || choix < 0 || choix > batonnets)
            {
                validation = false;
            }

        }

        batonnets -= choix;

        Console.WriteLine("Il y a " + batonnets + " bâtonnets");

        if (batonnets <= 0)
        {
            Console.WriteLine("Tu as pris le dernier bâtonnets. Tu as Perdu");
            Console.WriteLine("Veux-tu recommencer ?");
            bool restart = Console.ReadLine() == "Oui";
            if (restart) batonnets = 25;
        }

        Affichage(batonnets);

        int iaChoix = (batonnets - 1) % 4;
        if (iaChoix == 0) iaChoix = 1;
        batonnets -= iaChoix;

        Console.WriteLine("Il y a " + batonnets + " bâtonnets");

        if (batonnets <= 0)
        {
            Console.WriteLine("L'ordinateur à pris le dernier bâtonnets. Vous avez gagné.");
            Console.WriteLine("Veux-tu recommencer ?");
            bool restart = Console.ReadLine() == "Oui";
            if (restart) batonnets = 25;

        }
    }

    if (adversaire == "Joueur" || adversaire == "joueur")
    {
        Console.WriteLine("Tour du joueur " + joueur);
        Console.WriteLine("Il y a " + batonnets + " bâtonnets");
        Console.WriteLine("Combien prends-tu ? ( 1 - 3) ");

        string saisie = Console.ReadLine();
        int choix;
        bool validation = true;
        if (!int.TryParse(saisie, out choix) || choix > 3 || choix < 0 || choix > batonnets)
        {
            validation = false;
        }
        while (!validation)
        {
            Console.WriteLine("Choix invalide");
            Console.WriteLine("Combien prends-tu ? ( 1 - 3) ");
            saisie = Console.ReadLine();
            validation = true;
            if (!int.TryParse(saisie, out choix) || choix > 3 || choix < 0 || choix > batonnets)
            {
                validation = false;
            }

        }
        batonnets -= choix;

        if (batonnets <= 0)
        {
            Console.WriteLine("Le joueur " + joueur + " perd !");
            Console.WriteLine("Voulez-vous recommencer ?");
            bool restart = Console.ReadLine() == "Oui";
            if (restart) batonnets = 25;
        }

        joueur = (joueur == 1) ? 2 : 1;

    }

    else Console.WriteLine("Choisi un mode de jeu correcte.");

        Affichage(batonnets);

}

static void Affichage(int batonnets)
{
    for (int i = 0; i < batonnets; i++)
    {
        Console.Write("|");
    }
    Console.WriteLine();
}