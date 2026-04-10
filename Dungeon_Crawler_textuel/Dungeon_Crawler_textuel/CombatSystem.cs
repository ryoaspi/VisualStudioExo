using System;
public class CombatSystem

{
    public void StartCombat(Player player, Enemy enemy)
    {
        Console.WriteLine($"\n Un {enemy.m_name} apparaît !");

        while (enemy.IsAlive() && player.IsAlive())
        {

            Console.WriteLine("\n1 - Attaquer");
            Console.WriteLine("2- Fuir");

            string input = Console.ReadLine();

            if (input == "1")
            {
                Console.WriteLine();
                
                enemy.TakeDamage(player.m_attack);
                Console.WriteLine($"Vous infligez {player.m_attack} dégâts.");

                if (enemy.IsAlive())
                {
                    player.TakeDamage(enemy.m_attack);
                    Console.WriteLine($"{enemy.m_name} vous inflige {enemy.m_attack} dégats.");
                }

            }

            else if (input == "2")
            {
                
                Console.WriteLine("Vous fuyez");
                return;
            }

            else
            {
                Console.WriteLine("Choix invalide.");
            }

        }
        if (player.IsAlive())
        {
            Console.WriteLine($"Vous avez vaincu le {enemy.m_name} !");
        }

        else
        {
                Console.WriteLine("Vous êtes mort.");
        }

        void GainXP(int amount)
        {
            player.m_currentExp += amount;

            Console.WriteLine($"+ {amount} XP");

            if (player.m_currentExp > player.m_maxExp)
            {
                LevelUp();
            }
        }

        void LevelUp()
        {
            player.m_currentExp -= player.m_maxExp;
            player.m_level++;

            player.m_maxExp = (int)(player.m_maxExp * 1.5f);

            player.m_attack += 2;
            player.m_health += 10;

            Console.WriteLine($"Level Up! Niveau {player.m_level}");
            Console.WriteLine($"ATK +2 | HP +10");
        }

 
    }


}
