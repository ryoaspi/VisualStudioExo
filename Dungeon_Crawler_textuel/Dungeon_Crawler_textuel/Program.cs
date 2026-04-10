using System;
using System.Collections.Generic;

class Program
{
    static bool gameRunning = true;
    static Player player;
    static List<Enemy> enemies = new List<Enemy>();
    static Random rng = new Random();
    static CombatSystem combatSystem = new CombatSystem();
    static List<Item> lootTable = new List<Item>();
    static List<Item> playerInventory = new List<Item>();
    static List<Trap> trapList = new List<Trap>();

    static int currentRoom = 1;  

    static void Main(string[] args)
    {
        InitializeEnemies();
        InitializeItem();
        InitializeTrap();

        while (gameRunning)
        {
            ShowMenu();
            string input = Console.ReadLine();
            HandleInput(input);
            
        }
    }
    static void InitializeEnemies()
    {
        enemies.Add(new Enemy("Gobelin", 20, 5, 10));
        enemies.Add(new Enemy("Skeleton", 30, 10,20));
        enemies.Add(new Enemy("Slime", 10, 1, 5));
    }

    static void InitializeItem()
    {
        lootTable.Add(new Item("Potion", 10));
    }

    static void InitializeTrap()
    {
        trapList.Add(new Trap("Pique", 10));
    }

    static void ShowMenu()
    {
        Console.WriteLine("\n=== DUNGEON CRAWLER ===");
        Console.WriteLine("1 - Nouvelle partie");
        Console.WriteLine("2 - Quitter");
    }

    static void HandleInput(string input)
    {
        if (!int.TryParse(input, out int choice))
        {
            Console.WriteLine("Entrée invalide");
            return;
        }

        switch (choice)
        {
            case 1:
                StartGame();
                break;

            case 2:
                gameRunning = false;
                Environment.Exit(0);
                break;

            default:
                Console.WriteLine("Choix invalide");
                break;
        }

    }   

    static void StartGame()
    {
        Console.WriteLine("Comment vous appelez-vous ?");
        string name = Console.ReadLine();

        player = new Player(name);

        Console.WriteLine($"Bienvenu {player.m_name}");
        GameLoop();
    }

    static void GameLoop()
    {
        bool inGame = true;

        ShowHealthBar(player);

        while (inGame && player.IsAlive())
        {
            Console.Clear();
            ShowHealthBar(player);
            Console.WriteLine($"\nVous êtes dans une salle {currentRoom}.");
            Console.WriteLine("\n1 - Avancer");
            Console.WriteLine("2 - Fouiller");
            Console.WriteLine("3 - Voir inventaire");
            Console.WriteLine("4 - Quitter la partie");

            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    currentRoom++;
                    Console.WriteLine($"Vous avancez vers la salle {currentRoom}");

                    if (currentRoom == 10)
                    {
                        BossFight();
                    }
                    
                    break;

                case "2":
                    ExploreRoom();
                    break;

                case "3":
                    ShowInventory();
                    break;

                case "4":
                    inGame = false;
                    break;

                default:
                    Console.WriteLine("Choix invalide.");
                    break;
            }

        }

        Console.WriteLine("Fin de la partie");
    }

    static void ExploreRoom()
    {
        bool hasFight = false;
        bool hasLoot = false;
        bool hasTrap = false;
        bool hasEmpty = false;

        bool RoomActive = true;

        while(RoomActive)
        {
            List<int> available = new List<int>();

            if (!hasFight) available.Add(1);
            if (!hasLoot) available.Add(2);
            if (!hasEmpty) available.Add(3);
            if (!hasTrap) available.Add(4);

            if (available.Count == 0)
            {
                Console.WriteLine("La salle est vide.");
                return;
            }

            int action = available[rng.Next(available.Count)];

            switch (action)
            {
                case 1:
                    hasFight = true;
                    Enemy figth = GetRandomEnemy();
                    Console.WriteLine($"Un {figth.m_name} vous attaque");
                    combatSystem.StartCombat(player, figth);
                    break;

                case 2:
                    hasLoot = true;
                    Item item = GetRandomItem();
                    Console.WriteLine($"Vous avez trouvez {item.m_name}, qui à pour effet {item.m_heal} de soin.");
                    playerInventory.Add(item);
                    break;

                case 3:
                    hasEmpty = true;
                    Console.WriteLine("Vous n'avez rien trouvé.");
                    break;

                case 4:
                    hasTrap = true;
                    var trap = GetRandomTrap();
                    Console.WriteLine($"Vous avez déclecnhé {trap.m_name}, vous subissez {trap.m_damage}");
                    player.TakeDamage(trap.m_damage);
                    break;
            }

            Console.WriteLine("\nContinuer exploration ? (O/N)");
            string inputExploration = Console.ReadLine().ToLower();

            if (inputExploration != "o")
                RoomActive = false;
        }
        
    }

    static Enemy GetRandomEnemy()
    {
        int enemyIndex = rng.Next(enemies.Count);
        Enemy enemy = enemies[enemyIndex];

        return new Enemy(enemy.m_name, enemy.m_health, enemy.m_attack, enemy.m_expLoot);
    }

    static Item GetRandomItem()
    {
        int lootIndex = rng.Next(lootTable.Count);
        if (lootTable.Count == 0)
        {
            Console.WriteLine("Aucun objet disponible.");
            return null;
        }
        Item loot = lootTable[lootIndex];

        return new Item(loot.m_name,loot.m_heal);
    }

    static Trap GetRandomTrap()
    {
        int trapIndex = rng.Next(trapList.Count);
        Trap trap = trapList[trapIndex];

        return new Trap(trap.m_name, trap.m_damage);
    }

    static void ShowInventory()
    {
        Console.WriteLine("Dans votre inventaire vous avez.");

        if (playerInventory.Count <= 0)
        {
            Console.WriteLine("Vous n'avez rien dans votre inventaire.");
        }
        for (int i = 0; i < playerInventory.Count; i++)
        {
            Console.WriteLine($"{i} - {playerInventory[i].m_name} effet : {playerInventory[i].m_heal}");
            
        }

        Console.WriteLine("Que voulez vous faire?");
        string input = Console.ReadLine();

        if (!int.TryParse(input, out int index))
        {
            Console.WriteLine("Entrée invalide");
            return;
        }

        if (index == -1)
            return;

        if (index < 0 || index >= playerInventory.Count)
        {
            Console.WriteLine("Index incorrect.");
            return ;

        }

        UseItem(index);
    }

    static void UseItem(int index)
    {
        Item item = playerInventory[index];

        Console.WriteLine($"Vous utilisez {item.m_name}");
        player.m_health += item.m_heal;

        Console.WriteLine($"Vous récupérez {item.m_heal} PV (PV actuels : {player.m_health}");
        playerInventory.RemoveAt(index);
    }

    static void BossFight()
    {
        Console.WriteLine("=== BOSS FINAL ===");

        Enemy boss = new Enemy("Jeune dragon", 100, 20, 100);

        combatSystem.StartCombat(player,boss);

        if (player.IsAlive())
        {
            Console.WriteLine("VICTOIRE FINALE !");
            gameRunning = false;
        }

        else
        {
            Console.WriteLine("Echec...");
            gameRunning= false;
        }

        
    }

    static void ShowHealthBar(Player player)
    {
        int totalBars = 10;
        int filledbars = (int)((float)player.m_health / 100 * totalBars);

        string bar = "";

        for (int i = 0; i < totalBars; i++)
        {
            if (i < filledbars)
            {
                bar += "█";
                Console.ForegroundColor = ConsoleColor.Green;
            }

            else
            {
                bar += "░";
                Console.ForegroundColor = ConsoleColor.Red;
            }

            if (i == totalBars-1)
                Console.WriteLine($"HP : {bar} ({player.m_health} PV)");
            
            Console.ResetColor();

        }
    }
}


