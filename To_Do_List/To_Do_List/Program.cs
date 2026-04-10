using System.Text.Json;
using System.Text.Json.Serialization;

bool execution = true;

string cheminFichier = "tâches.json";
List<Task> list = RechargerListe();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("===== TO DO LIST =====");
    Console.WriteLine("1 - Ajouter une tâche");
    Console.WriteLine("2 - Voir les taches");
    Console.WriteLine("3 - Supprimer une tâche");
    Console.WriteLine("4 - Marquer une tâche comme terminée");
    Console.WriteLine("5 - Quitter");
    Console.WriteLine();
    Console.WriteLine("Votre choix :");

    string saisie = Console.ReadLine();
    int choix;
    
    if (!int.TryParse(saisie, out choix) || choix < 1 || choix > 5)
    {
        Console.WriteLine("Choix Invalide");
        continue;
    }
    
    switch (choix)
    {
        case 1:

            Console.WriteLine("Entrez la nouvelle tâche");
            string taches = Console.ReadLine()?.Trim();
            Console.WriteLine("Quel est sa priorité ? (basse, moyenne, haute)");
            string priority = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(taches) || string.IsNullOrWhiteSpace(priority))
            {
                Console.WriteLine("Erreur : la tâche ne peut pas être vide.");
                continue;
            }

            Task task = new Task();
            task.Title = taches;
            task.IsCompleted = false;
            task.Priority = priority;
            list.Add(task);
            SauvegarderListe(list);
            Console.WriteLine("Tâche ajoutée !");
            break;

        case 2:

            Console.WriteLine("===== Mes Tâches =====");
            Console.WriteLine();
                       
            if (list.Count == 0)
            {
                Console.WriteLine("Aucune tâche pour le moment.");
            }
            else
            {
                for (int i = 0; i < list.Count; i++)
                {
                    string terminer = list[i].IsCompleted ? "X" : " ";
                    
                    if (list[i].IsCompleted == true)
                    {
                        Console.ForegroundColor = list[i].IsCompleted ? ConsoleColor.Green : ConsoleColor.White;
                    }
                    
                    Console.WriteLine($"{i} - [{terminer}] {list[i].Title} (Priorité : {list[i].Priority})");
                               
                }
            }

            Console.ResetColor();

            break;

        case 3:

            if (list.Count == 0)
            {
                Console.WriteLine("La liste est vide, rien à supprimer.");
                break;
            }

            Console.WriteLine("Quelle tâche voulez-vous supprimer ?");
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"{i} - {list[i].Title}");
            }
            string supprimer = Console.ReadLine();

            if (!int.TryParse (supprimer, out choix))
            {
                Console.WriteLine("Mauvaise entrée : veuille entrer un nombre");
                break;
            }
            if (choix < 0 || choix >= list.Count)
            {
                Console.WriteLine("Index invalide");
                break;
            }

            list.RemoveAt(choix);

            break;

        case 4:

            Console.WriteLine("Quelle tâche avez-vous terminé ?");
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"{i} - {list[i].Title}");
            }

            string afficher = Console.ReadLine();

            if (!int.TryParse(afficher, out choix))
            {
                Console.WriteLine("Mauvaise entrée : veuille entrer un nombre");
            }

            if (choix < 0 || choix >= list.Count)
            {
                Console.WriteLine("Index invalide");
                break;
            }

            list[choix].IsCompleted = true;
            SauvegarderListe(list);
            break;

        case 5:
            Console.WriteLine("Fermeture du programme");
            Environment.Exit(0);
            break;
    }
}

void SauvegarderListe(List<Task> list)
{
    

    var option = new JsonSerializerOptions
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    string jsonString = JsonSerializer.Serialize(list, option);
    File.WriteAllText(cheminFichier, jsonString);
}

 List<Task> RechargerListe()
{
    if (!File.Exists(cheminFichier))
    {
        return new List<Task>();
    }
    string json = File.ReadAllText(cheminFichier);
    return JsonSerializer.Deserialize<List<Task>>(json) ?? new List<Task>();
}

class Task
{
    public string Title { get; set; }
    public bool IsCompleted { get; set; }
    public string Priority { get; set; } 

}